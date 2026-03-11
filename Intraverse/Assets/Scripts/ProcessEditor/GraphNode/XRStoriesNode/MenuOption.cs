using dtm.graph;
using dtm.process.localization;
using Gfi.Utils.Json;
using System;
using UnityEngine;

namespace dtm.process.nodes
{
    public class MenuOption
    {
        #region Fields

        /// <summary>
        /// Label of the option.
        /// </summary>
        public LocalizedString text;

        protected ulong nodePortId;

        protected MenuNode associatedNode;

        #endregion

        #region Methods

        public MenuOption(MenuNode associatedNode, string answerName, NodePort associatedPort)
        {
            text = new LocalizedString(answerName);

            nodePortId = associatedPort.Id;

            this.associatedNode = associatedNode;
        }

        public MenuOption(MenuNode associatedNode, MenuOptionInformation information)
        {
            this.associatedNode = associatedNode;

            SetParameterFromData(information, true);
        }

        public virtual MenuOptionInformation GetInformation(bool isForUI)
        {
            var info = new MenuOptionInformation();
            FillData(info, isForUI);

            return info;
        }

        public virtual void SetParameterFromData(MenuOptionInformation option, bool isLoading)
        {
            text = LocalizedStringManager.GetLocalizedString(option.textId);

            if (!isLoading)
                text.SetValue(LocalizedStringManager.GetCurrentLanguage(), option.currentText);
            Debug.Assert(text != null);

            nodePortId = Convert.ToUInt64(option.associatedPortId);
        }

        public void Clear()
        {
            text.Clear();
        }

        protected void FillData(MenuOptionInformation info, bool isForUI)
        {
            info.textId = text.Id;
            if (isForUI)
                info.currentText = text.GetValue(LocalizedStringManager.GetCurrentLanguage());
            info.associatedPortId = nodePortId.ToString();
        }

        public void SetAssociatedPort(NodePort port)
        {
            nodePortId = port.Id;
        }

        #endregion
    }

    public class MenuOptionInformation : JsonEntity
    {
        public int number;

        public int textId = -1;

        public string currentText = string.Empty;

        public string associatedPortId;
    }
}