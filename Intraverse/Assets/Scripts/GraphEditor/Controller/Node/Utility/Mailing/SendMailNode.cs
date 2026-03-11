using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Mailing
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Mailing/Send Mail")]
    public class SendMailNode : AbstractNodeController
    {
        private GraphAnchor emailsAnchor, userReceivers, subjectAnchor, contentAnchor;
        private IMailSender mailSender;

        public SendMailNode(IGraphController controller) : base(controller)
        {
            this.mailSender = this.ServiceProvider.GetService(typeof(IMailSender)) as IMailSender;
            if (this.mailSender is null)
                this.GraphController.Logger.LogWarning($"SendMailNode.SendMailNode : IMailSender services was not found. This node will not work.");
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Sends a mail.\nOnly works when deployed on portal.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Send)
                    .Build(),
                CreateValueInAnchor("Emails", typeof(IEnumerable<string>))
                    .Tooltip("List of receiver e-mail addresses")
                    .DefaultValue(new List<string>())
                    .ValueInteractable()
                    .Build(out this.emailsAnchor),
               CreateValueInAnchor("Logins", typeof(IEnumerable<string>))
                    .Tooltip("List of user logins who will receive the mail")
                    .DefaultValue(new List<string>())
                    .ValueInteractable()
                    .Build(out this.userReceivers),
               CreateValueInAnchor("Subject", typeof(string))
                    .DefaultValue("")
                    .ValueInteractable()
                    .Build(out this.subjectAnchor),
                CreateValueInAnchor("Content", typeof(string))
                    .Tooltip("Mail body")
                    .ValueInteractable()
                    .Build(out this.contentAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private async void Send(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            try
            {
                if (this.mailSender is null)
                    this.GraphController.Logger.LogError($"SendMailNode.Send : impossible to send mail. IMailSender services was not found");
                else
                {
                    IEnumerable<string> emails = this.emailsAnchor.TryConvertValue<IEnumerable<string>>();
                    IEnumerable<string> logins = this.userReceivers.TryConvertValue<IEnumerable<string>>();

                    string subject = this.subjectAnchor.TryConvertValue<string>();
                    string content = this.contentAnchor.TryConvertValue<string>();

                    await this.mailSender.SendMailAsync(new(subject, content, emails, logins));
                }
            }
            catch (Exception ex)
            {
                this.GraphController.Logger.LogError($"SendMailNode.Send : impossible to send mail.");
                this.GraphController.Logger.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}