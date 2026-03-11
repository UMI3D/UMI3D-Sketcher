using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestFixture, TestOf(typeof(ListLengthNode))]
    public class Test_ListLengthNode : AbstractNodeTester
    {
        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List of float { 17f, 34f }
        ///         
        /// THEN :
        ///     - Outputs :
        ///         - Length 2
        /// 
        /// </summary>
        [Test]
        public void GetLength_ListOfFloat()
        {
            var input = new List<float>() { 17f, 34f };

            ListLengthNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].OnTrigger(node.Inputs[0], input);

            Assert.AreEqual(input.Count, node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN :
        ///     - Inputs :
        ///         - List of float { 17f, 34f }
        ///         
        /// THEN :
        ///     - Outputs :
        ///         - Length 2
        /// 
        /// </summary>
        [Test]
        public void GetLength_NullList()
        {
            ListLengthNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].OnTrigger(node.Inputs[0], null);

            Assert.AreEqual(0, node.Outputs[0].Value);
        }
    }
}
