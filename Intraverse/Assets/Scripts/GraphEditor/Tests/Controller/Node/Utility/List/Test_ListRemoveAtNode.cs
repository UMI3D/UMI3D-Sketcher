using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListRemoveAtNode))]
    public class Test_ListRemoveAtNode : AbstractNodeTester
    {
        #region Trigger

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of float { 17f }
        ///         - Index : 0
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs :
        ///         - Result : empty list
        /// </summary>
        [Test]
        public void Remove_At_Valid_Index()
        {
            ListRemoveAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 0);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of float { 17f }
        ///         - Index : 1
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs :
        ///         - Result : { 17f }
        /// </summary>
        [Test]
        public void Remove_At_Out_Of_Bounds_Too_High()
        {
            ListRemoveAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], 1);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(17f, result[0]);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of float { 17f }
        ///         - Index : -1
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs
        ///         - Result : { 17f }
        /// </summary>
        [Test]
        public void Remove_At_Out_Of_Bounds_Negative()
        {
            ListRemoveAtNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);
            node.Inputs[2].OnTrigger(node.Inputs[2], -1);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(1, input.Count);
            List<float> result = node.Outputs[1].Value as List<float>;
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(17f, result[0]);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        #endregion

        #region Dynamic Input/Output types

        // TODO...

        #endregion
    }
}