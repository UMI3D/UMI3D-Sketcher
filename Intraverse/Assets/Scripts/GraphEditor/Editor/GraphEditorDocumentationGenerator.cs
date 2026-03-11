using Intraverse.Common.Logging;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using umi3d.edk;
using UnityEditor;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Editor
{
    public static class GraphEditorDocumentationGenerator
    {
        [MenuItem("Sketcher/Graph Editor/Generate Documentation")]
        private static void Generate() => UnityEngine.Debug.Log(GenerateMarkdown());

        [MenuItem("Sketcher/Graph Editor/Generate Documentation KB")]
        private static void GenerateKB() => UnityEngine.Debug.Log(GenerateMarkdownKB());

        public static string GenerateMarkdown()
        {
            StringBuilder markdown = new();
            markdown.AppendLine("# Nodes\n");

            try
            {
                Mock<IGenericLogger> loggerMock = new();
                Mock<IServiceProvider> spMock = new();
                Mock<IInternalEventController> evControllerMock = new();
                evControllerMock.SetupAdd(m => m.OnEventUpdated += It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnEventUpdated -= It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupAdd(m => m.OnEventUpdated += It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnEventUpdated -= It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupAdd(m => m.OnEventRemoved += It.IsAny<Action<ulong>>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnEventRemoved -= It.IsAny<Action<ulong>>()).Verifiable();
                evControllerMock.SetupAdd(m => m.OnCollectionChanged += It.IsAny<Action>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnCollectionChanged -= It.IsAny<Action>()).Verifiable();

                spMock.Setup(sp => sp.GetService(typeof(IInternalEventController))).Returns(evControllerMock.Object);

                GraphEditorController graphEditorControllerFake = new(loggerMock.Object, spMock.Object);
                IGraphController controllerFake = new GraphController(Graph.DEFAULT_GRAPH_TYPE, graphEditorControllerFake, null, loggerMock.Object);

                StringBuilder nodeList = new("## Node descriptions\n\n");

                StringBuilder nodeLinks = new("## Available nodes\n\n");

                INodeController node;
                ITransactionDispatcher dispatcher = new TransactionDispatcher();

                int i = 0;
                foreach ((string fullName, string type) in GetAllAvailableNodes().OrderBy(n => n.Item1))
                {
                    try
                    {
                        Type t = Type.GetType(type);

                        if (t.GetCustomAttribute<DebugNodeAttribute>() is not null)
                            continue;

                        if (typeof(AbstractUMI3DNodeController).IsAssignableFrom(t))
                            node = Activator.CreateInstance(t, new object[] { controllerFake, dispatcher }) as INodeController;
                        else
                            node = Activator.CreateInstance(t, new object[] { controllerFake }) as INodeController;

                        string label = fullName.Split("/").Last().Trim();
                        nodeList.AppendLine(GenerateNodeDocumentation(node, fullName, label));
                        nodeLinks.AppendLine($"- [{fullName}](#{FormatNodeName(label + " Node")})");
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("Impossible to generate documentation for node " + fullName);
                        Debug.LogException(ex);
                    }

                    i++;
                }

                markdown.AppendLine(nodeLinks.ToString());
                markdown.AppendLine(string.Empty);
                markdown.AppendLine(nodeList.ToString());
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to generate node documentation ");
                Debug.LogException(ex);
            }

            return markdown.ToString();
        }

        public static (string, List<string>) GenerateMarkdownKB()
        {
            StringBuilder markdown = new();
            List<string> description = new();

            try
            {
                Mock<IGenericLogger> loggerMock = new();
                Mock<IServiceProvider> spMock = new();
                Mock<IInternalEventController> evControllerMock = new();
                evControllerMock.SetupAdd(m => m.OnEventUpdated += It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnEventUpdated -= It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupAdd(m => m.OnEventUpdated += It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnEventUpdated -= It.IsAny<Action<IntraverseEvent>>()).Verifiable();
                evControllerMock.SetupAdd(m => m.OnEventRemoved += It.IsAny<Action<ulong>>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnEventRemoved -= It.IsAny<Action<ulong>>()).Verifiable();
                evControllerMock.SetupAdd(m => m.OnCollectionChanged += It.IsAny<Action>()).Verifiable();
                evControllerMock.SetupRemove(m => m.OnCollectionChanged -= It.IsAny<Action>()).Verifiable();

                spMock.Setup(sp => sp.GetService(typeof(IInternalEventController))).Returns(evControllerMock.Object);

                GraphEditorController graphEditorControllerFake = new(loggerMock.Object, spMock.Object);
                IGraphController controllerFake = new GraphController(Graph.DEFAULT_GRAPH_TYPE, graphEditorControllerFake, null, loggerMock.Object);

                StringBuilder nodeLinks = new("## Available nodes\n\n");

                INodeController node;
                ITransactionDispatcher dispatcher = new TransactionDispatcher();

                int i = 0;
                foreach ((string fullName, string type) in GetAllAvailableNodes().OrderBy(n => n.Item1))
                {
                    try
                    {
                        Type t = Type.GetType(type);

                        if (t.GetCustomAttribute<DebugNodeAttribute>() is not null)
                            continue;

                        if (typeof(AbstractUMI3DNodeController).IsAssignableFrom(t))
                            node = Activator.CreateInstance(t, new object[] { controllerFake, dispatcher }) as INodeController;
                        else
                            node = Activator.CreateInstance(t, new object[] { controllerFake }) as INodeController;

                        string label = fullName.Split("/").Last().Trim();
                        description.Add(GenerateNodeDocumentation(node, fullName, label, true));
                        nodeLinks.AppendLine($"- [{fullName}](#{FormatNodeName(label + " Node")})");
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("Impossible to generate documentation for node " + fullName);
                        Debug.LogException(ex);
                    }

                    i++;
                }

                markdown.AppendLine(nodeLinks.ToString());
                markdown.AppendLine(string.Empty);
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to generate node documentation ");
                Debug.LogException(ex);
            }

            return (markdown.ToString(), description);
        }

        /// <summary>
        /// Generate a node entry.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="fullName"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        private static string GenerateNodeDocumentation(INodeController node, string fullName, string name, bool fulltype = false)
        {
            StringBuilder markdown = new();

            string[] categorySplit = fullName.Split('/');
            string category = categorySplit.Length > 1 ? string.Join('/', categorySplit[..^1]) : "";

            markdown.AppendLine($"### {name} Node\n");
            if (fulltype)
                markdown.AppendLine($"**Type :** {fullName}");
            markdown.AppendLine($"**Category :** {FormatStringIfEmpty(category)}");
            markdown.AppendLine($"{FormatStringIfEmpty(node.Node.Tooltip)}");
            NodeDocumentationAttribute attr = node.GetType().GetCustomAttribute<NodeDocumentationAttribute>();
            markdown.AppendLine((attr is not null) ? attr.documentation : string.Empty);

            if (string.IsNullOrWhiteSpace(node.Node.Tooltip))
                Debug.LogWarning("Node without a tooltip " + fullName);

            markdown.AppendLine($"#### Inputs");
            markdown.AppendLine("| Name | Type | Description |");
            markdown.AppendLine("| --- | --- | --- |");

            foreach (GraphAnchor input in node.Inputs)
            {
                markdown.AppendLine($"| **{FormatStringIfEmpty(input.Name)}** | {GetAnchorType(input, fulltype)} | {FormatStringIfEmpty(input.Tooltip).Replace("\n", "")} |");
            }

            markdown.AppendLine(string.Empty);
            markdown.AppendLine($"#### Outputs");
            markdown.AppendLine("| Name | Type | Description |");
            markdown.AppendLine("| --- | --- | --- |");

            foreach (GraphAnchor output in node.Outputs)
            {
                markdown.AppendLine($"| **{FormatStringIfEmpty(output.Name)}** | {GetAnchorType(output, fulltype)} | {FormatStringIfEmpty(output.Tooltip).Replace("\n", "")} |");
            }

            markdown.AppendLine(string.Empty);
            markdown.AppendLine("***");

            return markdown.ToString();
        }

        /// <summary>
        /// Generates a anchor entry.
        /// </summary>
        /// <param name="anchor"></param>
        /// <returns></returns>
        private static string GetAnchorType(GraphAnchor anchor, bool fullType)
        {
            return (anchor.AnchorType is AnchorType.TriggerOut or AnchorType.TriggerIn) ? anchor.AnchorType.ToString() :
                fullType ? anchor.Type.Split(',').FirstOrDefault() :
                anchor.Type.Split(',').FirstOrDefault().Split('.').LastOrDefault();
        }

        private static string FormatStringIfEmpty(string source)
        {
            return string.IsNullOrWhiteSpace(source) ? "---" : source;
        }

        /// <summary>
        /// Example : 
        /// In : "Test / Category 1 / Test Node"
        /// Out : test-node
        /// </summary>
        /// <param name="baseName"></param>
        /// <returns></returns>
        public static string FormatNodeName(string baseName)
        {
            return baseName.Split('/').LastOrDefault().Trim().ToLower().Replace(' ', '-');
        }

        private static IReadOnlyList<(string, string)> GetAllAvailableNodes()
        {
            List<Type> types = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x => x.GetTypes())
                  .Where(x => typeof(INodeController).IsAssignableFrom(x)
                    && !x.IsInterface
                    && !x.IsAbstract
                    && x.GetCustomAttribute<DebugNodeAttribute>() is null)
                  .ToList();

            List<(string, string)> nodes = new();

            foreach (Type type in types)
                foreach (string label in NodeLabelAttribute.TryGetLabel(type))
                    nodes.Add((label, type.AssemblyQualifiedName));

            return nodes;
        }

        private class TransactionDispatcher : ITransactionDispatcher
        {
            public void AddIfNotNull(Operation operation, bool reliable) { }
            public void AddIfNotNull(IEnumerable<Operation> operations, bool reliable) { }
        }
    }
}
