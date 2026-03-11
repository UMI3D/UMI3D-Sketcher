using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Properties
{
    [TestOf(typeof(GetAllServerUsersNode))]
    public class Test_GetAllServerUsersNode : AbstractUMI3DBusinessNodeTest
    {
        private UMI3DUserEvent onUserActive, onUserLeave;

        public override void SetUp()
        {
            base.SetUp();

            this.onUserActive = new UMI3DUserEvent();
            this.onUserLeave = new UMI3DUserEvent();

            this.umi3dServerMock.Setup(s => s.OnUserActive).Returns(this.onUserActive);
            this.umi3dServerMock.Setup(s => s.OnUserLeave).Returns(this.onUserLeave);
        }

        [Test]
        public void GetAllServerUsers()
        {
            // GIVEN
            GetAllServerUsersNode node = new(this.graphControllerMock.Object, this.umi3dServerMock.Object);

            // WHEN
            this.umi3dServerMock.Setup(s => s.Users()).Returns(new List<UMI3DUser>()
            {
                new(),
                new UMI3DServerUser(new()),
                new UMI3DServerUser(new()),
            });
            this.onUserActive.Invoke(new UMI3DUser());

            var users = node.Outputs[0].Value as IEnumerable<UMI3DUser>;
            Assert.IsNotNull(users);
            Assert.AreEqual(2, users.Count());
            Assert.AreEqual(2, users.Where(u => u is UMI3DServerUser).Count());

            this.umi3dServerMock.Setup(s => s.Users()).Returns(new List<UMI3DUser>()
            {
                new(),
                new UMI3DServerUser(new()),
            });
            this.onUserLeave.Invoke(new UMI3DUser());

            users = node.Outputs[0].Value as IEnumerable<UMI3DUser>;
            Assert.AreEqual(1, users.Count());
            Assert.AreEqual(1, users.Where(u => u is UMI3DServerUser).Count());
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            GetAllServerUsersNode node = new(this.graphControllerMock.Object, this.umi3dServerMock.Object);
            node.OnDelete();

            // WHEN
            this.umi3dServerMock.Setup(s => s.Users()).Returns(new List<UMI3DUser>()
            {
                new(),
                new UMI3DServerUser(new()),
                new UMI3DServerUser(new()),
            });
            this.onUserActive.Invoke(new UMI3DUser());

            Assert.AreEqual(0, (node.Outputs[0].Value as IEnumerable<UMI3DUser>).Count());
        }
    }
}
