using Intraverse.GraphEditor.Common.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Intraverse.GraphEditor.Controller.Node.Event
{
    [NodeLabel("Debug/DebugEvent")]
    [DebugNode]
    public class DebugEventNode : AbstractNodeController
    {
        #region Fields

        public event Action<string> Esend;

        public event Action<string, object> Esend2;

        public UnityEvent Esend3 = new();

        public UnityEvent<string, object> Esend4 = new();

        private List<EventModule.Common.IntraverseEvent> events = new();

        #endregion

        #region Methods

        public DebugEventNode(GraphController controller) : base(controller)
        {
            if (this.GraphController.Context is null && Application.isPlaying)
            {
                var ev = EventModule.Common.IntraverseEvent.GetOrCreate<string>("Debug Event Node", (s) => this.Esend?.Invoke(s), (a) => this.Esend += a);
                this.events.Add(ev);

                ev = EventModule.Common.IntraverseEvent.GetOrCreate<string, object>("Debug Event Node 2", (t0, t1) => this.Esend2?.Invoke(t0, t1), (a) => this.Esend2 += a);
                this.events.Add(ev);

                ev = EventModule.Common.IntraverseEvent.GetOrCreate("Debug event node 3", this.Esend3);
                this.events.Add(ev);

                ev = EventModule.Common.IntraverseEvent.GetOrCreate("Debug event node 4", this.Esend4);
                this.events.Add(ev);

                this.Node.Data = JsonConvert.SerializeObject(this.events.Select(ev => ev.Id).ToList());
            }
        }

        public override void SetData(string data)
        {
            if (this.GraphController.Context is null)
            {
                try
                {
                    List<ulong> ids = JsonConvert.DeserializeObject<List<ulong>>(data);

                    int n = Mathf.Max(ids.Count, this.events.Count);

                    for (int i = 0; i < n; i++)
                    {
                        if (ids[i] != 0 && ids[i] != this.events[i].Id)
                        {
                            this.events[i].Dispose();

                            switch (i)
                            {
                                case 0:
                                    this.events[i] = EventModule.Common.IntraverseEvent.GetOrCreate<string>("Debug Event Node 1", (s) => this.Esend?.Invoke(s), (a) => this.Esend += a, ids[i]);
                                    break;
                                case 1:
                                    this.events[i] = EventModule.Common.IntraverseEvent.GetOrCreate<string, object>("Debug Event Node 2", (t0, t1) => this.Esend2?.Invoke(t0, t1), (a) => this.Esend2 += a, ids[i]);
                                    break;
                                case 2:
                                    this.events[i] = EventModule.Common.IntraverseEvent.GetOrCreate("Debug event node 3", this.Esend3, ids[i]);
                                    break;
                                case 3:
                                    this.events[i] = EventModule.Common.IntraverseEvent.GetOrCreate("Debug event node 4", this.Esend4);
                                    break;
                                default:
                                    break;
                            }
                        }
                    }

                    this.Node.Data = JsonConvert.SerializeObject(this.events.Select(ev => ev.Id).ToList());
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError(ex);
                }
            }
        }

        protected override void DefineNode() => this.Node.Tooltip = "Node only for development purposes.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Send", typeof(bool))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .DefaultValue(false)
                    .OnTrigger(Send)
                    .Build(),
                CreateValueInAnchor("Text", typeof(string))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .DefaultValue("Debug")
                    .Build()
            };

            this.InternalOutputs = new();

            //static void Debug(List<object> parameters) => UnityEngine.Debug.Log(parameters.Select(p => p?.ToString()).Aggregate("", (a, b) => a + b));
        }

        private void Send(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            UnityEngine.Debug.Log($"Send {this.Inputs[1].Value}");

            this.Esend?.Invoke(this.Inputs[1].Value as string);
        }

        #endregion
    }
}