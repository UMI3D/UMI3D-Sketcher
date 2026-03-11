

namespace DigitalTwinMaker
{
    public abstract class DTMInOutCreator
    {
        //Loader version
        public string currentInOutVersion = "0.4.0";

        public abstract ITwinWriter GetWriter();

        public abstract ITwinReader GetReader();
    }
}