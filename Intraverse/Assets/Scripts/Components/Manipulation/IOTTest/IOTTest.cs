using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System.Collections;

/// <summary>
/// This class defines tests that can be performed within AbstractManipulationOperation
/// </summary>
public abstract class IOTTest
{
    #region Fields

    /// <summary>
    /// Test name
    /// </summary>
    protected string name;

    /// <summary>
    /// Reference to a manipulation component data.
    /// </summary>
    protected GenericThing thing;

    /// <summary>
    /// Name of the thing that should to linked to.
    /// </summary>
    private string thingName;

    /// <summary>
    /// Defines which data of the <see cref="source"/> to observe.
    /// </summary>
    protected GenericTopic topic;

    /// <summary>
    /// Name of the topic that should to linked to.
    /// </summary>
    private string topicName;

    /// <summary>
    /// Error level triggered by the test
    /// </summary>
    private readonly ErrorLevel errorLevel;

    /// <summary>
    /// Message associated to the error.
    /// </summary>
    private readonly string errorMessage;

    public delegate void OnTestFailedDelegate(ErrorLevel level, string testName, string errorMessage);

    public event OnTestFailedDelegate OnTestFailed;

    #endregion

    #region Methods

    /// <summary>
    /// Constructor from message.
    /// </summary>
    /// <param name="message"></param>
    public IOTTest(InformationIotTestMessage message)
    {
        this.name = message.name;

        this.thingName = message.thingName;
        this.topicName = message.topicName;

        if (!string.IsNullOrEmpty(message.thingName))
        {
            ConnectorManager.StartCoroutine(InitThingAndTopicCoroutine(message));
        }
        else
        {
            this.thing = null;
            this.topic = null;
        }

        this.errorLevel = message.errorLevel;
        this.errorMessage = message.errorMessage;
    }

    /// <summary>
    /// After a loading save, the thing related to this test could be not already created, so we need to wait.
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private IEnumerator InitThingAndTopicCoroutine(InformationIotTestMessage message)
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
        {
            yield return null;
        }

        GenericThing thing = ProcessOperationManager.GetThing(message.thingName);

        this.thing = thing;
        if (this.thing != null)
            this.thingName = thing.name;
        else
            UnityEngine.Debug.LogError("Should not happen. Contact an UMI3D expert. " + message.thingName);

        this.topic = (thing != null) ? thing.GetEntry(message.topicName) as GenericTopic : null;

        if (this.topic != null)
            this.topicName = this.topic.Name;
    }

    /// <summary>
    /// Performs the IOTTest and returns the result.
    /// </summary>
    /// <returns></returns>
    public bool PerformTest(bool expectedValue)
    {
        if (this.thing == null || this.topic == null)
        {
            PlayAPI.Log("Warning : " + this.name + " test will be false because no thing or topic is set.", DigitalTwinMaker.LOG_SEVERITY.Medium);
            return false;
        }

        bool test = PerformInternalTest();

        if (test != expectedValue)
        {
            OnTestFailed?.Invoke(this.errorLevel, this.name, this.errorMessage);
        }
        else
        {
            ProcessOperationManager.NotifySuccess(new OperationError()
            {
                errorLevel = ErrorLevel.Valid,
                testName = this.name,
                errorMessage = ""
            });
        }

        return test;
    }

    /// <summary>
    /// Perform internal iot test;
    /// </summary>
    /// <returns></returns>
    protected abstract bool PerformInternalTest();

    /// <summary>
    /// Returns an information to describe a test.
    /// </summary>
    /// <returns></returns>
    public abstract InformationIotTestMessage GetInformation();

    /// <summary>
    /// Fills all InformationIotTestMessage fields which common to IOTTest.
    /// </summary>
    /// <param name="msg"></param>
    protected void SetInformation(InformationIotTestMessage msg)
    {
        msg.name = this.name;
        msg.thingName = this.thingName;
        msg.topicName = this.topicName;
        msg.errorLevel = this.errorLevel;
        msg.errorMessage = this.errorMessage;
    }

    /// <summary>
    /// When <see cref="thing"/> contained by this test is removed, updates data.
    /// </summary>
    /// <param name="thing"></param>
    public void OnThingRemoved(GenericThing thing)
    {
        if (this.thing == null)
            return;

        if (thing.id == this.thing.id)
        {
            this.thing = null;
            this.topic = null;
            this.thingName = string.Empty;
            this.topicName = string.Empty;
        }
    }

    #endregion

    #region Static methods

    /// <summary>
    /// Creates an IOTTest from a InformationIotTestMessage
    /// </summary>
    /// <param name="test"></param>
    /// <returns></returns>
    public static IOTTest CreateTestFromMessage(InformationIotTestMessage msg)
    {
        if (msg is InformationSignalTestMessage)
        {
            return new SignalTest(msg);
        }
        else if (msg is InformationValueTest)
        {
            return new ValueTest(msg);
        }
        else
        {
            UnityEngine.Debug.LogError(msg.GetType() + " not supported");
            return null;
        }
    }

    #endregion
}

public abstract class InformationIotTestMessage : AbstractComponentMessage
{
    public string name;
    public string thingName;
    public string topicName;
    public ErrorLevel errorLevel;
    public string errorMessage;

    public InformationIotTestMessage() : base()
    {

    }

    /// <summary>
    /// Copy constructor.
    /// </summary>
    /// <param name="message"></param>
    public InformationIotTestMessage(InformationIotTestMessage message)
    {
        this.name = message.name;
        this.thingName = message.thingName;
        this.topicName = message.topicName;
        this.errorLevel = message.errorLevel;
        this.errorMessage = message.errorMessage;
    }
}

public enum ErrorLevel
{
    Valid,
    Warning,
    Error,
    Critical
}

public class ImpossibleToCreateIOTTestFromMessage : System.Exception
{
    public ImpossibleToCreateIOTTestFromMessage(string expectedMessageType, string messageTypeReceived)
        : base("Impossible to create this IOTTest from " + messageTypeReceived + ", expected type is " + expectedMessageType)
    {

    }
}