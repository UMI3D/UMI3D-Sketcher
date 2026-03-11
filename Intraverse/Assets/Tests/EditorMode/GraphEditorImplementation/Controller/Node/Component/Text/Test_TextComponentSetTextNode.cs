using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Implementation.Controller.Node.Component.Text;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Component.Text
{
    [TestOf(typeof(TextComponentSetTextNode))]
    public class Test_TextComponentSetTextNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private TwinAsset asset;

        private UIText text;

        private UIImage image;

        private GameObject go;

        [SetUp]
        public override void SetUp()
        {
            base.SetUp();

            this.go = new();
            this.asset = this.go.AddComponent<TwinAsset>();

            GameObject imageGo = new();
            this.image = imageGo.AddComponent<UIImage>();

            GameObject textGo = new();
            this.text = textGo.AddComponent<UIText>();
        }

        [TearDown]
        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.go);
            GameObject.DestroyImmediate(this.image.gameObject);
            GameObject.DestroyImmediate(this.text.gameObject);
        }

        #endregion

        #region 

        [Test]
        public void SetText_NullUsers()
        {
            // GIVEN
            TextComponentSetTextNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            ComponentText component = new(this.text, this.image, this.umi3dServerMock.Object, this.loggerMock.Object);
            node.Inputs[1].Trigger(component);
            string newText = "New Text";
            node.Inputs[2].Trigger(newText);
            node.Inputs[3].Trigger(null);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            Assert.AreEqual(newText, component.Umi3dText.Text.GetValue());
            Assert.AreNotEqual(newText, component.Text);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
            ops.Count() == 2
            && (string)(ops.First() as SetEntityProperty).value == newText), true), Times.Once);
        }

        [Test]
        public void SetText_Users()
        {
            // GIVEN
            TextComponentSetTextNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            ComponentText component = new(this.text, this.image, this.umi3dServerMock.Object, this.loggerMock.Object);
            node.Inputs[1].Trigger(component);
            string newText = "New Text";
            node.Inputs[2].Trigger(newText);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[3].Trigger(users);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            foreach (UMI3DUser u in users)
                Assert.AreEqual(newText, component.Umi3dText.Text.GetValue(u));

            Assert.AreNotEqual(newText, component.Text);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops.Count() == users.Count
                && (string)(ops.First() as SetEntityProperty).value == newText
                && (ops.First() as SetEntityProperty).users.Count == 1),
                true), Times.Once());
        }

        #endregion
    }
}
