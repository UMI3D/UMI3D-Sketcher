using Intraverse.Common.Services;
using Intraverse.GraphEditor.Controller.Node.Mailing;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Controller.Node.Utility.Mailing
{
    [TestFixture, TestOf(typeof(SendMailNode))]
    public class Test_SendMailNode : AbstractNodeTester
    {

        class Provider : IServiceProvider
        {
            public object serviceToReturn;

            public object GetService(Type serviceType) => this.serviceToReturn;
        }

        class MailService : IMailSender
        {
            public Action<MailContent> onSend;

            Task IMailSender.SendMailAsync(MailContent mailContent)
            {
                this.onSend(mailContent);
                return Task.CompletedTask;
            }
        }

        Provider provider;

        public override void SetUp()
        {
            base.SetUp();

            this.provider = new Provider();

            this.graphControllerMock.Setup(g => g.Context).Returns(true);
            this.controllerMock.Setup(g => g.ServiceProvider).Returns(this.provider);
        }

        [Test]
        public void SendMail_Service_Default()
        {
            MailContent mailContentExpected = new();
            MailContent? mailContentResult = null;

            void SendMail(MailContent mailContent)
            {
                mailContentResult = mailContent;
            }

            this.provider.serviceToReturn = new MailService() { onSend = SendMail };

            SendMailNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].Trigger(mailContentExpected.emails);
            node.Inputs[2].Trigger(mailContentExpected.userLogins);
            node.Inputs[3].Trigger(mailContentExpected.subject);
            node.Inputs[4].Trigger(mailContentExpected.body);

            node.Inputs[0].Trigger(null);

            Assert.IsNotNull(mailContentResult);
            Assert.AreEqual(mailContentExpected.subject, mailContentResult?.subject);
            Assert.AreEqual(mailContentExpected.body, mailContentResult?.body);

            Assert.AreEqual(mailContentExpected.emails?.Count(), mailContentResult?.emails?.Count());
            if (mailContentExpected.emails is not null)
                CollectionAssert.AreEquivalent(mailContentExpected.emails, mailContentResult?.emails);

            Assert.AreEqual(mailContentExpected.userLogins?.Count(), mailContentResult?.userLogins?.Count());
            if (mailContentExpected.userLogins is not null)
                CollectionAssert.AreEquivalent(mailContentExpected.userLogins, mailContentResult?.userLogins);
        }

        [Test]
        public void SendMail_Service()
        {
            MailContent mailContentExpected = new(
                "Les frites comptent dans les 5 fruits et légumes",
                "C'est vrai",
                new List<string>() { "Moule@Frite.mayo" },
                new List<string>() { "Pomme" });
            MailContent? mailContentResult = null;

            void SendMail(MailContent mailContent)
            {
                mailContentResult = mailContent;
            }

            this.provider.serviceToReturn = new MailService() { onSend = SendMail };

            SendMailNode node = new(this.graphControllerMock.Object);

            node.Inputs[1].Trigger(mailContentExpected.emails);
            node.Inputs[2].Trigger(mailContentExpected.userLogins);
            node.Inputs[3].Trigger(mailContentExpected.subject);
            node.Inputs[4].Trigger(mailContentExpected.body);

            node.Inputs[0].Trigger(null);

            Assert.IsNotNull(mailContentResult);
            Assert.AreEqual(mailContentExpected.subject, mailContentResult?.subject);
            Assert.AreEqual(mailContentExpected.body, mailContentResult?.body);

            Assert.AreEqual(mailContentExpected.emails?.Count(), mailContentResult?.emails?.Count());
            if (mailContentExpected.emails is not null)
                CollectionAssert.AreEquivalent(mailContentExpected.emails, mailContentResult?.emails);

            Assert.AreEqual(mailContentExpected.userLogins?.Count(), mailContentResult?.userLogins?.Count());
            if (mailContentExpected.userLogins is not null)
                CollectionAssert.AreEquivalent(mailContentExpected.userLogins, mailContentResult?.userLogins);
        }
    }
}