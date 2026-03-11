using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Implementation.Controller.Node.Component.Text;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Component.Text
{
    [TestOf(typeof(TextComponentGetTextNode))]
    public class Test_TextComponentGetTextNode : AbstractUMI3DBusinessNodeTest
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
        public void GetText_NullUser()
        {
            // GIVEN
            TextComponentGetTextNode node = new(this.graphControllerMock.Object);
            ComponentText component = new(this.text, this.image, this.umi3dServerMock.Object, this.loggerMock.Object);
            component.Text = "Test";
            node.Inputs[1].Trigger(component);
            node.Inputs[2].Trigger(null);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            Assert.AreEqual(component.Text, node.Outputs[1].Value);
        }

        [Test]
        public void GetText_User()
        {
            // GIVEN
            TextComponentGetTextNode node = new(this.graphControllerMock.Object);
            ComponentText component = new(this.text, this.image, this.umi3dServerMock.Object, this.loggerMock.Object);
            UMI3DUser user = new();
            component.Umi3dText.Text.SetValue(user, "Test");
            component.Umi3dText.Text.SetValue("Default text");
            node.Inputs[1].Trigger(component);
            node.Inputs[2].Trigger(user);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            Assert.AreEqual(component.Umi3dText.Text.GetValue(user), node.Outputs[1].Value);
        }

        #endregion
    }
}
