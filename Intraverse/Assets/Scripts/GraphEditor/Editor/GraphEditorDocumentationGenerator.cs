using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Editor
{
    public static class GraphEditorDocumentationGenerator
    {
        [MenuItem("Sketcher/Graph Editor/Generate Documentation")]
        private static void Generate() => Generate("", "");

        private const string SKETCHER_VERSION_TAG = "{{sketcher-version}}";
        private const string NODE_LINKS_TAG = "{{node-links}}";
        private const string NODE_LIST_TAG = "{{node-list}}";
        private const string NODE_COUNT_TAG = "{{node-count}}";

        private const string NODE_ID_TAG = "{{node-id}}";
        private const string NODE_NAME_TAG = "{{node-name}}";
        private const string NODE_CATEGORY_TAG = "{{node-category}}";
        private const string NODE_DESCRIPTION_TAG = "{{node-description}}";
        private const string NODE_EXTRA_INFORMATION_TAG = "{{node-extra-information}}";
        private const string NODE_INPUTS_TAG = "{{node-inputs}}";
        private const string NODE_OUTPUTS_TAG = "{{node-outputs}}";

        public const string MANUAL_FILE_NAME = "graph-editor-node-manual.html";

        public static void Generate(string version, string outputPath)
        {
            string baseTemplatePath = Application.dataPath + "/../";

            try
            {
                string htmlBasePath = Path.Combine(baseTemplatePath, "GraphEditor", "index.html");
                string nodeTemplatePath = Path.Combine(baseTemplatePath, "GraphEditor", "node-template.html");

                string htmlPage = File.ReadAllText(htmlBasePath);
                string nodeTemplate = File.ReadAllText(nodeTemplatePath);

                GraphController controllerFake = new();

                string nodeList = "";

                string nodeLinks = "";

                int i = 0;
                foreach ((string fullName, string type) in GetAllAvailableNodes().OrderBy(n => n.Item1))
                {
                    try
                    {
                        Type t = Type.GetType(type);
                        INodeController node = Activator.CreateInstance(t, new object[] { controllerFake }) as INodeController;

                        nodeList += GenerateNodeDocumentation(node, fullName, nodeTemplate);
                        nodeLinks += $"<a href=\"#{FormatNodeName(fullName)}\" style=\"display: block;\">{fullName}</a>";
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("Impossible to generate documentation for node " + fullName);
                        Debug.LogException(ex);
                    }

                    i++;
                }

                htmlPage = htmlPage.Replace(SKETCHER_VERSION_TAG, version);
                htmlPage = htmlPage.Replace(NODE_LINKS_TAG, nodeLinks);
                htmlPage = htmlPage.Replace(NODE_LIST_TAG, nodeList);
                htmlPage = htmlPage.Replace(NODE_COUNT_TAG, i.ToString());

                if (string.IsNullOrWhiteSpace(outputPath))
                    outputPath = Path.Combine(baseTemplatePath, "GraphEditor", "output", "node-manual.html");
                File.WriteAllText(outputPath, htmlPage);

                Debug.Log("Graph editor node manual generated : " + outputPath);
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to generate node documentation ");
                Debug.LogException(ex);
            }
        }

        /// <summary>
        /// Generate a node entry.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="fullName"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        private static string GenerateNodeDocumentation(INodeController node, string fullName, string template)
        {
            string res = template;

            string name = fullName.Split("/").Last();

            string[] categorySplit = fullName.Split('/');
            string category = categorySplit.Length > 1 ? string.Join('/', categorySplit[..^1]) : "";

            res = res.Replace(NODE_ID_TAG, FormatNodeName(fullName));
            res = res.Replace(NODE_NAME_TAG, name + " Node");
            res = res.Replace(NODE_CATEGORY_TAG, FormatStringIfEmpty(category));
            res = res.Replace(NODE_DESCRIPTION_TAG, node.Node.Tooltip);

            NodeDocumentationAttribute attr = node.GetType().GetCustomAttribute<NodeDocumentationAttribute>();
            res = res.Replace(NODE_EXTRA_INFORMATION_TAG, (attr is not null) ? attr.documentation.Replace("\n", "<br>") : string.Empty);

            if (string.IsNullOrWhiteSpace(node.Node.Tooltip))
                Debug.LogWarning("Node without a tooltip " + fullName);

            string inputTable = "";

            foreach (GraphAnchor input in node.Inputs)
            {
                inputTable += $"\t\t\t<tr>\r\n\t\t\t\t<th scope=\"row\">{FormatStringIfEmpty(input.Name)}</th>\r\n\t\t\t\t<td> {GetAnchorType(input)}</td>\r\n\t\t\t\t<td>{FormatStringIfEmpty(input.Tooltip)}</td>\r\n\t\t\t</tr>";
            }

            res = res.Replace(NODE_INPUTS_TAG, inputTable);

            string outputTable = "";

            foreach (GraphAnchor output in node.Outputs)
            {
                outputTable += $"\t\t\t<tr>\r\n\t\t\t\t<th scope=\"row\">{FormatStringIfEmpty(output.Name)}</th>\r\n\t\t\t\t<td> {GetAnchorType(output)}</td>\r\n\t\t\t\t<td>{FormatStringIfEmpty(output.Tooltip)}</td>\r\n\t\t\t</tr>";
            }

            res = res.Replace(NODE_OUTPUTS_TAG, outputTable);

            return res;
        }

        /// <summary>
        /// Generates a anchor entry.
        /// </summary>
        /// <param name="anchor"></param>
        /// <returns></returns>
        private static string GetAnchorType(GraphAnchor anchor)
        {
            return (anchor.AnchorType is AnchorType.TriggerOut or AnchorType.TriggerIn) ? anchor.AnchorType.ToString() : anchor.Type.Split(',').FirstOrDefault().Split('.').LastOrDefault();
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
    }
}
