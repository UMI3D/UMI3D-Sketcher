using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp.OperationMaker
{
    /// <summary>
    /// This pop up enables users to create ManipualtionOperation for manipulation components.
    /// </summary>
    public class OperationMakerPopUp : AbstractPopUp
    {
        #region Fields

        /// <summary>
        /// View to display all could be done if iot test.
        /// </summary>
        private ScrollView couldBeDoneIfView;

        /// <summary>
        /// Data which contains all could be done condition descriptions.
        /// </summary>
        private readonly List<IOTTestEntry> couldBeDoneIfEntries = new();

        /// <summary>
        /// View to display all could not be done if iot test.
        /// </summary>
        private ScrollView couldNotBeDoneIfView;

        /// <summary>
        /// Data which contains all could be not done condition descriptions.
        /// </summary>
        private readonly List<IOTTestEntry> couldNotBeDoneIfEntries = new();

        /// <summary>
        /// If false, it means could not be done entries are displayed.
        /// </summary>
        private bool areCouldBeDoneConditionsDisplayed = true;

        /// <summary>
        /// Where operation parameters are displayed.
        /// </summary>
        private VisualElement operationParametersContainer;
        private Button copyIotTestBtn;
        private Button pasteIotTestBtn;
        private ComponentAbstractManipulationInspector currentInspector;
        private InformationManipulationOperationMessage currentOperationMessage;

        /// <summary>
        /// Stores all tests copied by users.
        /// </summary>
        private readonly List<InformationIotTestMessage> iotTestsCopied = new();

        #endregion

        #region AbstractPopUp Methods

        public OperationMakerPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();

            SketchAPI.OnReset += () =>
            {
                this.iotTestsCopied.Clear();
                this.pasteIotTestBtn.ClearClassList();
                this.pasteIotTestBtn.AddToClassList("paste-icon-off");
            };
        }

        /// <summary>
        /// UI Binding.
        /// </summary>
        private void BindUI()
        {
            this.couldBeDoneIfView = this.popUp.Q<ScrollView>("couldBeDoneIfView");
            this.couldNotBeDoneIfView = this.popUp.Q<ScrollView>("couldNotBeDoneIfView");

            VisualElement addTestContainer = this.popUp.Q<VisualElement>("addTestContainer");
            addTestContainer.style.display = DisplayStyle.None;
            addTestContainer.RegisterCallback<FocusOutEvent>(e =>
            {
                addTestContainer.style.display = DisplayStyle.None;
            });

            Button addTest = this.popUp.Q<Button>("addTest");
            addTest.clickable.clicked += () =>
            {
                addTestContainer.style.display = DisplayStyle.Flex;
                addTestContainer.Focus();
            };

            this.popUp.Q<Button>("addSignalTest").clickable.clicked += () =>
            {
                addTestContainer.style.display = DisplayStyle.None;
                AddIOTTest(IOTTestType.SignalTest);
            };
            this.popUp.Q<Button>("addValueTest").clickable.clicked += () =>
            {
                addTestContainer.style.display = DisplayStyle.None;
                AddIOTTest(IOTTestType.ValueTest);
            };

            Button removeSelectedTestsBtn = this.popUp.Q<Button>("removeSelectedTestsBtn");
            removeSelectedTestsBtn.clickable.clicked += () => RemoveSelectedTests();

            this.popUp.Q<Button>("closeOperationMakerPopUp").clickable.clicked += () =>
            {
                this.currentInspector.SendCancelEditionOperationData();
                ClosePopUp();
            };
            this.popUp.Q<Button>("cancelOperationMaker").clickable.clicked += () =>
            {
                this.currentInspector.SendCancelEditionOperationData();
                ClosePopUp();
            };
            this.popUp.Q<Button>("validateOperationMaker").clickable.clicked += ValidatePopUp;

            Button operationAllowedIfTabBtn = this.popUp.Q<Button>("operationAllowedIfTabBtn");
            Button operationNotAllowedIfTabBtn = this.popUp.Q<Button>("operationNotAllowedIfTabBtn");

            operationAllowedIfTabBtn.clickable.clicked += () =>
            {
                if (!this.areCouldBeDoneConditionsDisplayed)
                {
                    this.areCouldBeDoneConditionsDisplayed = true;
                    this.couldBeDoneIfView.style.display = DisplayStyle.Flex;
                    this.couldNotBeDoneIfView.style.display = DisplayStyle.None;

                    operationAllowedIfTabBtn.RemoveFromClassList("operation-maker-disabled-txt");
                    operationNotAllowedIfTabBtn.AddToClassList("operation-maker-disabled-txt");

                    operationAllowedIfTabBtn.AddToClassList("operation-maker-middle-grey-bck");
                    operationAllowedIfTabBtn.RemoveFromClassList("operation-maker-dark-grey-bck");
                    operationNotAllowedIfTabBtn.AddToClassList("operation-maker-dark-grey-bck");
                    operationNotAllowedIfTabBtn.RemoveFromClassList("operation-maker-middle-grey-bck");
                }
            };

            operationNotAllowedIfTabBtn.clickable.clicked += () =>
            {
                if (this.areCouldBeDoneConditionsDisplayed)
                {
                    this.areCouldBeDoneConditionsDisplayed = false;
                    this.couldBeDoneIfView.style.display = DisplayStyle.None;
                    this.couldNotBeDoneIfView.style.display = DisplayStyle.Flex;

                    operationNotAllowedIfTabBtn.RemoveFromClassList("operation-maker-disabled-txt");
                    operationAllowedIfTabBtn.AddToClassList("operation-maker-disabled-txt");

                    operationNotAllowedIfTabBtn.AddToClassList("operation-maker-middle-grey-bck");
                    operationNotAllowedIfTabBtn.RemoveFromClassList("operation-maker-dark-grey-bck");
                    operationAllowedIfTabBtn.AddToClassList("operation-maker-dark-grey-bck");
                    operationAllowedIfTabBtn.RemoveFromClassList("operation-maker-middle-grey-bck");
                }
            };

            this.operationParametersContainer = this.popUp.Q<VisualElement>("operationParametersContainer");

            this.copyIotTestBtn = this.popUp.Q<Button>("copyIotTestBtn");
            this.copyIotTestBtn.clickable.clicked += CopyIotTests;

            this.pasteIotTestBtn = this.popUp.Q<Button>("pasteIotTestBtn");
            this.pasteIotTestBtn.clickable.clicked += PasteIotTests;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void ValidatePopUp()
        {
            this.currentOperationMessage.couldBeDoneIf = new List<InformationIotTestMessage>();
            foreach (IOTTestEntry c in this.couldBeDoneIfEntries)
                this.currentOperationMessage.couldBeDoneIf.Add(c.message);

            this.currentOperationMessage.couldNotBeDoneIf = new List<InformationIotTestMessage>();
            foreach (IOTTestEntry c in this.couldNotBeDoneIfEntries)
                this.currentOperationMessage.couldNotBeDoneIf.Add(c.message);

            this.currentInspector.SendOperationData(this.currentOperationMessage);

            ClosePopUp();
        }

        /// <summary>
        /// Opens the pop and sets its UI according to the ManipulationOperation to edit.
        /// </summary>
        /// <param name="manipulationInspector"></param>
        public void OpenAndSetUpPopUp(ComponentAbstractManipulationInspector inspector, InformationManipulationOperationMessage operationMessage, VisualElement operationUI)
        {
            this.currentInspector = inspector;
            this.currentOperationMessage = operationMessage;

            this.couldBeDoneIfEntries.Clear();
            this.couldNotBeDoneIfEntries.Clear();
            this.couldBeDoneIfView.Clear();
            this.couldNotBeDoneIfView.Clear();

            foreach (InformationIotTestMessage c in operationMessage.couldBeDoneIf)
            {
                IOTTestEntry entry = MakeEntry(c);
                this.couldBeDoneIfEntries.Add(entry);
                this.couldBeDoneIfView.Add(entry.entry);
            }

            foreach (InformationIotTestMessage c in operationMessage.couldNotBeDoneIf)
            {
                IOTTestEntry entry = MakeEntry(c);
                this.couldNotBeDoneIfEntries.Add(entry);
                this.couldNotBeDoneIfView.Add(entry.entry);
            }

            UpdateConditionsColor();

            this.operationParametersContainer.Clear();
            this.operationParametersContainer.Add(operationUI);

            OpenPopUp();
        }

        #endregion

        #region Methods

        private IOTTestEntry MakeEntry(InformationIotTestMessage message)
        {
            var entry = new IOTTestEntry { message = message, isSelected = false };
            entry.entry = MakeIOTTestEntry(entry, message);
            return entry;
        }

        /// <summary>
        /// Make an Visual Element to display a test and binds its UI to the data.
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private VisualElement MakeIOTTestEntry(IOTTestEntry entry, InformationIotTestMessage message)
        {
            VisualElement res = null;
            System.Type topicType = typeof(TSingleFloat);

            if (message is InformationValueTest valueTestMsg)
            {
                res = PopUpManager.Instance.GetResource(GetType()).GetVisualTreeAsset("value-test-entry").CloneTree();
                var testValueField = new IotTestValueField(res.Q<VisualElement>("testValueField"))
                {
                    Value = (valueTestMsg.firstValueToCompareTo, valueTestMsg.firstComparator, valueTestMsg.secondValueToCompareTo, valueTestMsg.secondComparator)
                };
                testValueField.OnValueChanged += (f1, c1, f2, c2) =>
                {
                    valueTestMsg.firstValueToCompareTo = f1;
                    valueTestMsg.secondValueToCompareTo = f2;
                    valueTestMsg.firstComparator = c1;
                    valueTestMsg.secondComparator = c2;
                };
                topicType = typeof(TSingleFloat);
            }
            else if (message is InformationSignalTestMessage signalTestMessage)
            {
                res = PopUpManager.Instance.GetResource(GetType()).GetVisualTreeAsset("signal-test-entry").CloneTree();
                var expectedValueInput = new CustomToggleField(res.Q<Toggle>("expectedValueInput"));
                expectedValueInput.SetValue(signalTestMessage.expectedValue);
                expectedValueInput.OnValueChanged += b => signalTestMessage.expectedValue = b;
                topicType = typeof(TBoolean);
            }
            else
            {
                Debug.LogError("Imposisble to display iot test because the API does not know " + message.GetType());
            }

            Toggle selectionToggle = res.Q<Toggle>("selectionToggle");
            selectionToggle.userData = entry;
            selectionToggle.RegisterValueChangedCallback(e =>
            {
                (selectionToggle.userData as IOTTestEntry).isSelected = e.newValue;
                if (e.newValue)
                {
                    selectionToggle.RemoveFromClassList("toggle-off");
                    selectionToggle.AddToClassList("toggle-on");
                }
                else
                {
                    selectionToggle.RemoveFromClassList("toggle-on");
                    selectionToggle.AddToClassList("toggle-off");
                }
            });

            TextField testNameInput = res.Q<TextField>("testNameInput");
            testNameInput.value = message.name;
            testNameInput.RegisterValueChangedCallback(e => entry.message.name = e.newValue);

            var topicDropdownInput = new CustomDropdownMenu<string>("", res.Q<VisualElement>("topicDropdownInput"));
            var thingDropdownInput = new CustomDropdownMenu<int>("", res.Q<VisualElement>("thingDropdownInput"));
            thingDropdownInput.ClearChoices();
            SketchAPI.GetDataSources(ComponentAbstractManipulationInspector.manipulationConnectorId, (dataSources) =>
            {
                DataSource possiblySelectedThing = null;
                foreach (DataSource source in dataSources)
                {
                    if (source.name == message.thingName)
                    {
                        possiblySelectedThing = source;
                    }

                    thingDropdownInput.AddChoice(source.name, source.id);
                }

                if (possiblySelectedThing == null)
                    thingDropdownInput.SetNullValue();
                else
                    thingDropdownInput.SetValue(possiblySelectedThing.id);
            },
            (e) => Debug.Log(e));

            SetTopicValues(topicDropdownInput, thingDropdownInput.Value, topicType);

            if (!string.IsNullOrEmpty(message.topicName))
            {
                topicDropdownInput.SetValue(message.topicName);
            }

            if (string.IsNullOrEmpty(message.topicName))
                topicDropdownInput.SetNullValue();
            else
                topicDropdownInput.SetValue(message.topicName);

            thingDropdownInput.OnValueChanged += (id) =>
            {
                message.thingName = SketchAPI.GetDataSource(id)?.name;
                SetTopicValues(topicDropdownInput, id, topicType);
            };

            topicDropdownInput.OnValueChanged += (topic) =>
            {
                message.topicName = topic;
            };

            var errorLevelInput = new CustomDropdownMenu<ErrorLevel>("", res.Q<VisualElement>("errorLevelInput"));
            errorLevelInput.SetValue(message.errorLevel);
            errorLevelInput.OnValueChanged += e => message.errorLevel = e;

            TextField errorMessageInput = res.Q<TextField>("errorMessageInput");
            errorMessageInput.value = message.errorMessage;
            errorMessageInput.RegisterValueChangedCallback(e => message.errorMessage = e.newValue);

            return res;
        }

        private void SetTopicValues(CustomDropdownMenu<string> topicDropdownInput, int id, System.Type topicType)
        {
            topicDropdownInput.ClearChoices();

            GenericThing thing = null;
            SketchAPI.GetDataSources(ComponentAbstractManipulationInspector.manipulationConnectorId, (dataSources) =>
            {
                thing = dataSources.Find(d => d.id == id) as GenericThing;
            },
            (e) => Debug.Log(e));

            if (thing != null)
            {
                bool init = false;
                foreach (DataEntry topic in thing.GetEntries(topicType).OrderBy(ntry => ntry.Name))
                {
                    topicDropdownInput.AddChoices(topic.Name);
                    if (!init)
                    {
                        init = true;
                        topicDropdownInput.SetValue(topic.Name, true);
                    }
                }
            }
        }

        /// <summary>
        /// Add a new IOT Test to the current displayed list.
        /// </summary>
        /// <param name="type"></param>
        private void AddIOTTest(IOTTestType type)
        {
            InformationIotTestMessage message = null;

            switch (type)
            {
                case IOTTestType.SignalTest:
                    message = new InformationSignalTestMessage();
                    break;
                case IOTTestType.ValueTest:
                    message = new InformationValueTest();
                    break;
                default:
                    break;
            }

            AddIOTTest(message);
        }

        /// <summary>
        /// Add a new IOT Test from a message to the current displayed list.
        /// </summary>
        /// <param name="message"></param>
        private void AddIOTTest(InformationIotTestMessage message)
        {
            IOTTestEntry entry = MakeEntry(message);

            if (this.areCouldBeDoneConditionsDisplayed)
            {
                this.couldBeDoneIfView.Add(entry.entry);
                this.couldBeDoneIfEntries.Add(entry);
            }
            else
            {
                this.couldNotBeDoneIfView.Add(entry.entry);
                this.couldNotBeDoneIfEntries.Add(entry);
            }

            UpdateConditionsColor();
        }

        /// <summary>
        /// Removed all selected tests all the current displayed list.
        /// </summary>
        private void RemoveSelectedTests()
        {
            List<IOTTestEntry> list = this.areCouldBeDoneConditionsDisplayed ? this.couldBeDoneIfEntries : this.couldNotBeDoneIfEntries;

            foreach (IOTTestEntry e in list.ToList())
            {
                if (e.isSelected)
                {
                    e.entry.RemoveFromHierarchy();
                    this.couldBeDoneIfEntries.Remove(e);
                }
            }

            UpdateConditionsColor();
        }

        /// <summary>
        /// To have a better UI, alternates condition color.
        /// </summary>
        private void UpdateConditionsColor()
        {
            for (int i = 0; i < this.couldBeDoneIfEntries.Count; i++)
            {
                if (i % 2 == 0)
                    this.couldBeDoneIfEntries[i].entry.style.backgroundColor = new Color(0, 0, 0, 0);
                else
                    this.couldBeDoneIfEntries[i].entry.style.backgroundColor = new Color(0.44f, 0.44f, 0.44f, 1);
            }

            for (int i = 0; i < this.couldNotBeDoneIfEntries.Count; i++)
            {
                if (i % 2 == 0)
                    this.couldNotBeDoneIfEntries[i].entry.style.backgroundColor = new Color(0, 0, 0, 0);
                else
                    this.couldNotBeDoneIfEntries[i].entry.style.backgroundColor = new Color(0.44f, 0.44f, 0.44f, 1);
            }
        }

        /// <summary>
        /// Copies iotTests.
        /// </summary>
        private void CopyIotTests()
        {
            this.iotTestsCopied.Clear();

            if (this.areCouldBeDoneConditionsDisplayed)
            {
                foreach (IOTTestEntry c in this.couldBeDoneIfEntries)
                    if (c.isSelected)
                        this.iotTestsCopied.Add(c.message);
            }
            else
            {
                foreach (IOTTestEntry c in this.couldNotBeDoneIfEntries)
                    if (c.isSelected)
                        this.iotTestsCopied.Add(c.message);
            }

            this.pasteIotTestBtn.ClearClassList();
            if (this.iotTestsCopied.Count == 0)
                this.pasteIotTestBtn.AddToClassList("paste-icon-off");
            else
                this.pasteIotTestBtn.AddToClassList("paste-icon-on");
        }

        /// <summary>
        /// Paste copied tests to the current displayed list.
        /// </summary>
        private void PasteIotTests()
        {
            foreach (InformationIotTestMessage c in this.iotTestsCopied)
            {
                InformationIotTestMessage message = null;
                if (c is InformationSignalTestMessage signalTest)
                    message = new InformationSignalTestMessage(signalTest);
                else if (c is InformationValueTest valueTest)
                    message = new InformationValueTest(valueTest);

                AddIOTTest(message);
            }
        }

        #endregion
    }

    public class IOTTestEntry
    {
        public bool isSelected;
        public VisualElement entry;
        public InformationIotTestMessage message;
    }

    public enum IOTTestType
    {
        SignalTest,
        ValueTest
    }
}