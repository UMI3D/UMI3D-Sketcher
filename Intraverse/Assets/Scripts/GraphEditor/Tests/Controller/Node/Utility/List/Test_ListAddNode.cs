using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListAddNode))]
    public class Test_ListAddNode : AbstractNodeTester
    {
        #region Trigger

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List : list of float { 17f }
        ///         - Value : 17f
        ///         - Only if don't exist : False
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs
        ///         - Result : a list of float { 17f }
        /// </summary>
        [Test]
        public void Add_Float_To_FloatList()
        {
            ListAddNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].Trigger(input);
            node.Inputs[2].Trigger(17f);
            node.Inputs[3].Trigger(false);

            node.Inputs[0].Trigger(null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(17f, result[0]);
            Assert.AreEqual(17f, result[1]);
        }

        /// <summary>
        /// Situtation :
        ///     - Inputs :
        ///         - List : list of float { 17f }
        ///         - Value : 17f
        ///         - Only if don't exist : True
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs
        ///         - Result : a list of float { 17f }
        /// </summary>
        [Test]
        public void Add_Float_To_FloatList_OnlyIfExist()
        {
            ListAddNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].Trigger(input);
            node.Inputs[2].Trigger(17f);
            node.Inputs[3].Trigger(true);

            node.Inputs[0].Trigger(null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(17f, result[0]);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List : list of float { 17f }
        ///         - Value : 89
        ///         - Only if don't exist : False
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs
        ///         - Result : a list of float { 17f, 89f }
        /// </summary>
        [Test]
        public void Add_Int_To_FloatList()
        {
            ListAddNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].Trigger(input);
            node.Inputs[2].Trigger(89);
            node.Inputs[3].Trigger(false);

            node.Inputs[0].Trigger(null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(17f, result[0]);
            Assert.AreEqual(89f, result[1]);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : empty lost of Foo
        ///         - Value : new Bar()
        ///         - Only if don't exist : False
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs
        ///         - Result : a list of Foo { Bar object }
        /// </summary>
        [Test]
        public void Add_SubClassA_To_ClassA()
        {
            ListAddNode node = new(this.graphControllerMock.Object);
            Bar obj = new();
            List<Foo> input = new();
            node.Inputs[1].Trigger(input);
            node.Inputs[2].Trigger(obj);
            node.Inputs[3].Trigger(false);

            node.Inputs[0].Trigger(null);

            Assert.AreEqual(0, input.Count);
            List<Foo> result = node.Outputs[1].Value as List<Foo>;
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(obj, result[0]);
        }

        /// <summary>
        /// GIVEN : 
        ///     Inputs :
        ///         - List : null
        ///         - Value : 17f
        ///         - Only if don't exist : False
        /// 
        /// THEN :
        ///     - Outputs
        ///         - Result : list of object { 17f }
        /// </summary>
        [Test]
        public void Add_Float_To_NullList()
        {
            ListAddNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(17f);
            node.Inputs[3].Trigger(false);

            TestDelegate trigger = () => node.Inputs[0].Trigger(null);

            Assert.DoesNotThrow(trigger);
            List<object> result = node.Outputs[1].Value as List<object>;
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(17f, result[0]);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of float { 17f }
        ///         - Value : null
        ///         - Only if don't exist : False
        /// 
        /// THEN :
        ///     - Outputs
        ///         - Result : list of float { 17f }
        /// </summary>
        [Test]
        public void Add_Null_To_FloatList()
        {
            ListAddNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].Trigger(input);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(false);

            TestDelegate trigger = () => node.Inputs[0].Trigger(null);

            Assert.DoesNotThrow(trigger);
            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(17f, result[0]);
        }

        /// <summary>
        /// GIVEN : 
        ///     - Inputs :
        ///     - List : null
        ///     - Value : null
        ///     - Only if don't exist : False
        /// 
        /// THEN :
        ///     - Outputs
        ///         - Result : list of object {}
        /// </summary>
        [Test]
        public void Add_Null_To_NullList()
        {
            ListAddNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].OnTrigger(node.Inputs[1], null);
            node.Inputs[2].OnTrigger(node.Inputs[2], null);
            node.Inputs[3].OnTrigger(node.Inputs[3], false);

            TestDelegate trigger = () => node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.DoesNotThrow(trigger);
            List<object> result = node.Outputs[1].Value as List<object>;
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        #endregion

        #region Dynamic Input/Output types

        // TODO...

        #endregion

        private class Foo
        {

        }

        private class Bar : Foo
        {

        }
    }
}
