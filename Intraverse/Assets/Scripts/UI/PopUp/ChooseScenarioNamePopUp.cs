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
            labelPopUp = popUp.Q<Label>("labelChooseScenario");

            scenarioNameInput = popUp.Q<TextField>("scenarioNameInputField");

            scenarioFailure = popUp.Q<Label>("scenarioFailure");
            scenarioFailureSpacing = popUp.Q<VisualElement>("spacingScenarioFailure");

            scenarioNamingError = popUp.Q<Label>("scenarioNamingError");
            scenarioNamingErrorSpacing = popUp.Q<VisualElement>("spacingScenarioNamingError");

            scenarioNameInput.RegisterValueChangedCallback(e =>
            {
                if (failure)
                    StopFailure();

                CheckForNamingError(e.newValue);
            });

            popUp.Q<Button>("scenarioValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("scenarioCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeChooseScenarioNamePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        private void CheckForNamingError(string str)
        {
            if (str.IndexOfAny(ForbiddenChars) != -1)
            {
                scenarioNamingError.text = "A scenario name cannot contain the following characters: / \\ : * ? \" < > | .";
                scenarioNamingError.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                scenarioNamingError.style.display = DisplayStyle.Flex;
                scenarioNamingErrorSpacing.style.display = DisplayStyle.Flex;

                namingError = true;
            }
            else if (string.IsNullOrWhiteSpace(str))
            {
                scenarioNamingError.text = "A name is mandatory for the scenario.";
                scenarioNamingError.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                scenarioNamingError.style.display = DisplayStyle.Flex;
                scenarioNamingErrorSpacing.style.display = DisplayStyle.Flex;

                namingError = true;
            }
            else
            {
                scenarioNamingError.style.display = DisplayStyle.None;
                scenarioNamingErrorSpacing.style.display = DisplayStyle.None;

                namingError = false;
            }
        }

        private void OnFailure(string str)
        {
            if (str.Contains("abort") || str.Contains("Abort"))
                return;

            failure = true;

            scenarioFailure.text = str;
            scenarioFailure.style.display = DisplayStyle.Flex;
            scenarioFailureSpacing.style.display = DisplayStyle.Flex;
        }

        private void StopFailure()
        {
            failure = false;

            scenarioFailure.style.display = DisplayStyle.None;
            scenarioFailureSpacing.style.display = DisplayStyle.None;
        }

        public void ResetFor()
        {
            isImport = false;
            isSaveAsNewScenario = false;
        }

        public void OpenForImport(string path, Project project, Action onSuccess, Action onFail)
        {
            OpenPopUp();
            ResetFor();

            labelPopUp.text = "Choose a name for the imported scenario";

            isImport = true;

            this.path = path;
            this.project = project;
            this.onSuccess = onSuccess;
            this.onFail = onFail;

            string name = this.path == null ? "" : System.IO.Path.GetFileNameWithoutExtension(this.path);
            scenarioNameInput.SetValueWithoutNotify(name);
        }

        public void OpenForSaveAsNewScenario(Action onSuccess, Action onFail)
        {
            OpenPopUp();
            ResetFor();

            labelPopUp.text = "Choose a name for the new scenario";

            isSaveAsNewScenario = true;
            this.onSuccess = onSuccess;
            this.onFail = onFail;
        }

        public override void OpenPopUp()
        {
            base.OpenPopUp();

            isValidating = false;

            opened = true;

            StopFailure();

            namingError = false;
            scenarioNamingError.style.display = DisplayStyle.None;
            scenarioNamingErrorSpacing.style.display = DisplayStyle.None;

            popUp.BringToFront();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            opened = false;

            StopFailure();

            scenarioNameInput.SetValueWithoutNotify("");

            namingError = false;
            scenarioNamingError.style.display = DisplayStyle.None;
            scenarioNamingErrorSpacing.style.display = DisplayStyle.None;
        }

        private bool isValidating = false;
        public override void ValidatePopUp()
        {
            if (isValidating)
                return;

            isValidating = true;

            CheckForNamingError(scenarioNameInput.value);

            if (namingError)
            {
                isValidating = false;
                return;
            }

            void s() { isValidating = false; onSuccess?.Invoke(); ClosePopUp(); }
            void f(string str) { isValidating = false; onFail?.Invoke(); OnFailure(str); if (!this.IsDisplayed()) { SketchAPI.Log(str, LOG_SEVERITY.High, true); } }

            if (isImport)
            {
                UIManager.Instance.SetLoadingScreen("ImportNewScenario", true, true);
                SketchAPI.ImportScenario(project, scenarioNameInput.value, path, () =>
                {
                    UIManager.Instance.SetLoadingScreen("ImportNewScenario", false);
                    s();
                }, (string str) =>
                {
                    UIManager.Instance.SetLoadingScreen("ImportNewScenario", false);
                    f(str);
                });
            }
            else if (isSaveAsNewScenario)
            {
                UIManager.Instance.SetLoadingScreen("SaveAsNewScenario", true);
                SketchAPI.SaveAsScenario(scenarioNameInput.value, () =>
                {
                    UIManager.Instance.SetLoadingScreen("SaveAsNewScenario", false);
                    UIManager.Instance.SetScenePathLabel("Project : " + UIManager.Instance.currentProject.name + "   |   Scenario : " + scenarioNameInput.text);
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