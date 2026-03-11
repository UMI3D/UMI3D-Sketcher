using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.Controller.Node.Utility;
using Intraverse.GraphEditor.Controller.Node.UtilityVector;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Controller.Node
{
    public class Test_NodeFilters
    {
        [Test]
        public void AllNodesHaveCoreFilter()
        {
            HashSet<Type> nodesToIgnore = new()
            {
                typeof(SplitterNode),
                typeof(Vector2Node),
                typeof(Vector3Node),
                typeof(Vector4Node),
                typeof(QuaternionInverseNode),
                typeof(QuaternionMultiplyNode),
                typeof(RotateVectorNode),
                typeof(VectorOperationNode),
                typeof(FileFromPathNode)
            };

            // GIVEN
            List<Type> nodes = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "Intraverse.GraphEditor.Controller").GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface && typeof(INodeController).IsAssignableFrom(t) && !nodesToIgnore.Contains(t))
                .ToList();

            // WHEN
            bool success = true;
            List<Type> failedNodes = new();
            foreach (Type node in nodes)
            {
                if (node.GetCustomAttribute(typeof(NodeFiltersAttribute), true) is not NodeFiltersAttribute attr
                    || !attr.Filters.Contains(NodeFilters.CORE))
                {
                    success = false;
                    failedNodes.Add(node);
                }
            }

            // THEN
            if (!success)
            {
                Assert.Fail($"Not all nodes have the CORE filter. Failed nodes: {string.Join(", ", failedNodes.Select(n => n.Name))}");
            }
        }
    }
}

