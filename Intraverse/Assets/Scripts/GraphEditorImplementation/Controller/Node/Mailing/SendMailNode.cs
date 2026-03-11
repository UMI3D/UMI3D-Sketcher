using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Mailing
{
    [NodeLabel("Mailing/Send Mail")]
    public class SendMailNode : AbstractNodeController
    {
        private GraphAnchor receiversAnchor, subjectAnchor, contentAnchor;

        public SendMailNode(IGraphController controller) : base(controller)
        {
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
                CreateValueInAnchor("Receivers", typeof(IEnumerable<string>))
                    .Tooltip("List of receiver e-mail addresses")
                    .DefaultValue(new List<string>())
                    .ValueInteractable()
                    .Build(out this.receiversAnchor),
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

        private void Send(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            try
            {
                List<string> receivers = new(this.receiversAnchor.TryConvertValue<IEnumerable<string>>());
                string subject = this.subjectAnchor.TryConvertValue<string>();
                string content = this.contentAnchor.TryConvertValue<string>();

                DTMWorldController.SendMail(receivers, subject, content);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"SendMailNode.Send : impossible to send mail.");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}