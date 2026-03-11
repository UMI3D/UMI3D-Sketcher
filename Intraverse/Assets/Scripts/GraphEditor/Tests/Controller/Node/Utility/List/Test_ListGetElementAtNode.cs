using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListGetElementAtNode))]
    public class Test_ListGetElementAtNode : AbstractNodeTester
    {
        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - list of float {17f, 34f}
        ///         - index 0
        /// THEN :
        ///     - Outputs :
        ///         - result : 17f
        /// </summary>
        [Test]
        public void GetElementAt_ValidIndex()
        {
            ListGetElementAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[0].Trigger(input);
            node.Inputs[1].Trigger(0);

            object res = node.Outputs[0].Value;
            Assert.IsNotNull(res);
            Assert.AreEqual(17f, node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - list of float {17f, 34f}
        ///         - index 4
        /// THEN :
        ///     - Outputs :
        ///         - result : null
        /// </summary>
        [Test]
        public void GetElementAt_OutOfBounds_Too_High()
        {
            ListGetElementAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[0].OnTrigger(node.Inputs[0], input);

            TestDelegate action = () => node.Inputs[1].Trigger(4);

            Assert.DoesNotThrow(action);
            Assert.IsNull(node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - list of float {17f, 34f}
        ///         - index -1
        /// THEN :
        ///     - Outputs :
        ///         - result : null
        /// </summary>
        [Test]
        public void GetElementAt_OutOfBounds_Negative()
        {
            ListGetElementAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[0].OnTrigger(node.Inputs[0], input);

            TestDelegate action = () => node.Inputs[1].Trigger(-1); ;

            Assert.DoesNotThrow(action);
            Assert.IsNull(node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - list of float {17f, 34f}
        ///         - index 0
        /// THEN :
        ///     - Outputs :
        ///         - result : type float
        /// </summary>
        [Test]
        public void SetList_Valid()
        {
            ListGetElementAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[0].Trigger(input);

            Type type = Type.GetType(node.Outputs[0].Type);
            Assert.IsNotNull(type);
            Assert.AreEqual(typeof(float), type);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - list null
        ///         - index 0
        /// THEN :
        ///     - Outputs :
        ///         - result : type object
        /// </summary>
        [Test]
        public void SetList_Null()
        {
            ListGetElementAtNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(null);

            Type type = Type.GetType(node.Outputs[0].Type);
            Assert.IsNotNull(type);
            Assert.AreEqual(typeof(object), type);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - list null
        ///         - index 0
        /// THEN :
        ///     - Outputs :
        ///         - result : type object
        /// </summary>
        [Test]
        public void SetList_NotAList()
        {
            ListGetElementAtNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger("not a list");

            Type type = Type.GetType(node.Outputs[0].Type);
            Assert.IsNotNull(type);
            Assert.AreEqual(typeof(string), type);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}
