using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListClearNode))]
    public class Test_ListClearNode : AbstractNodeTester
    {
        #region Trigger

        /// <summary>
        /// GIVEN :
        ///     - Inputs : 
        ///         - List : list of float { 17f, 34f }
        /// 
        /// THEN :
        ///     - Input list not modified
        ///     - Outputs :
        ///         - Result : empty list of float
        /// </summary>
        [Test]
        public void Clear_ObjectList()
        {
            ListClearNode node = new(this.graphControllerMock.Object);

            List<float> input = new() { 17f, 34f };
            node.Inputs[1].OnTrigger(node.Inputs[1], input);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(2, input.Count);
            List<float> res = node.Outputs[1].Value as List<float>;
            Assert.IsNotNull(res);
            Assert.AreEqual(0, res.Count);
        }

        /// <summary>
        /// GIVEN : 
        ///     - Inputs : 
        ///         - List : null
        /// 
        /// THEN :
        ///     - Outputs
        ///         - Result : empty list of float
        /// </summary>
        [Test]
        public void Clear_NullList()
        {
            ListClearNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].OnTrigger(node.Inputs[1], null);

            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            List<object> res = node.Outputs[1].Value as List<object>;
            Assert.IsNotNull(res);
            Assert.AreEqual(0, res.Count);
        }

        #endregion

        #region Dynamic Input/Output types

        // TODO...

        #endregion
    }
}