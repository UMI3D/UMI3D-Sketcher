public enum IOTTestComparator
{
    Equal, Greater, Less, GreaterOrEqual, LessOrEqual, Different, None
}

/// <summary>
/// A test on a float provided by a DataEntry. Test order (example with Greater) : firstValueToCompareTo > topic.Value > secondValueToCompareTo. 
/// </summary>
public class ValueTest : IOTTest
{
    /// <summary>
    /// The DataEntry will be compared with value : firstValueToCompareTo > (firstComparator) topic.Value.
    /// </summary>
    private readonly float firstValueToCompareTo;

    /// <summary>
    /// First comparator used for this test : firstValueToCompareTo > (firstComparator) topic.Value.;
    /// </summary>
    private readonly IOTTestComparator firstComparator = IOTTestComparator.None;

    /// <summary>
    /// The DataEntry will be comparedwith value : topic.Value < (secondComparator) secondValueToCompareTo.
    /// </summary>
    private readonly float secondValueToCompareTo;

    /// <summary>
    /// First comparator used for this test :  topic.Value < (secondComparator) secondValueToCompareTo;
    /// </summary>
    private readonly IOTTestComparator secondComparator = IOTTestComparator.None;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public ValueTest(InformationIotTestMessage message) : base(message)
    {
        if (message is InformationValueTest msg)
        {
            this.firstComparator = msg.firstComparator;
            this.firstValueToCompareTo = msg.firstValueToCompareTo;

            this.secondComparator = msg.secondComparator;
            this.secondValueToCompareTo = msg.secondValueToCompareTo;
        }
        else
        {
            throw new ImpossibleToCreateIOTTestFromMessage("InformationValueTest", message.GetType().ToString());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override InformationIotTestMessage GetInformation()
    {
        var msg = new InformationValueTest
        {
            firstComparator = this.firstComparator,
            firstValueToCompareTo = this.firstValueToCompareTo,
            secondComparator = this.secondComparator,
            secondValueToCompareTo = this.secondValueToCompareTo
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
        return PerformSingleTest(this.firstComparator, this.firstValueToCompareTo) && PerformSingleTest(this.secondComparator, this.secondValueToCompareTo, true); ;
    }

    /// <summary>
    /// Comparare topic.Value with valueToCompareTo in this order (if reverseOrder = false) : valueToCompareTo < topic.Value.
    /// </summary>
    /// <param name="comparator"></param>
    /// <param name="valueToCompareTo"></param>
    /// <param name="reverseOrder"></param>
    private bool PerformSingleTest(IOTTestComparator comparator, float valueToCompareTo, bool reverseOrder = false)
    {
        if (reverseOrder)
        {
            switch (comparator)
            {
                case IOTTestComparator.Greater:
                    comparator = IOTTestComparator.Less;
                    break;
                case IOTTestComparator.Less:
                    comparator = IOTTestComparator.Greater;
                    break;
                case IOTTestComparator.GreaterOrEqual:
                    comparator = IOTTestComparator.LessOrEqual;
                    break;
                case IOTTestComparator.LessOrEqual:
                    comparator = IOTTestComparator.GreaterOrEqual;
                    break;
            }
        }

        switch (comparator)
        {
            case IOTTestComparator.Greater:
                return valueToCompareTo > this.topic.Value.n;
            case IOTTestComparator.Less:
                return valueToCompareTo < this.topic.Value.n;
            case IOTTestComparator.GreaterOrEqual:
                return valueToCompareTo >= this.topic.Value.n;
            case IOTTestComparator.LessOrEqual:
                return valueToCompareTo <= this.topic.Value.n;
            case IOTTestComparator.Different:
                return this.topic.Value.n != valueToCompareTo;
            case IOTTestComparator.Equal:
                return this.topic.Value.n == valueToCompareTo;
            case IOTTestComparator.None:
                return true;
            default:
                UnityEngine.Debug.Log(comparator + " is not an operator supported");
                return false;
        }
    }
}

public class InformationValueTest : InformationIotTestMessage
{
    public IOTTestComparator firstComparator = IOTTestComparator.Greater;

    public float firstValueToCompareTo;

    public IOTTestComparator secondComparator = IOTTestComparator.None;

    public float secondValueToCompareTo;

    public InformationValueTest(InformationValueTest message) : base(message)
    {
        this.firstValueToCompareTo = message.firstValueToCompareTo;
        this.firstComparator = message.firstComparator;
        this.secondComparator = message.secondComparator;
        this.secondValueToCompareTo = message.secondValueToCompareTo;
    }

    public InformationValueTest() : base()
    {

    }
}