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
            this.reader = GetReader();
            this.writer = GetWriter();
        }

        public override ITwinReader GetReader()
        {
            if (this.reader == null)
            {
                this.reader = new DTMReader();
            }

            return this.reader;
        }

        public override ITwinWriter GetWriter()
        {
            if (this.writer == null)
            {
                this.writer = new DTMWriter();
            }

            return this.writer;
        }
    }
}