/// <summary>
/// A test on a boolean provided by a DataEntry.
/// </summary>
public class SignalTest : IOTTest
{
    /// <summary>
    /// Expected value for the DataEntry.
    /// </summary>
    private readonly bool expectedValue;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public SignalTest(InformationIotTestMessage message) : base(message)
    {
        if (message is InformationSignalTestMessage msg)
        {
            this.expectedValue = msg.expectedValue;
        }
        else
        {
            throw new ImpossibleToCreateIOTTestFromMessage("InformationSignalTestMessage", message.GetType().ToString());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override InformationIotTestMessage GetInformation()
    {
        var msg = new InformationSignalTestMessage
        {
            expectedValue = this.expectedValue
        };
        SetInformation(msg);

        return msg;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override bool PerformInternalTest()
    {
        return this.topic.Value.b == this.expectedValue;
    }
}

public class InformationSignalTestMessage : InformationIotTestMessage
{
    public bool expectedValue;

    public InformationSignalTestMessage(InformationSignalTestMessage message) : base(message)
    {
        this.expectedValue = message.expectedValue;
    }

    public InformationSignalTestMessage() : base()
    {

    }
}
