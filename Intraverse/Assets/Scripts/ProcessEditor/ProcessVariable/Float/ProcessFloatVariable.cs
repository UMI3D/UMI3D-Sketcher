
namespace dtm.process.variable
{
    public class ProcessFloatVariable : AbstractProcessVariable<float>
    {
        public ProcessFloatVariable(string name) : base(name)
        {
        }

        public ProcessFloatVariable(string name, float value) : base(name, value)
        {
        }

        public ProcessFloatVariable(ProcessVariableInformation information) : base(information)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override ProcessVariableInformation GetInformation()
        {
            var info = new ProcessFloatVariableInformation();
            FillInformationData(info);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetDataFromInformation(ProcessVariableInformation information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public override bool ValueEquals(float v)
        {
            return GetValue() == v;
        }
    }

    #region Message

    public class ProcessFloatVariableInformation : ProcessVariableInformation
    {
    }

    #endregion
}

