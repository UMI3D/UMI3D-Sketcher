using UnityEngine;

namespace dtm.process.variable
{
    public class ProcessScore : ProcessFloatVariable
    {
        public float min = 0;

        public float max = 10;

        public float weight = 1;

        private float _startValue = 0;

        public ProcessScore(string name) : base(name)
        {
        }

        public ProcessScore(string name, float value) : base(name, value)
        {
            _startValue = value;
        }

        public ProcessScore(ProcessScoreInformation information) : base(information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetDataFromInformation(ProcessVariableInformation information)
        {
            base.SetDataFromInformation(information);

            if (information is ProcessScoreInformation info)
            {
                min = info.min;
                max = info.max;
                weight = info.weight;
                StartValue = info.startValue;
                value = StartValue;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override ProcessVariableInformation GetInformation()
        {
            var info = new ProcessScoreInformation
            {
                min = min,
                max = max,
                weight = weight,
                startValue = StartValue
            };

            FillInformationData(info);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessVariableMessage message)
        {
            base.ReceiveMessage(message);

            switch (message)
            {
                case SetMinProcessScoreMessage setMinProcessScoreMessage:
                    min = setMinProcessScoreMessage.min;
                    StartValue = StartValue;
                    PlayAPI.onProcessVariableModified.Invoke(GetInformation());
                    break;
                case SetMaxProcessScoreMessage setMaxProcessScoreMessage:
                    max = setMaxProcessScoreMessage.max;
                    StartValue = StartValue;
                    value = StartValue;
                    PlayAPI.onProcessVariableModified.Invoke(GetInformation());
                    break;
                case SetWeightProcessScoreMessage setWeightProcessScoreMessage:
                    weight = setWeightProcessScoreMessage.weight;
                    PlayAPI.onProcessVariableModified.Invoke(GetInformation());
                    break;
                case SetStartValueProcessScoreMessage setStartValueProcessScoreMessage:
                    StartValue = setStartValueProcessScoreMessage.startValue;
                    PlayAPI.onProcessVariableModified.Invoke(GetInformation());
                    break;
                default:
                    break;
            }
        }

        public override void SetValue(float v)
        {
            value = Mathf.Clamp(v, min, max);
        }

        /// <summary>
        /// Getter and setter for default value.
        /// </summary>
        public float StartValue
        {
            get => _startValue;
            set
            {
                _startValue = Mathf.Clamp(value, min, max);
                value = _startValue;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void ResetValue()
        {
            value = StartValue;
        }
    }

    public class ProcessScoreInformation : ProcessVariableInformation
    {
        public float min = 0;

        public float max = 0;

        public float weight = 0;

        public float startValue = 0;
    }

    public class SetMinProcessScoreMessage : ProcessVariableMessage
    {
        public float min = 0;
    }
    public class SetMaxProcessScoreMessage : ProcessVariableMessage
    {
        public float max = 0;
    }
    public class SetWeightProcessScoreMessage : ProcessVariableMessage
    {
        public float weight = 0;
    }
    public class SetStartValueProcessScoreMessage : ProcessVariableMessage
    {
        public float startValue = 0;
    }


}

