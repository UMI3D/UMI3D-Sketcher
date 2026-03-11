# if UNITY_EDITOR

using Dreamtime.Modding.Edition;
using System;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Back.Modding.Edition
{
    /// <summary>
    /// Helper window to init an Intraverse Addon Project.
    /// </summary>
    public class AddonProjectConfigurationWindow : EditorWindow
    {
        #region Field

        TextField addonNameInput, addonIdInput, addonDescriptionInput, addonVersionInput;
        Label labelProjectNotInit, addonNameError, addonIdError;

        VisualElement projectSetupContainer, projectHelperContainer;

        #endregion

        #region Methods

        [MenuItem("Intraverse Addon/Project Configurator")]
        public static void Init()
        {
            AddonProjectConfigurationWindow wnd = GetWindow<AddonProjectConfigurationWindow>();
            wnd.titleContent = new GUIContent("Project Init | Intraverse Addon Helper");
            wnd.ShowPopup();
        }

        private static bool IsInit => (AssetDatabase.FindAssets("t:Dreamtime.Modding.Edition.Addon").Length > 0);

        public void CreateGUI()
        {
            VisualElement root = this.rootVisualElement;

            root.Add(GenerateUXML());
            root.Add(GenerateProjectHelperUXML());

            this.projectSetupContainer.style.display = IsInit ? DisplayStyle.None : DisplayStyle.Flex;
            this.projectHelperContainer.style.display = IsInit ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private VisualElement GenerateUXML()
        {
            VisualElement container = new() { name = "container" };
            container.style.paddingBottom = container.style.paddingTop = container.style.paddingRight = container.style.paddingLeft = 10;

            Label title = new() { name = "title", text = "Project Configuration" };
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.fontSize = 16;
            title.style.marginBottom = title.style.marginTop = 10;
            container.Add(title);

            container.Add(GenerateProjectFormUXML());

            return container;
        }

        private VisualElement GenerateProjectFormUXML()
        {
            this.projectSetupContainer = new() { name = "project-setup-container" };

            this.labelProjectNotInit = new() { name = "label-project-not-init", text = "Your imported Intraverse Addon SDK but you did not init your addon :" };
            this.labelProjectNotInit.style.whiteSpace = WhiteSpace.Normal;
            this.labelProjectNotInit.style.marginBottom = 5;
            this.projectSetupContainer.Add(this.labelProjectNotInit);

            this.addonNameInput = new() { name = "addon-name-input", label = "Addon name" };
            this.projectSetupContainer.Add(this.addonNameInput);
            this.addonNameError = new() { name = "addon-name-error", text = "Cannot be empty" };
            this.addonNameError.style.color = new Color(1, 61f / 155f, 61f / 155f);
            this.addonNameError.style.display = DisplayStyle.None;
            this.projectSetupContainer.Add(this.addonNameError);

            this.addonIdInput = new() { name = "addon-id-input", label = "Addon id" };
            this.projectSetupContainer.Add(this.addonIdInput);
            this.addonIdError = new() { name = "addon-id-error", text = "Cannot be empty" };
            this.addonIdError.style.color = new Color(1, 61f / 155f, 61f / 155f);
            this.addonIdError.style.display = DisplayStyle.None;
            this.projectSetupContainer.Add(this.addonIdError);
            Label addonIdSuggestion = new() { name = "addon-id-suggestion", text = "(we generally use the convention com.compagny.addonName but it's up to you)" };
            addonIdSuggestion.style.whiteSpace = WhiteSpace.Normal;
            addonIdSuggestion.style.unityFontStyleAndWeight = FontStyle.Italic;
            this.projectSetupContainer.Add(addonIdSuggestion);

            this.addonNameError.style.marginLeft = this.addonIdError.style.marginLeft = addonIdSuggestion.style.marginLeft = 3;

            this.addonVersionInput = new() { name = "addon-version-input", label = "Addon version" };
            this.projectSetupContainer.Add(this.addonVersionInput);

            this.addonDescriptionInput = new() { name = "addon-description-input", label = "Addon description", multiline = true };
            this.addonDescriptionInput.style.minHeight = 36;
            this.projectSetupContainer.Add(this.addonDescriptionInput);

            Button initAddonButton = new() { name = "init-addon-button", text = "Init !" };
            this.projectSetupContainer.Add(initAddonButton);
            initAddonButton.clickable.clicked += InitAddon;

            return this.projectSetupContainer;
        }

        private void InitAddon()
        {
            if (IsInit)
                return;

            this.addonNameError.style.display = string.IsNullOrEmpty(this.addonNameInput.value) ? DisplayStyle.Flex : DisplayStyle.None;
            this.addonIdError.style.display = string.IsNullOrEmpty(this.addonIdInput.value) ? DisplayStyle.Flex : DisplayStyle.None;

            if (string.IsNullOrEmpty(this.addonNameInput.value) || string.IsNullOrEmpty(this.addonIdInput.value))
                return;

            CreateProjectFolders(this.addonNameInput.value);

            try
            {
                string addonNameWithoutSpace = Regex.Replace(this.addonNameInput.value, @"\s+", string.Empty);

                Addon addonDescription = CreateInstance<Addon>();

                addonDescription.addonId = this.addonIdInput.value;
                addonDescription.addonName = this.addonNameInput.value;
                addonDescription.addonVersion = this.addonVersionInput.value;
                addonDescription.addonDescription = this.addonDescriptionInput.value;

                AssetDatabase.CreateAsset(addonDescription, "Assets/" + this.addonNameInput.value + "/" + this.addonNameInput.value + ".asset");

                System.IO.File.WriteAllText(Application.dataPath + "/" + this.addonNameInput.value + "/Scripts/" + addonNameWithoutSpace + ".asmdef",
                    "{\"name\" : \"" + addonNameWithoutSpace + "\"}");

                AssetDatabase.Refresh();
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to create addon description");
                Debug.LogException(ex);
            }

            //Close();
        }

        /// <summary>
        /// Create all project folders required
        /// </summary>
        /// <param name="addonName"></param>
        private void CreateProjectFolders(string addonName)
        {
            try
            {
                AssetDatabase.CreateFolder("Assets", addonName);
                AssetDatabase.CreateFolder("Assets/" + addonName, "3DResources");
                AssetDatabase.CreateFolder("Assets/" + addonName, "Bundles");
                AssetDatabase.CreateFolder("Assets/" + addonName, "Mods");
                AssetDatabase.CreateFolder("Assets/" + addonName, "Scripts");
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to init folder structure");
                Debug.LogException(ex);

                AssetDatabase.DeleteAsset("Assets/" + addonName);
            }
        }

        private VisualElement GenerateProjectHelperUXML()
        {
            this.projectHelperContainer = new VisualElement { name = "project-helper-container" };
            this.projectHelperContainer.style.paddingLeft = 5;

            Label projectInitLabel = new() { name = "label-project-init", text = "Your project is correctly init." };
            projectInitLabel.style.whiteSpace = WhiteSpace.Normal;
            projectInitLabel.style.marginBottom = 5;
            projectInitLabel.style.display = DisplayStyle.None;
            this.projectHelperContainer.Add(projectInitLabel);

            string projectStructure = "You project is correctly setup, this is its hierarchy : \n"
                + "\n - <b>Dependencies</b> : contains Intraverse SDK"
                + "\n - <b>[Your Addon Name]</b> : You will mainly work inside this folder"
                + "\n       - <b>3DResources</b> : a folder to store all your 3D resources"
                + "\n       - <b>Bundles</b> : a folder to store all component ui, icons and prefabs"
                + "\n       - <b>Mods</b> : a folder to store all addon asset descriptions"
                + "\n       - <b>[Your Addon Name]</b> : a scriptable object which describes your addon. Enable you to build it.";

            Label projectStructureLabel = new() { name = "project-structure-label" };
            projectStructureLabel.text = projectStructure;
            this.projectHelperContainer.Add(projectStructureLabel);

            return this.projectHelperContainer;
        }

        #endregion
    }
}

#endif