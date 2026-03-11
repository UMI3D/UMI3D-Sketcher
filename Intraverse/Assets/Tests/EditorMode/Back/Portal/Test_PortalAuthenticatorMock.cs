using Intraverse.Back.Portal;
using Intraverse.GraphEditor.Common.Model;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Intraverse.Tests.Back.Portal
{
    [TestFixture, TestOf(typeof(PortalAuthenticator))]
    public class Test_PortalAuthenticatorMock
    {
        /// <summary>
        /// Example of GetRemoteGraphList mock
        /// </summary>
        [Test]
        public void Test_GetRemoteGraphList_Mock()
        {
            Mock<IPortalAuthenticator> authenticator = new();

            authenticator
                .Setup(service => service.GetRemoteGraphList(It.IsAny<Action<List<RemoteGraphDescription>>>(), It.IsAny<Action<string>>()))
                .Callback<Action<List<RemoteGraphDescription>>, Action<string>>(
                        (l, s) => l?.Invoke(MockPullDescription())
                    );

            List<RemoteGraphDescription> answer = null;
            bool wait = true;
            Action<List<RemoteGraphDescription>> onSuccess = l => { answer = l; wait = false; };
            Action<string> onFailure = s => { wait = false; };

            authenticator.Object.GetRemoteGraphList(onSuccess, onFailure);

            Assert.IsFalse(wait, "Should not be waiting");
            Assert.IsNotNull(answer);
            Assert.AreEqual(3, answer.Count);
        }

        /// <summary>
        /// Example of GetRemoteGraphList mock with async delay
        /// </summary>
        [Test]
        public async System.Threading.Tasks.Task Test_GetRemoteGraphList_Mock_Async()
        {
            Mock<IPortalAuthenticator> authenticator = new();

            authenticator
                .Setup(service => service.GetRemoteGraphList(It.IsAny<Action<List<RemoteGraphDescription>>>(), It.IsAny<Action<string>>()))
                .Callback<Action<List<RemoteGraphDescription>>, Action<string>>(
                        async (l, s) =>
                        {
                            await System.Threading.Tasks.Task.Delay(100);
                            l?.Invoke(MockPullDescription());
                        }
                    );

            List<RemoteGraphDescription> answer = null;
            bool wait = true;
            Action<List<RemoteGraphDescription>> onSuccess = l => { answer = l; wait = false; };
            Action<string> onFailure = s => { wait = false; };

            authenticator.Object.GetRemoteGraphList(onSuccess, onFailure);

            while (wait)
            {
                await System.Threading.Tasks.Task.Yield();
            }

            Assert.IsFalse(wait, "Should not be waiting");
            Assert.IsNotNull(answer);
            Assert.AreEqual(3, answer.Count);
        }

        List<RemoteGraphDescription> MockPullDescription()
        {
            return new()
            {
                _MockPullDescription("What a remote graph"),
                _MockPullDescription("What an other remote graph"),
                _MockPullDescription("this one is the best")
            };

            static RemoteGraphDescription _MockPullDescription(string name)
            {
                return
                new RemoteGraphDescription()
                {
                    id = "300",
                    name = name,
                    inputs = new() {
                        new()
                        {
                            id = 100,
                            name = "A",
                            type = typeof(int).AssemblyQualifiedName
                        },
                        new()
                        {
                            id = 101,
                            name = "B",
                            type = typeof(string).AssemblyQualifiedName
                        }
                    },
                    outputs = new() {
                        new()
                        {
                            id = 101,
                            name = "C",
                            type = typeof(string).AssemblyQualifiedName
                        }
                    }
                };
            }
        }
    }
}