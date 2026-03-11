using Intraverse.Common.Logging;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller
{
    public interface IGraphUpdater
    {
        /// <summary>
        /// Updates the given graph if some types have changed.
        /// </summary>
        /// <param name="graph">The graph to update.</param>
        void UpdateGraph(Graph graph);

        bool AddNodeTypeConversion(string oldTypeName, Type newType);

        bool RemoveNodeTypeConversion(string oldTypeName);

        bool AddNodeAction(Type nodeType, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>> action);

        bool RemoveNodeAction(Type nodeType);

        bool AddVariableTypeConversion(string oldTypeName, Type newType);

        bool RemoveVariableTypeConversion(string oldTypeName);

        void AddConversionFromModule(IGraphUpdaterModule module);

        void RemoveConversionFromModule(IGraphUpdaterModule module);

        void Clear();
    }

    public interface IGraphUpdaterModule
    {
        /// <summary>
        /// Notifies the Sketcher that a variable type has changed to help it load a save.
        /// </summary>
        /// <returns></returns>
        // Returns a collection of (oldVariableType, newVariableType)
        IReadOnlyDictionary<string, Type> ConvertVariableTypes();

        /// <summary>
        /// Notifies the Sketcher that a node type has changed to help it load a save.
        /// </summary>
        /// <returns></returns>
        // Returns a collection of (oldNodeType, newOldType)
        IReadOnlyDictionary<string, Type> ConvertNodeTypes();

        /// <summary>
        /// Notifies the Sketcher that some node data need to be updated to help it load a save.
        /// This method is called after <see cref="ConvertNodeTypes"/>
        /// </summary>
        /// <returns></returns>
        IReadOnlyDictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>> ConvertNodeData();
    }

    /// <summary>
    /// A class to update a <see cref="Graph"/> if some types have changed.
    /// </summary>
    public class GraphUpdater : IGraphUpdater
    {
        private readonly IGenericLogger logger;

        /// <summary>
        /// Contains a list of all node types that have changed.
        /// </summary>
        private readonly Dictionary<string, Type> oldToNewNodeTypes;

        private readonly Dictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>> updateNodeActions;

        /// <summary>
        /// Contains a list of all variables types that have changed.
        /// </summary>
        private readonly Dictionary<string, Type> oldToNewVariablesTypes = new();

        private readonly Dictionary<string, string> defaultNodeConversions = new()
        {
            { "Intraverse.GraphEditor.Controller.Node.Umi3d.Transform.SetRotationNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                   "Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode.SetRotationNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Controller.Node.Umi3d.Transform.SetPositionNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode.SetPositionNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Controller.Node.Umi3d.Transform.SetScaleNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode.SetScaleNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Controller.Node.Debug.PinNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.PinNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Implementation.Controller.Node.Mailing.SendMailNode, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Mailing.SendMailNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Implementation.Controller.Node.Debug.FlowDebugNode, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Debug.FlowDebugNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Implementation.Controller.Node.Debug.DebugNode, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Debug.DebugNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Intraverse.GraphEditor.Controller.Node.SubGraphNode.RemoteGraphNode, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.RemoteGraphNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"}
        };

        private readonly Dictionary<string, string> defaultTypeConversions = new()
        {
            { "Intraverse.GraphEditor.Implementation.RemoteGraphDescription, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Common.Model.RemoteGraphDescription, Intraverse.GraphEditor.Common, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
        };

        public GraphUpdater(IGenericLogger logger)
        {
            this.logger = logger;
            this.updateNodeActions = new();
            this.oldToNewNodeTypes = new();

            foreach ((string oldType, string newType) in this.defaultNodeConversions)
            {
                this.oldToNewNodeTypes.Add(oldType, Type.GetType(newType));
            }

            foreach ((string oldType, string newType) in this.defaultTypeConversions)
            {
                this.oldToNewVariablesTypes.Add(oldType, Type.GetType(newType));
            }
        }

        public bool AddNodeAction(Type nodeType, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>> action)
        {
            if (this.updateNodeActions.ContainsKey(nodeType))
            {
                this.logger.LogWarning($"Impossible to add a node action : an addon already provides a node action for the type " + nodeType.FullName);
                return false;
            }

            this.updateNodeActions.Add(nodeType, action);
            return true;
        }

        public bool RemoveNodeAction(Type nodeType)
        {
            return this.updateNodeActions.Remove(nodeType);
        }

        public bool AddNodeTypeConversion(string oldTypeName, Type newType)
        {
            if (this.oldToNewNodeTypes.ContainsKey(oldTypeName))
            {
                this.logger.LogWarning($"Impossible to add a node type conversion : an addon already provides a node type conversion for the type " + oldTypeName);
                return false;
            }

            this.oldToNewNodeTypes.Add(oldTypeName, newType);
            return true;
        }

        public bool RemoveNodeTypeConversion(string oldTypeName)
        {
            return this.oldToNewNodeTypes.Remove(oldTypeName);
        }

        public bool AddVariableTypeConversion(string oldTypeName, Type newType)
        {
            if (this.oldToNewVariablesTypes.ContainsKey(oldTypeName))
            {
                this.logger.LogWarning($"Impossible to add a variable type conversion : an addon already provides a variable type conversion for the type " + oldTypeName);
                return false;
            }

            this.oldToNewVariablesTypes.Add(oldTypeName, newType);
            return true;
        }

        public bool RemoveVariableTypeConversion(string oldTypeName)
        {
            return this.oldToNewVariablesTypes.Remove(oldTypeName);
        }

        public void AddConversionFromModule(IGraphUpdaterModule module)
        {
            foreach ((string oldType, Type newType) in module.ConvertVariableTypes())
            {
                AddVariableTypeConversion(oldType, newType);
            }

            foreach ((string oldType, Type newType) in module.ConvertNodeTypes())
            {
                AddNodeTypeConversion(oldType, newType);
            }

            foreach ((Type nodeType, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>> action) in module.ConvertNodeData())
            {
                AddNodeAction(nodeType, action);
            }
        }

        public void RemoveConversionFromModule(IGraphUpdaterModule module)
        {
            foreach ((string oldType, Type _) in module.ConvertVariableTypes())
            {
                RemoveVariableTypeConversion(oldType);
            }

            foreach ((string oldType, Type _) in module.ConvertNodeTypes())
            {
                RemoveNodeTypeConversion(oldType);
            }

            foreach ((Type nodeType, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>> _) in module.ConvertNodeData())
            {
                RemoveNodeAction(nodeType);
            }
        }

        public void UpdateGraph(Graph graph)
        {
            if (graph.Type == "RemoteGraph") // to fix a bug in previous versions
            {
                graph.Type = "Remote";
            }

            foreach (GraphNode node in graph.Nodes)
            {
                if (this.oldToNewNodeTypes.TryGetValue(node.Type, out Type newNodeType))
                {
                    this.logger.Log($"Updating node of type {node.Type} to new type {newNodeType.FullName} in graph {graph.Name} (id={graph.Id})");
                    node.Type = newNodeType.AssemblyQualifiedName;
                }

                Type type = Type.GetType(node.Type) ?? throw new Exception("Type " + node.Type + " not found. Make sure all assemblies are loaded.");
                if (this.updateNodeActions.TryGetValue(type, out Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>> action))
                {
                    try
                    {
                        action(node.Inputs, node.Outputs);
                    }
                    catch (Exception e)
                    {
                        this.logger.LogException(e);
                        this.logger.LogError($"An error occurred while updating node {node.Name} (id={node.Id}) of graph {graph.Name} (id={graph.Id}) : {e.Message}");
                    }
                }

                foreach (GraphAnchor input in node.Inputs)
                {
                    if (this.oldToNewVariablesTypes.TryGetValue(input.Type, out Type newInputType))
                    {
                        this.logger.Log($"Updating input of type {input.Type} to a node {Type.GetType(node.Type)?.Name} in graph {graph.Name} (id={graph.Id})");
                        input.Type = newInputType.AssemblyQualifiedName;
                    }
                }

                foreach (GraphAnchor output in node.Outputs)
                {
                    if (this.oldToNewVariablesTypes.TryGetValue(output.Type, out Type newInputType))
                    {
                        this.logger.Log($"Updating input of type {output.Type} to a node {Type.GetType(output.Type)?.Name} in graph {graph.Name} (id={graph.Id})");
                        output.Type = newInputType.AssemblyQualifiedName;
                    }
                }

                foreach (GraphVariable variable in graph.Variables)
                {
                    if (this.oldToNewVariablesTypes.TryGetValue(variable.Type, out Type newVariableType))
                    {
                        this.logger.Log($"Updating variable of type {variable.Type} to a node {Type.GetType(node.Type)?.Name} in graph {graph.Name} (id={graph.Id})");
                        variable.Type = newVariableType.AssemblyQualifiedName;
                    }
                }
            }
        }

        public void Clear()
        {
            this.oldToNewNodeTypes.Clear();
            this.oldToNewVariablesTypes.Clear();
            this.updateNodeActions.Clear();

            foreach ((string oldType, string newType) in this.defaultNodeConversions)
            {
                this.oldToNewNodeTypes.Add(oldType, Type.GetType(newType));
            }

            foreach ((string oldType, string newType) in this.defaultTypeConversions)
            {
                this.oldToNewVariablesTypes.Add(oldType, Type.GetType(newType));
            }
        }
    }
}