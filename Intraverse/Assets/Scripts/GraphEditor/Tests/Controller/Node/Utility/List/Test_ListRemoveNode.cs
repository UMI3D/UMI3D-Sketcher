using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListAddNode))]
    public class Test_ListRemoveNode : AbstractNodeTester
    {
        #region Trigger

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of float { 17f }
        ///         - Value : 17f
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs :
        ///         - Result : empty list
        /// </summary>
        [Test]
        public void Remove_Float_From_FloatList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 17f);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// GIVEN : 
        ///     - Inputs : 
        ///         - List : list of float { 17f }
        ///         - Value : 34f
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs :
        ///         - Result : empty list
        /// </summary>
        [Test]
        public void Remove_NonExisting_Float_From_FloatList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 34f);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(17f, result[0]);
        }

        private class Foo { }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of Foo { Foo1, Foo2 }
        ///         - Value : Foo1
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs
        ///         - Result : { Foo2 }
        /// </summary>
        [Test]
        public void Remove_Object_From_ObjectList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            Foo foo1 = new(), foo2 = new();

            List<Foo> input = new() { foo1, foo2 };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], foo1);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(2, input.Count);
            List<Foo> result = node.Outputs[1].Value as List<Foo>;
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(foo2, result[0]);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of Foo { Foo1, Foo2 }
        ///         - Value : Foo3
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs :
        ///         - Result : { Foo2 }
        /// </summary>
        [Test]
        public void Remove_NonExisting_Object_From_ObjectList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            Foo foo1 = new(), foo2 = new(), foo3 = new();

            List<Foo> input = new() { foo1, foo2 };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], foo3);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(2, input.Count);
            List<Foo> result = node.Outputs[1].Value as List<Foo>;
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(foo1, result[0]);
            Assert.AreEqual(foo2, result[1]);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : null
        ///         - Value : Foo
        /// 
        /// THEN :
        ///     - Outputs :
        ///         - Result : empty object { }
        /// </summary>
        public void Remove_Object_From_NullList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].OnTrigger(node.Inputs[1], null);
            node.Inputs[2].OnTrigger(node.Inputs[2], new Foo());

            TestDelegate action = () => node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.DoesNotThrow(action);
            List<object> result = node.Outputs[1].Value as List<object>;
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : null
        ///         - Value : null
        ///     
        /// THEN :
        ///     - Outputs :
        ///         - Result : empty object { }
        /// </summary>
        [Test]
        public void Remove_Null_From_NullList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].OnTrigger(node.Inputs[1], null);
            node.Inputs[2].OnTrigger(node.Inputs[2], null);

            TestDelegate action = () => node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.DoesNotThrow(action);
            List<object> result = node.Outputs[1].Value as List<object>;
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of Foo { foo }
        ///         - Value : null
        /// 
        /// THEN :
        ///     - Outputs :
        ///         - Result : list of Foo { foo }
        /// </summary>
        [Test]
        public void Remove_Null_From_ObjectList()
        {
            ListRemoveNode node = new(this.graphControllerMock.Object);

            Foo foo1 = new();
            List<Foo> input = new() { foo1 };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], null);

            TestDelegate action = () => node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.DoesNotThrow(action);
            List<Foo> result = node.Outputs[1].Value as List<Foo>;
            Assert.IsNotNull(result, node.Outputs[1].Value?.ToString());
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(foo1, result[0]);
        }

        #endregion

        #region Dynamic Input/Output types

        // TODO...

        #endregion
    }
}