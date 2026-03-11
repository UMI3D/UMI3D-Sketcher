using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(UploadRequestNode))]
    public class Test_UploadRequestNode : AbstractUMI3DBusinessNodeTest
    {
        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            UploadRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(null);
            string url = "www.url.com";
            node.Inputs[2].Trigger(url);
            List<string> acceptedExtensions = new() { ".jpg", ".png" };
            node.Inputs[3].Trigger(acceptedExtensions);
            bool allowMultipleFiles = false;
            node.Inputs[4].Trigger(allowMultipleFiles);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<UploadFileToServerRequest>(op =>
                op.url == url
                && op.allowMultipleFiles == allowMultipleFiles
                && op.extensions.Count == acceptedExtensions.Count
                && op.users.Count == 0
                && op.headers.Count == 0
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            UploadRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[1].Trigger(users);
            string url = "www.url.com";
            node.Inputs[2].Trigger(url);
            List<string> acceptedExtensions = new() { ".jpg", ".png" };
            node.Inputs[3].Trigger(acceptedExtensions);
            bool allowMultipleFiles = false;
            node.Inputs[4].Trigger(allowMultipleFiles);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<UploadFileToServerRequest>(op =>
                op.url == url
                && op.allowMultipleFiles == allowMultipleFiles
                && op.extensions.Count == acceptedExtensions.Count
                && op.users.Count == users.Count
                && op.headers.Count == 0
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_Users_Headers_empty()
        {
            // GIVEN
            UploadRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[1].Trigger(users);
            string url = "www.url.com";
            node.Inputs[2].Trigger(url);
            List<string> acceptedExtensions = new() { ".jpg", ".png" };
            node.Inputs[3].Trigger(acceptedExtensions);
            bool allowMultipleFiles = false;
            node.Inputs[4].Trigger(allowMultipleFiles);
            List<string> keys = new();
            node.Inputs[5].Trigger(keys);
            List<string> contents = new();
            node.Inputs[6].Trigger(contents);

            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<UploadFileToServerRequest>(op =>
                op.url == url
                && op.allowMultipleFiles == allowMultipleFiles
                && op.extensions.Count == acceptedExtensions.Count
                && op.users.Count == users.Count
                && op.headers.Count == keys.Count
                && op.headers.Count == contents.Count
                && Match(keys, contents, op.headers)
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_Users_Headers_Different_Count()
        {
            // GIVEN
            UploadRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[1].Trigger(users);
            string url = "www.url.com";
            node.Inputs[2].Trigger(url);
            List<string> acceptedExtensions = new() { ".jpg", ".png" };
            node.Inputs[3].Trigger(acceptedExtensions);
            bool allowMultipleFiles = false;
            node.Inputs[4].Trigger(allowMultipleFiles);
            List<string> keys = new() { "MyKey", "OtherKey" };
            node.Inputs[5].Trigger(keys);
            List<string> contents = new() { "MyContent" };
            node.Inputs[6].Trigger(contents);

            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<UploadFileToServerRequest>(op =>
                op.url == url
                && op.allowMultipleFiles == allowMultipleFiles
                && op.extensions.Count == acceptedExtensions.Count
                && op.users.Count == users.Count
                && op.headers.Count == 0
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_Users_Headers()
        {
            // GIVEN
            UploadRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[1].Trigger(users);
            string url = "www.url.com";
            node.Inputs[2].Trigger(url);
            List<string> acceptedExtensions = new() { ".jpg", ".png" };
            node.Inputs[3].Trigger(acceptedExtensions);
            bool allowMultipleFiles = false;
            node.Inputs[4].Trigger(allowMultipleFiles);
            List<string> keys = new() { "MyKey" };
            node.Inputs[5].Trigger(keys);
            List<string> contents = new() { "MyContent" };
            node.Inputs[6].Trigger(contents);

            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<UploadFileToServerRequest>(op =>
                op.url == url
                && op.allowMultipleFiles == allowMultipleFiles
                && op.extensions.Count == acceptedExtensions.Count
                && op.users.Count == users.Count
                && op.headers.Count == keys.Count
                && op.headers.Count == contents.Count
                && Match(keys, contents, op.headers)
            ), true), Times.Once);
        }

        private static bool Match(List<string> keys, List<string> contents, Dictionary<string, string> headers)
        {
            if (headers.Count == 0) return true;

            return headers
                .Zip(keys, (h, k) => (h, k))
                .Zip(contents, (a, c) => (a.h, a.k, c))
                .All(k => k.h.Key == k.k && k.h.Value == k.c);
        }
    }
}
