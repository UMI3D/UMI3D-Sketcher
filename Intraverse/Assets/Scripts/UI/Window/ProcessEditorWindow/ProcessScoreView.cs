
using DigitalTwinMaker.UI;
using dtm.process.variable;
using UnityEngine.UIElements;

namespace dtm.process.view
{
    public class ProcessScoreView : AbstractProcessVariableView
    {
        #region Fields

        private TextField scoreMinField;
        private float min;
        private TextField scoreMaxField;
        private float max;
        private TextField scoreWeightField;
        private float weight;
        private TextField startValueField;
        private float startValue;

        #endregion

        public ProcessScoreView(ProcessScoreInformation information, VisualTreeAsset asset) : base(information, asset)
        {
        }

        /// <summary>
        /// Binds all inputs to be able to edit the data.
        /// </summary>
        public override void BindElement()
        {
            base.BindElement();

            scoreMinField = element.Q<TextField>("score-min-field");
            scoreMinField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (float.TryParse(scoreMinField.value, out float res))
                {
                    SketchAPI.EditProcessVariable(Id, new SetMinProcessScoreMessage { min = res });
                }
                else
                {
                    scoreMinField.value = min.ToString();
                }
            });

            scoreMaxField = element.Q<TextField>("score-max-field");
            scoreMaxField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (float.TryParse(scoreMaxField.value, out float res))
                {
                    SketchAPI.EditProcessVariable(Id, new SetMaxProcessScoreMessage { max = res });
                }
                else
                {
                    scoreMaxField.value = max.ToString();
                }
            });


            scoreWeightField = element.Q<TextField>("score-weight-field");
            scoreWeightField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (float.TryParse(scoreWeightField.value, out float res))
                {
                    SketchAPI.EditProcessVariable(Id, new SetWeightProcessScoreMessage { weight = res });
                }
                else
                {
                    scoreWeightField.value = weight.ToString();
                }
            });

            startValueField = element.Q<TextField>("start-value-field");
            startValueField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (float.TryParse(startValueField.value, out float res))
                {
                    SketchAPI.EditProcessVariable(Id, new SetStartValueProcessScoreMessage { startValue = res });
                }
                else
                {
                    startValueField.value = startValue.ToString();
                }
            });
        }

        /// <summary>
        /// Updates UI with data received from the PlayAPI.
        /// </summary>
        /// <param name="information"></param>
        public override void SetParameterFromInformation(ProcessVariableInformation information)
        {
            base.SetParameterFromInformation(information);

            if (information is ProcessScoreInformation scoreInfo)
            {
                min = scoreInfo.min;
                scoreMinField.SetValueWithoutNotify(min.ToString());

                max = scoreInfo.max;
                scoreMaxField.SetValueWithoutNotify(max.ToString());

                weight = scoreInfo.weight;
                scoreWeightField.SetValueWithoutNotify(weight.ToString());

                startValue = scoreInfo.startValue;
                startValueField.SetValueWithoutNotify(startValue.ToString());
            }
        }
    }
}
