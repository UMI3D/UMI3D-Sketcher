using Intraverse.GraphEditor.Controller.Node.UtilityString;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using UnityEngine;

namespace Controller.Node.UtilityString
{
    [TestFixture, TestOf(typeof(IsStringNullOrEmptyNode))]
    public class Test_IsStringNullOrEmptyNode : AbstractNodeTester
    {
        private void Test(object value, bool isWhiteSpace, bool expectedResult)
        {
            IsStringNullOrEmptyNode node = new(this.graphControllerMock.Object);

            node.Inputs[0].OnTrigger(node.Inputs[0], value);
            node.Inputs[1].OnTrigger(node.Inputs[1], isWhiteSpace);

            Assert.IsTrue(node.Outputs[0].Value is bool);
            Assert.AreEqual(expectedResult, (bool)node.Outputs[0].Value);
        }

        /// <summary>
        /// Input :
        ///     - Value : "Intraverse"
        ///     - Or Whitespace : False
        /// 
        /// Expected :
        ///     - Result : False
        /// </summary>
        [Test]
        public void SimpleString_NoWhitespace()
        {
            Test("Intraverse", false, false);
        }

        /// <summary>
        /// Input :
        ///     - Value : "Intraverse"
        ///     - Or Whitespace : True
        /// 
        /// Expected :
        ///     - Result : False
        /// </summary>
        [Test]
        public void SimpleString_Whitespace()
        {
            Test("Intraverse", true, false);
        }

        /// <summary>
        /// Input :
        ///     - Value : Vector 3
        ///     - Or Whitespace : False
        /// 
        /// Expected :
        ///     - Result : True
        /// </summary>
        [Test]
        public void Object_NoWhitespace()
        {
            Test(Vector3.one, false, true);
        }

        /// <summary>
        /// Input :
        ///     - Value : Vector 3
        ///     - Or Whitespace : True
        /// 
        /// Expected :
        ///     - Result : True
        /// </summary>
        [Test]
        public void Object_Whitespace()
        {
            Test(Vector3.one, true, true);
        }

        /// <summary>
        /// Input :
        ///     - Value : ""
        ///     - Or Whitespace : False
        /// 
        /// Expected :
        ///     - Result : True
        /// </summary>
        [Test]
        public void EmptyString_NoWhitespace()
        {
            Test(string.Empty, false, true);
        }

        /// <summary>
        /// Input :
        ///     - Value : ""
        ///     - Or Whitespace : True
        /// 
        /// Expected :
        ///     - Result : True
        /// </summary>
        [Test]
        public void EmptyString_Whitespace()
        {
            Test(string.Empty, true, true);
        }

        /// <summary>
        /// Input :
        ///     - Value : " "
        ///     - Or Whitespace : False
        /// 
        /// Expected :
        ///     - Result : False
        /// </summary>
        [Test]
        public void Whitespace_NoWhitespace()
        {
            Test(" ", false, false);
        }

        /// <summary>
        /// Input :
        ///     - Value : " "
        ///     - Or Whitespace : True
        /// 
        /// Expected :
        ///     - Result : True
        /// </summary>
        [Test]
        public void Whitespace_Whitespace()
        {
            Test(" ", true, true);
        }

        /// <summary>
        /// Input :
        ///     - Value : "     "
        ///     - Or Whitespace : False
        /// 
        /// Expected :
        ///     - Result : False
        /// </summary>
        [Test]
        public void Whitespaces_NoWhitespace()
        {
            Test("     ", false, false);
        }

        /// <summary>
        /// Input :
        ///     - Value : "    "
        ///     - Or Whitespace : True
        /// 
        /// Expected :
        ///     - Result : True
        /// </summary>
        [Test]
        public void Whitespaces_Whitespace()
        {
            Test("     ", true, true);
        }

        /// <summary>
        /// Input :
        ///     - Value : "\n"
        ///     - Or Whitespace : False
        /// 
        /// Expected :
        ///     - Result : False
        /// </summary>
        [Test]
        public void EndOfLine_NoWhitespace()
        {
            Test("\n", false, false);
        }

        /// <summary>
        /// Input :
        ///     - Value : "\n"
        ///     - Or Whitespace : True
        /// 
        /// Expected :
        ///     - Result : False
        /// </summary>
        [Test]
        public void EndOfLine_Whitespace()
        {
            Test("\n", true, true);
        }
    }
}
