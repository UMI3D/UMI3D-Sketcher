using Intraverse.GraphEditor.Controller.Node.UtilityDate;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Globalization;

namespace Controller.Node.UtilityDate
{
    [TestOf(typeof(GetDatetimeNode))]
    public class Test_GetDatetimeNode : AbstractNodeTester
    {
        [Test]
        public void GetDate_DDMMYYYY()
        {
            GetDatetimeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(GetDatetimeNode.DateFormat.DDMMYYYY);
            DateTime date = DateTime.Now;
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            node.Inputs[0].Trigger(null);

            object res = node.Outputs[1].Value as string;
            Assert.IsNotNull(res);
            Assert.AreEqual(date.ToString("dd/MM/yyyy", new CultureInfo("fr-FR")), res);
            Assert.IsTrue(trigger);
        }

        [Test]
        public void GetDate_MMDDYYYY()
        {
            GetDatetimeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(GetDatetimeNode.DateFormat.MMDDYYYY);
            DateTime date = DateTime.Now;
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            node.Inputs[0].Trigger(null);

            object res = node.Outputs[1].Value as string;
            Assert.IsNotNull(res);
            Assert.AreEqual(date.ToString("MM/dd/yyyy", new CultureInfo("en-US")), res);
            Assert.IsTrue(trigger);
        }

        [Test]
        public void GetDate_FullUS()
        {
            GetDatetimeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(GetDatetimeNode.DateFormat.FullUS);
            DateTime date = DateTime.Now;
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            node.Inputs[0].Trigger(null);

            object res = node.Outputs[1].Value as string;
            Assert.IsNotNull(res);
            Assert.AreEqual(date.ToString("dddd, MMMM dd, yyyy", new CultureInfo("en-US")), res);
            Assert.IsTrue(trigger);
        }

        [Test]
        public void GetDate_FullFR()
        {
            GetDatetimeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(GetDatetimeNode.DateFormat.FullFR);
            DateTime date = DateTime.Now;
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            node.Inputs[0].Trigger(null);

            object res = node.Outputs[1].Value as string;
            Assert.IsNotNull(res);
            Assert.AreEqual(date.ToString("dddd dd MMMM yyyy", new CultureInfo("fr-FR")), res);
            Assert.IsTrue(trigger);
        }
    }
}
