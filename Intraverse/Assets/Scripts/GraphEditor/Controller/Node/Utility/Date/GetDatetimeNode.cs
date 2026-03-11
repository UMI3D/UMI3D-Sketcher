using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Intraverse.GraphEditor.Controller.Node.UtilityDate
{
    [NodeLabel("Utility/Get Date")]
    [NodeFilters(NodeFilters.CORE)]
    public class GetDatetimeNode : AbstractNodeController
    {
        public enum DateFormat
        {
            DDMMYYYY,
            MMDDYYYY,
            FullUS,
            FullFR
        }

        private GraphAnchor dateOutAnchor, triggerOutAnchor;
        private GraphAnchor formatAnchor;

        public GetDatetimeNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "This node gives you the current date in the selected format";
            this.Node.Color = GraphEditorColor.stringColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Format", typeof(DateFormat))
                    .Tooltip("Select the date format you want")
                    .DefaultValue(DateFormat.FullFR)
                    .ValueInteractable()
                    .OnTrigger(OnFormatChanged)
                    .Build(out this.formatAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Date", typeof(string))
                    .Tooltip("Formatted current date")
                    .ValueDisplayed()
                    .Build(out this.dateOutAnchor)
            };

            UpdateDate();
        }

        private void OnFormatChanged(GraphAnchor anchor, object newValue)
        {
            anchor.Value = newValue;
            UpdateDate();
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            UpdateDate();
            this.triggerOutAnchor.TriggerObservers();
        }

        private void UpdateDate()
        {
            DateFormat format;

            if (this.formatAnchor != null)
            {
                format = this.formatAnchor.TryConvertValue<DateFormat>();
            }
            else
            {
                format = DateFormat.FullFR;
            }

            DateTime now = DateTime.Now;
            string formattedDate = format switch
            {
                DateFormat.DDMMYYYY => now.ToString("dd/MM/yyyy", new CultureInfo("fr-FR")),
                DateFormat.FullUS => now.ToString("dddd, MMMM dd, yyyy", new CultureInfo("en-US")),
                DateFormat.MMDDYYYY => now.ToString("MM/dd/yyyy", new CultureInfo("en-US")),
                DateFormat.FullFR => now.ToString("dddd dd MMMM yyyy", new CultureInfo("fr-FR")),
                _ => now.ToString("dddd dd MMMM yyyy", new CultureInfo("fr-FR")),
            };
            this.dateOutAnchor.Value = formattedDate;
            this.dateOutAnchor.TriggerObservers();
        }
    }
}
