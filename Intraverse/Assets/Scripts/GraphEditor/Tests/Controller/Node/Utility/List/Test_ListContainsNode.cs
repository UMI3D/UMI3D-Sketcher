using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListContainsNode))]
    public class Test_ListContainsNode : AbstractNodeTester
    {
        #region Trigger

        /// <summary>
        /// Situation :
        ///     - Inputs :
        ///         - list of float {17f, 34f}
        ///         - value 34f
        /// Expected :
        ///     - Output :
        ///         - Contains : True
        /// </summary>
        [Test]
        public void Contains_Existing_Float_In_Float_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 34f);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(true, node.Outputs[1].Value);
        }

        /// <summary>
        /// Situation :
        ///     - Inputs :
        ///         - list of float {17f, 34f}
        ///         - value 0f
        /// Expected :
        ///     - Outputs :
        ///         - Contains : False
        /// </summary>
        [Test]
        public void Contains_Non_Existing_Float_In_Float_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 0f);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(false, node.Outputs[1].Value);
        }

        private class Foo { }

        /// <summary>
        /// Situation :
        ///     - Inputs :
        ///         - list of Foo {foo1, foo2}
        ///         - value foo1
        /// Expected :
        ///     - Outputs :
        ///         - Contains : True
        /// </summary>
        [Test]
        public void Contains_Existing_Object_In_Object_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            Foo foo1 = new(), foo2 = new();
            List<Foo> input = new() { foo1, foo2 };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], foo1);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(true, node.Outputs[1].Value);
        }

        /// <summary>
        /// Situation : 
        ///     - Inputs :
        ///         - list of Foo {foo1, foo2}
        ///         - value foo3
        /// Expected :
        ///     - Outputs :
        ///         - Contains : False
        /// </summary>
        [Test]
        public void Contains_Non_Existing_Object_In_Object_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            Foo foo1 = new(), foo2 = new(), foo3 = new();
            List<Foo> input = new() { foo1, foo2 };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], foo3);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(false, node.Outputs[1].Value);
        }

        /// <summary>
        /// Situation :
        ///     - Inputs :
        ///         - list of Foo {foo1, foo2}
        ///         - value null
        /// Expected :
        ///     - Outputs :
        ///         - Contains : False
        /// </summary>
        [Test]
        public void Contains_Null_Object_In_Object_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            Foo foo1 = new(), foo2 = new();
            List<Foo> input = new() { foo1, foo2 };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], null);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(false, node.Outputs[1].Value);
        }

        /// <summary>
        /// Situation :
        ///     - Inputs :
        ///         - null
        ///         - value Foo
        /// Expected :
        ///     - Outputs :
        ///         - Contains : False
        /// </summary>
        [Test]
        public void Contains_Object_In_Null_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].OnTrigger(node.Inputs[1], null);
            node.Inputs[2].OnTrigger(node.Inputs[2], new Foo());

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(false, node.Outputs[1].Value);
        }

        /// <summary>
        /// Situation :
        ///     - Inputs :
        ///         - null
        ///         - value null
        /// Expected :
        ///     - Outputs :
        ///         - Contains : False
        /// </summary>
        [Test]
        public void Contains_Null_Object_In_Null_List()
        {
            ListContainsNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].OnTrigger(node.Inputs[1], null);
            node.Inputs[2].OnTrigger(node.Inputs[2], null);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(false, node.Outputs[1].Value);
        }

        #endregion
    }
}