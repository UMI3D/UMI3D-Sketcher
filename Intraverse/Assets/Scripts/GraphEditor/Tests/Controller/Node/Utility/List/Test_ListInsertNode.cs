using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListInsertNode))]
    public class Test_ListInsertNode : AbstractNodeTester
    {

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List of float { 17f, 34f }
        ///         - Value { 89f }
        ///         - Index 0
        ///         
        /// THEN :
        ///     - Input list is not modified
        ///     - Outputs :
        ///         - List of float { 89f, 17f, 34f }
        /// 
        /// </summary>
        [Test]
        public void Insert_Float_In_Float_List_ValidIndex()
        {
            ListInsertNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 89f);
            node.Inputs[3].OnTrigger(node.Inputs[3], 0);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(2, input.Count);
            List<float> res = node.Outputs[1].Value as List<float>;
            Assert.NotNull(res);
            Assert.AreEqual(3, res.Count);
            Assert.AreEqual(89f, res[0]);
            Assert.AreEqual(17f, res[1]);
            Assert.AreEqual(34f, res[2]);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List of float { 17f, 34f }
        ///         - Value { 89f }
        ///         - Index 3
        ///         
        /// THEN :
        ///     - Input list is not modified
        ///     - Outputs :
        ///         - List of float { 17f, 34f }
        /// 
        /// </summary>
        [Test]
        public void Insert_Float_In_Float_List_OutOfBounds_TooHigh()
        {
            ListInsertNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 89f);
            node.Inputs[3].OnTrigger(node.Inputs[3], 3);

            TestDelegate action = () => node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.DoesNotThrow(action);
            Assert.AreEqual(2, input.Count);
            List<float> res = node.Outputs[1].Value as List<float>;
            Assert.NotNull(res);
            Assert.AreEqual(2, res.Count);
            Assert.AreEqual(17f, res[0]);
            Assert.AreEqual(34f, res[1]);
            this.loggerMock.Verify(x => x.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List of float { 17f, 34f }
        ///         - Value { 89f }
        ///         - Index -1
        ///         
        /// THEN :
        ///     - Input list is not modified
        ///     - Outputs :
        ///         - List of float { 17f, 34f }
        /// 
        /// </summary>
        [Test]
        public void Insert_Float_In_Float_List_OutOfBounds_Negative()
        {
            ListInsertNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 89f);
            node.Inputs[3].OnTrigger(node.Inputs[3], -1);

            TestDelegate action = () => node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.DoesNotThrow(action);
            Assert.AreEqual(2, input.Count);
            List<float> res = node.Outputs[1].Value as List<float>;
            Assert.NotNull(res);
            Assert.AreEqual(2, res.Count);
            Assert.AreEqual(17f, res[0]);
            Assert.AreEqual(34f, res[1]);
            this.loggerMock.Verify(x => x.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }
    }
}