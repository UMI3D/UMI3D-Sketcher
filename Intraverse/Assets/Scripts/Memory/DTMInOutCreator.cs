
namespace DigitalTwinMaker
{
    public abstract class DTMInOutCreator
    {
        //Loader version
        public string currentInOutVersion = "0.6.0";

        public abstract ITwinWriter GetWriter();

        public abstract ITwinReader GetReader();
    }
}