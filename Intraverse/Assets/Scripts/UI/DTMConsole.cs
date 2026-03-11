using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public enum LogPriority { High, Medium, Low, Comment }


    /// <summary>
    /// This class handles the console.
    /// </summary>
    public class DTMConsole : AbstractPopUp
    {
        #region Fields 

        private readonly VisualElement console;

        private readonly ListView consoleLogListView;
        private readonly List<DTMLog> consoleLogs = new List<DTMLog>();
        private readonly List<DTMLog> consoleLogsDisplayed = new List<DTMLog>();
        private readonly HashSet<DTMLog> consoleLoopedLogsDisplayed = new HashSet<DTMLog>();
        private readonly Button errorLabel;
        private readonly VisualElement errorWarning;
        private readonly Button errorLoop;

        private bool displayHighMessages = true;
        private bool displayMediumMessages = true;
        private bool displayLowMessages = true;
        private bool displayComments = true;

        private static DTMConsole Instance;
        private StyleColor highColor = new StyleColor(new Color(.9f, .24f, .24f));
        private StyleColor mediumColor = new StyleColor(new Color(.87f, .56f, .03f));
        private StyleColor lowColor = new StyleColor(new Color(0, .73f, .45f));
        private StyleColor commentColor = new StyleColor(new Color(.44f, .44f, .44f));

        private string lastStackTrace = "";
        private string lastMessage = "";
        public bool needRefresh { get; private set; }

        #endregion

        #region Methods


        /// <summary>
        /// Displays a log.
        /// </summary>
        /// <param name="log"></param>
        /// <param name="displayPopUp"></param>
        public static void AddLog(DTMLog log, bool displayPopUp)
        {
            // Tests for return
            if (Instance == null)
            {
                Debug.LogError("You must create a ConsoleDTM before using this static function");

                return;
            }
            else if (Application.isBatchMode)
                return;

            // Tests for loop handling
            string stackTrace = StackTraceUtility.ExtractStackTrace();

            if ((Instance.lastStackTrace?.Equals(stackTrace) ?? false) && (Instance.lastMessage?.Equals(log.GetMessage()) ?? false)) // Loop found
            {
                if (!(Instance.consoleLogs[Instance.consoleLogs.Count - 1] is DTMLoopLog loop))
                {
                    loop = new DTMLoopLog(Instance.consoleLogs[Instance.consoleLogs.Count - 1]);
                    loop.Add(log);

                    Instance.consoleLogs.RemoveAt(Instance.consoleLogs.Count - 1);

                    Instance.consoleLogs.Add(loop);
                }

                loop.Add(log);

                Instance.errorLabel.text = loop.GetMessage();

                Instance.errorLoop.text = loop.NumberOfLogs.ToString();
                UIManager.SetVisible(Instance.errorLoop, true);
            }
            else // No loop, new log
            {
                Instance.lastStackTrace = stackTrace;
                Instance.lastMessage = log.GetMessage();

                Instance.consoleLogs.Add(log);

                Instance.errorLabel.text = log.GetMessage();

                switch (log.severity)
                {
                    case LOG_SEVERITY.Comment:
                        Instance.errorLabel.style.color = Instance.commentColor;
                        break;
                    case LOG_SEVERITY.Low:
                        Instance.errorLabel.style.color = Instance.lowColor;
                        break;
                    case LOG_SEVERITY.Medium:
                        Instance.errorLabel.style.color = Instance.mediumColor;
                        break;
                    case LOG_SEVERITY.High:
                        Instance.errorLabel.style.color = Instance.highColor;
                        break;
                    default:
                        break;
                }

                UIManager.SetVisible(Instance.errorWarning, true);
                UIManager.SetVisible(Instance.errorLoop, false);
            }

            if (displayPopUp)
                UIManager.Instance.errorPopUp.Open("An error occured.", $"{log.GetMessage()}");

            Instance.needRefresh = true;

            Instance.RefreshDisplay(); 
        }


        public DTMConsole(VisualElement consolePopUp, Button error, VisualElement warning, Button loop, UIManager uIManager) : base(consolePopUp)
        {
            Instance = this;

            console = consolePopUp;
            consoleLogListView = console.Q<ListView>("consoleLogListView");

            errorLabel = error;
            errorWarning = warning;
            errorLoop = loop;

            uIManager.LateCallBack.AddListener(Refresh);

            //Bind toggle button
            Toggle logHighPriority = console.Q<Toggle>("logHighPriority");
            logHighPriority.RegisterValueChangedCallback(e =>
            {
                if (e.newValue)
                    logHighPriority.AddToClassList("highPriorityActive");
                else
                    logHighPriority.RemoveFromClassList("highPriorityActive");

                displayHighMessages = e.newValue;

                needRefresh = true;

                RefreshDisplay();
            });

            Toggle logMediumPriority = console.Q<Toggle>("logMediumPriority");
            logMediumPriority.RegisterValueChangedCallback(e =>
            {
                if (e.newValue)
                    logMediumPriority.AddToClassList("mediumPriorityActive");
                else
                    logMediumPriority.RemoveFromClassList("mediumPriorityActive");

                displayMediumMessages = e.newValue;

                needRefresh = true;

                RefreshDisplay();
            });

            Toggle logLowPriority = console.Q<Toggle>("logLowPriority");
            logLowPriority.RegisterValueChangedCallback(e =>
            {
                if (e.newValue)
                    logLowPriority.AddToClassList("lowPriorityActive");
                else
                    logLowPriority.RemoveFromClassList("lowPriorityActive");

                displayLowMessages = e.newValue;

                needRefresh = true;

                RefreshDisplay();
            });

            Toggle logComment = console.Q<Toggle>("logComment");
            logComment.RegisterValueChangedCallback(e =>
            {
                if (e.newValue)
                    logComment.AddToClassList("commentPriorityActive");
                else
                    logComment.RemoveFromClassList("commentPriorityActive");

                displayComments = e.newValue;

                needRefresh = true;

                RefreshDisplay();
            });

            error.clickable.clicked += () => OpenPopUp();
            loop.clickable.clicked += () => OpenPopUp();
            console.Q<Button>("closeConsolePopup").clickable.clicked += () => ClosePopUp();

            consoleLogListView.selectionType = SelectionType.None;

            if (consoleLogListView.makeItem == null)
                consoleLogListView.makeItem = MakeItem;
            if (consoleLogListView.bindItem == null)
                consoleLogListView.bindItem = BindItem;

            consoleLogListView.itemsSource = consoleLogs;
            needRefresh = true;

            SketchAPI.OnConsoleLog += AddLog;

            SketchAPI.OnReset += ResetConsole;
        }

        public void Refresh()
        {
            if (needRefresh == true)
            {
                consoleLogListView.Rebuild();
                needRefresh = false;
            }
        }

        /// <summary>
        /// Refreshs the console log list according to the filters chosen by the user.
        /// </summary>
        private void RefreshDisplay()
        {
            if (!IsDisplayed())
                return;

            if (!needRefresh)
                return;

            consoleLogsDisplayed.Clear();
            consoleLoopedLogsDisplayed.Clear();
            foreach (DTMLog log in consoleLogs)
            {
                bool shouldBeDisplayed = false;
                switch (log.severity)
                {
                    case LOG_SEVERITY.Comment:
                        shouldBeDisplayed = displayComments ? true : false;
                        break;
                    case LOG_SEVERITY.Low:
                        shouldBeDisplayed = displayLowMessages ? true : false;
                        break;
                    case LOG_SEVERITY.Medium:
                        shouldBeDisplayed = displayMediumMessages ? true : false;
                        break;
                    case LOG_SEVERITY.High:
                        shouldBeDisplayed = displayHighMessages ? true : false;
                        break;
                    default:
                        break;
                }

                if (shouldBeDisplayed)
                {
                    consoleLogsDisplayed.Add(log);

                    if (log is DTMLoopLog loop && loop.isOpened)
                    {
                        foreach (DTMLog loopedLog in loop.logs)
                        {
                            consoleLogsDisplayed.Add(loopedLog);
                            consoleLoopedLogsDisplayed.Add(loopedLog);
                        }
                    }
                }
            }

            consoleLogListView.itemsSource = consoleLogsDisplayed;
            consoleLogListView.Rebuild();
        }

        /// <summary>
        /// Used by the ListView to create a new entry.
        /// </summary>
        /// <returns></returns>
        private VisualElement MakeItem()
        {
            TemplateContainer element = UIManager.Instance.consoleLogItem.CloneTree();

            element.RegisterCallback<MouseDownEvent>((e) =>
            {
                if (element.userData is DTMLoopLog loop)
                {
                    loop.isOpened = !loop.isOpened;

                    needRefresh = true;

                    RefreshDisplay();
                }
                else
                    UIManager.Instance.errorPopUp.Open(
                            "Console Log " + element.Q<Label>("dateConsoleLogItem").text + " - " + element.Q<Label>("timeConsoleLogItem").text,
                            element.Q<Label>("descriptionConsoleLogItem").text);
            });

            return element;
        }

        /// <summary>
        /// Used by the ListView to bind the UI of a new entry.
        /// </summary>
        /// <returns></returns>
        private void BindItem(VisualElement element, int index)
        {
            VisualElement priorityCircle = element.Q<VisualElement>("priorityCircle");
            priorityCircle.parent.parent.ClearClassList();

            Label dateConsoleLogItem = element.Q<Label>("dateConsoleLogItem");
            Label timeConsoleLogItem = element.Q<Label>("timeConsoleLogItem");
            Label descriptionConsoleLogItem = element.Q<Label>("descriptionConsoleLogItem");

            VisualElement leftBorder = element.Q<VisualElement>("leftBorder");
            VisualElement closedLoop = element.Q<VisualElement>("closedLoop");
            VisualElement openedLoop = element.Q<VisualElement>("openedLoop");

            DTMLog log = consoleLogsDisplayed[index];

            // Loop ?

            var loop = log as DTMLoopLog;
            element.userData = loop;

            leftBorder.style.display = (consoleLoopedLogsDisplayed.Contains(log)) ? DisplayStyle.Flex : DisplayStyle.None;

            closedLoop.style.display = (loop == null || loop.isOpened) ? DisplayStyle.None : DisplayStyle.Flex;
            openedLoop.style.display = (loop == null || !loop.isOpened) ? DisplayStyle.None : DisplayStyle.Flex;

            // Log

            switch (log.severity)
            {
                case LOG_SEVERITY.Comment:
                    priorityCircle.style.backgroundColor = commentColor;
                    break;
                case LOG_SEVERITY.Low:
                    priorityCircle.style.backgroundColor = lowColor;
                    break;
                case LOG_SEVERITY.Medium:
                    priorityCircle.style.backgroundColor = mediumColor;
                    break;
                case LOG_SEVERITY.High:
                    priorityCircle.style.backgroundColor = highColor;
                    break;
                default:
                    break;
            }

            dateConsoleLogItem.text = log.logTime.Year + " / " + log.logTime.Month + " / " + log.logTime.Day;
            timeConsoleLogItem.text = loop?.NumberOfLogs.ToString() ?? log.logTime.ToString("HH:mm:ss.ff");
            descriptionConsoleLogItem.text = log.GetMessage();
        }

        private void ResetConsole()
        {
            UIManager.SetVisible(errorWarning, false);
            UIManager.SetVisible(errorLoop, false);
            UIManager.SetVisible(console, false, true);
            errorLabel.text = "";
            consoleLogsDisplayed.Clear();
            consoleLoopedLogsDisplayed.Clear();
            consoleLogs.Clear();
            consoleLogListView.itemsSource = consoleLogsDisplayed;
            consoleLogListView.Rebuild();

            lastStackTrace = "";
            lastMessage = "";
            needRefresh = false;
        }

        public override void OpenPopUp()
        {
            if (IsDisplayed())
                return;

            needRefresh = true;

            base.OpenPopUp();

            RefreshDisplay();
        }

        public override void ValidatePopUp()
        {
            ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            foreach (DTMLog log in consoleLogs)
                if (log is DTMLoopLog loop)
                    loop.isOpened = false;
        }

        #endregion
    }

    public class DTMLoopLog : DTMLog
    {
        public List<DTMLog> logs = new List<DTMLog>();

        public bool isOpened = false;

        public int NumberOfLogs => logs.Count;

        public DTMLoopLog(DTMLog log)
            : base(log.GetMessage(), log.severity, log.addonId, log.addonVersion)
        {
            logs.Add(log);
        }

        public void Add(DTMLog log)
        {
            logs.Add(log);
        }
    }
}

