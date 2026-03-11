using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node
{
    public static class NodeTestHelper
    {
        /// <summary>
        /// Add a fake listening anchor and triggers a callback.
        /// </summary>
        /// <param name="triggerOutputAnchor"></param>
        /// <param name="callback"></param>
        public static void AddTriggerOutputListener(this GraphAnchor triggerOutputAnchor, System.Action callback)
        {
            GraphAnchor listeningGraphAnchor = new GraphAnchor
            {
                OnTrigger = (_, _) =>
                {
                    callback?.Invoke();
                }
            };
            triggerOutputAnchor.Observers.Add(listeningGraphAnchor);
        }

        /// <summary>
        /// Add a fake listening anchor and triggers a callback with the value from the anchor. 
        /// </summary>
        /// <param name="valueOutputAnchor"></param>
        /// <param name="callback"></param>
        public static void AddValueOutputListener(this GraphAnchor valueOutputAnchor, System.Action<object> callback)
        {
            GraphAnchor listeningGraphAnchor = new GraphAnchor
            {
                OnTrigger = (_, _) =>
                {
                    callback?.Invoke(valueOutputAnchor.Value);
                }
            };
            valueOutputAnchor.Observers.Add(listeningGraphAnchor);
        }

        /// <summary>
        /// Add a fake listening anchor and triggers a callback with the value from the anchor. 
        /// </summary>
        /// <param name="valueOutputAnchor"></param>
        /// <param name="callback"></param>
        public static void AddValueOutputListener<T>(this GraphAnchor valueOutputAnchor, System.Action<T> callback)
        {
            GraphAnchor listeningGraphAnchor = new GraphAnchor
            {
                OnTrigger = (_, _) =>
                {
                    T value = default;
                    try
                    {
                        value = (T)valueOutputAnchor.Value;
                    }
                    catch (System.InvalidCastException e)
                    {
                        throw new System.NotSupportedException($"The returned object was not of type {typeof(T)} but instead of type {valueOutputAnchor.Value.GetType()}.\n" + e.Message);
                    }
                    callback?.Invoke(value);
                }
            };
            valueOutputAnchor.Observers.Add(listeningGraphAnchor);
        }
    }
}