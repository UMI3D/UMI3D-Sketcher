using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
#if UNITY_REFERENCES
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Controller
{
    public class FunctionCallingManager
    {
        GraphController controller;
        Action<GraphFunction, IEnumerable<object>> onFunctionTriggered;
        public FunctionCallingManager(GraphController controller, Action<GraphFunction, IEnumerable<object>> onFunctionTriggered)
        {
            this.controller = controller;
            this.onFunctionTriggered = onFunctionTriggered;
        }

        Dictionary<ulong, Queue<(IEnumerable<object>, Action<FunctionCallOutputs>)>> functionQueues = new();
        Dictionary<ulong, Action<IEnumerable<object>>> functionRunningCallback = new();

        public struct FunctionCallOutputs
        {
            public bool Success { get; set; }
            public IEnumerable<object> Outputs { get; set; }
        }

        public Task<FunctionCallOutputs> TriggerFunction(ulong functionId, IEnumerable<object> inputs)
        {
            GraphFunction function = this.controller.Graph.Functions.FirstOrDefault(f => f.Id == functionId);

            if (function is null)
            {
                this.controller.Logger.LogError($"No function found with id {functionId} in graph {this.controller.Graph.Name}");
                return Task.FromResult(new FunctionCallOutputs() { Success = false, Outputs = null });
            }

            if (!this.functionQueues.ContainsKey(functionId))
                this.functionQueues[functionId] = new();

            ((IEnumerable<object>, Action<FunctionCallOutputs>) action, Func<Task<FunctionCallOutputs>> task)
                = SubTriggerFunction(inputs);

            this.functionQueues[functionId].Enqueue(action);

            if (this.functionQueues[functionId].Count == 1)
                TriggerNextFunctionCall(functionId);

            return task();
        }

        public ((IEnumerable<object>, Action<FunctionCallOutputs>), Func<Task<FunctionCallOutputs>>) SubTriggerFunction(IEnumerable<object> inputs)
        {
            IEnumerable<object> outputs = null;
            bool result = false;
            bool endTask = false;

            async Task<FunctionCallOutputs> task()
            {
                while (!endTask)
                {
                    await Task.Yield();
                }

                return new FunctionCallOutputs { Success = result, Outputs = outputs };
            }

            Action<FunctionCallOutputs> callback = (res) =>
            {
                result = res.Success;
                outputs = res.Outputs;
                endTask = true;
            };

            return ((inputs, callback), task);
        }

        public void NotifyLocalFunctionEnd(ulong functionId, IEnumerable<object> outputs)
        {
            if (this.functionRunningCallback.TryGetValue(functionId, out Action<IEnumerable<object>> callback))
            {
                callback?.Invoke(outputs);
                this.functionRunningCallback.Remove(functionId);

                if (this.functionQueues.TryGetValue(functionId, out Queue<(IEnumerable<object>, Action<FunctionCallOutputs>)> queue))
                    if (!queue.TryDequeue(out _))
                        this.controller.Logger.LogWarning($"Can not dequeue function calling");

                TriggerNextFunctionCall(functionId);
            }
        }

        void TriggerNextFunctionCall(ulong functionId)
        {
            if (this.functionQueues[functionId].Count == 0)
                return;

            GraphFunction function = this.controller.Graph.Functions.FirstOrDefault(f => f.Id == functionId);

            if (function is null)
            {
                this.controller.Logger.LogError($"No function found with id {functionId} in graph {this.controller.Graph.Name}");
                ClearFunctionCalling(functionId);
                return;
            }

            if (this.functionQueues.TryGetValue(functionId, out Queue<(IEnumerable<object>, Action<FunctionCallOutputs>)> queue))
            {
                if (queue.TryPeek(out (IEnumerable<object>, Action<FunctionCallOutputs>) item))
                {
                    this.functionRunningCallback[functionId] = (l) => item.Item2?.Invoke(new FunctionCallOutputs { Success = true, Outputs = l });
                    this.onFunctionTriggered(function, item.Item1);
                }
            }
        }

        public void ClearFunctionCalling(ulong? functionId)
        {
            if (functionId.HasValue)
            {
                if (this.functionQueues.TryGetValue(functionId.Value, out Queue<(IEnumerable<object>, Action<FunctionCallOutputs>)> queue))
                {
                    while (queue.TryDequeue(out (IEnumerable<object>, Action<FunctionCallOutputs>) item))
                    {
                        item.Item2?.Invoke(new FunctionCallOutputs { Success = false, Outputs = null });
                    }
                }

                this.functionQueues.Remove(functionId.Value);
                this.functionRunningCallback.Remove(functionId.Value);
                return;
            }

            foreach (ulong id in this.functionQueues.Keys.ToArray())
            {
                ClearFunctionCalling(id);
            }

            this.functionQueues.Clear();
            this.functionRunningCallback.Clear();
        }
    }
}