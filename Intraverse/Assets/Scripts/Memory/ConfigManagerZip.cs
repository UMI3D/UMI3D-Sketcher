namespace DigitalTwinMaker
{
    public class ConfigManagerZip : DTMInOutCreator
    {

        private ITwinReader reader;
        private ITwinWriter writer;

        public enum InOUTType
        {
            JSONTYPE
        }

        public ConfigManagerZip()
        {
            reader = GetReader();
            writer = GetWriter();
        }

        public override ITwinReader GetReader()
        {
            if (reader == null)
            {
                reader = new DTMReader();
            }

            return reader;
        }

        public override ITwinWriter GetWriter()
        {
            if (writer == null)
            {
                writer = new DTMWriter();
            }

            return writer;
        }
    }
}