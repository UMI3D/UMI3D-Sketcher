using DigitalTwinMaker.Factory;
using DigitalTwinMaker.UI;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class ChooseScenarioNamePopUp : AbstractPopUp
    {
        private Label labelPopUp;

        private TextField scenarioNameInput;

        private Label scenarioNamingError;
        private VisualElement scenarioNamingErrorSpacing;

        private Label scenarioFailure;
        private VisualElement scenarioFailureSpacing;

        private bool opened = false;
        private bool failure = false;
        private bool namingError = false;

        private bool isImport = false;
        private bool isSaveAsNewScenario = false;

        private string path = "";
        private Project project = null;
        private Action onSuccess = null;
        private Action onFail = null;

        public static char[] ForbiddenChars = new char[] { '/', '\\', ':', '*', '?', '\"', '<', '>', '|', '.' };

        public ChooseScenarioNamePopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.labelPopUp = this.popUp.Q<Label>("labelChooseScenario");

            this.scenarioNameInput = this.popUp.Q<TextField>("scenarioNameInputField");

            this.scenarioFailure = this.popUp.Q<Label>("scenarioFailure");
            this.scenarioFailureSpacing = this.popUp.Q<VisualElement>("spacingScenarioFailure");

            this.scenarioNamingError = this.popUp.Q<Label>("scenarioNamingError");
            this.scenarioNamingErrorSpacing = this.popUp.Q<VisualElement>("spacingScenarioNamingError");

            this.scenarioNameInput.RegisterValueChangedCallback(e =>
            {
                if (this.failure)
                    StopFailure();

                CheckForNamingError(e.newValue);
            });

            this.popUp.Q<Button>("scenarioValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("scenarioCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeChooseScenarioNamePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        private void CheckForNamingError(string str)
        {
            if (str.IndexOfAny(ForbiddenChars) != -1)
            {
                this.scenarioNamingError.text = "A scenario name cannot contain the following characters: / \\ : * ? \" < > | .";
                this.scenarioNamingError.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                this.scenarioNamingError.style.display = DisplayStyle.Flex;
                this.scenarioNamingErrorSpacing.style.display = DisplayStyle.Flex;

                this.namingError = true;
            }
            else if (string.IsNullOrWhiteSpace(str))
            {
                this.scenarioNamingError.text = "A name is mandatory for the scenario.";
                this.scenarioNamingError.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                this.scenarioNamingError.style.display = DisplayStyle.Flex;
                this.scenarioNamingErrorSpacing.style.display = DisplayStyle.Flex;

                this.namingError = true;
            }
            else
            {
                this.scenarioNamingError.style.display = DisplayStyle.None;
                this.scenarioNamingErrorSpacing.style.display = DisplayStyle.None;

                this.namingError = false;
            }
        }

        private void OnFailure(string str)
        {
            if (str.Contains("abort") || str.Contains("Abort"))
                return;

            this.failure = true;

            this.scenarioFailure.text = str;
            this.scenarioFailure.style.display = DisplayStyle.Flex;
            this.scenarioFailureSpacing.style.display = DisplayStyle.Flex;
        }

        private void StopFailure()
        {
            this.failure = false;

            this.scenarioFailure.style.display = DisplayStyle.None;
            this.scenarioFailureSpacing.style.display = DisplayStyle.None;
        }

        public void ResetFor()
        {
            this.isImport = false;
            this.isSaveAsNewScenario = false;
        }

        public void OpenForImport(string path, Project project, Action onSuccess, Action onFail)
        {
            OpenPopUp();
            ResetFor();

            this.labelPopUp.text = "Choose a name for the imported scenario";

            this.isImport = true;

            this.path = path;
            this.project = project;
            this.onSuccess = onSuccess;
            this.onFail = onFail;

            string name = this.path == null ? "" : System.IO.Path.GetFileNameWithoutExtension(this.path);
            this.scenarioNameInput.SetValueWithoutNotify(name);
        }

        public void OpenForSaveAsNewScenario(Action onSuccess, Action onFail)
        {
            OpenPopUp();
            ResetFor();

            this.labelPopUp.text = "Choose a name for the new scenario";

            this.isSaveAsNewScenario = true;
            this.onSuccess = onSuccess;
            this.onFail = onFail;
        }

        public override void OpenPopUp()
        {
            base.OpenPopUp();

            this.isValidating = false;

            this.opened = true;

            StopFailure();

            this.namingError = false;
            this.scenarioNamingError.style.display = DisplayStyle.None;
            this.scenarioNamingErrorSpacing.style.display = DisplayStyle.None;

            this.popUp.BringToFront();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            this.opened = false;

            StopFailure();

            this.scenarioNameInput.SetValueWithoutNotify("");

            this.namingError = false;
            this.scenarioNamingError.style.display = DisplayStyle.None;
            this.scenarioNamingErrorSpacing.style.display = DisplayStyle.None;
        }

        private bool isValidating = false;
        public override void ValidatePopUp()
        {
            if (this.isValidating)
                return;

            this.isValidating = true;

            CheckForNamingError(this.scenarioNameInput.value);

            if (this.namingError)
            {
                this.isValidating = false;
                return;
            }

            void s() { this.isValidating = false; this.onSuccess?.Invoke(); ClosePopUp(); }

            void f(string str) { this.isValidating = false; this.onFail?.Invoke(); OnFailure(str); if (!IsDisplayed()) { SketchAPI.Log(str, LOG_SEVERITY.High, true); } }

            if (this.isImport)
            {
                UIManager.Instance.SetLoadingScreen("ImportNewScenario", true, true);
                SketchAPI.ImportScenario(this.project, this.scenarioNameInput.value, this.path, () =>
                {
                    UIManager.Instance.SetLoadingScreen("ImportNewScenario", false);
                    s();
                }, (string str) =>
                {
                    UIManager.Instance.SetLoadingScreen("ImportNewScenario", false);
                    f(str);
                });
            }
            else if (this.isSaveAsNewScenario)
            {
                UIManager.Instance.SetLoadingScreen("SaveAsNewScenario", true);
                SketchAPI.SaveAsScenario(this.scenarioNameInput.value, () =>
                {
                    UIManager.Instance.SetLoadingScreen("SaveAsNewScenario", false);
                    UIManager.Instance.SetScenePathLabel("Project : " + UIManager.Instance.currentProject.name + "   |   Scenario : " + this.scenarioNameInput.text);
                    s();
                }, (string str) =>
                {
                    UIManager.Instance.SetLoadingScreen("SaveAsNewScenario", false);
                    f(str);
                });
            }
        }
    }
}