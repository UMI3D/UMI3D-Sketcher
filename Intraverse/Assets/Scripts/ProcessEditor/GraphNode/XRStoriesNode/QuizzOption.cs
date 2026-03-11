using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using dtm.graph;
using System.Collections;

namespace dtm.process.nodes
{

    public class QuizzOption : MenuOption
    {
        #region Fields

        public ResourceInformation thumbnail;

        private bool isCorrect;

        private float score = 0;

        #endregion

        #region Methods

        public QuizzOption(MenuNode associatedNode, string answerName, NodePort port) : base(associatedNode, answerName, port)
        {
        }

        public QuizzOption(MenuNode associatedNode, QuizzOptionInformation information) : base(associatedNode, information)
        {
        }

        public override void SetParameterFromData(MenuOptionInformation option, bool isLoading)
        {
            base.SetParameterFromData(option, isLoading);

            if (option is QuizzOptionInformation quizzInfo)
            {
                if (string.IsNullOrEmpty(quizzInfo.thumbnailId))
                {
                    thumbnail = null;
                }
                else
                    TwinPlayer.StartCoroutine(SetThumbnail(quizzInfo.thumbnailId));

                isCorrect = quizzInfo.isCorrect;
                score = quizzInfo.score;
            }
        }

        private IEnumerator SetThumbnail(string id)
        {
            bool hadToWait = false;

            while (TwinPlayer.Instance.IsSceneDiffLoading() || TwinPlayer.Instance.IsSceneLoading())
            {
                hadToWait = true;
                yield return null;
            }


            if (LocalLibrary.Instance.resources.TryGetValue(id, out ResourceInformation info))
            {
                thumbnail = info;

                if (hadToWait)
                    PlayAPI.onProcessNodeModified?.Invoke(associatedNode.Graph.Id, associatedNode.GetInformationForUI() as ProcessNodeInformation);
            }
            else
            {
                Console.LogError("Impossible to set thumbnail for quizz answer : no image found with id " + id, DigitalTwinMaker.LOG_SEVERITY.High);
                thumbnail = null;
            }
        }


        public override MenuOptionInformation GetInformation(bool isForUI)
        {
            var info = new QuizzOptionInformation
            {
                thumbnailId = thumbnail != null ? thumbnail.id : string.Empty,
                isCorrect = isCorrect,
                score = score
            };

            FillData(info, isForUI);

            return info;
        }

        #endregion
    }

    public class QuizzOptionInformation : MenuOptionInformation
    {
        public string thumbnailId = string.Empty;

        public bool isCorrect = false;

        public float score = 0;
    }
}