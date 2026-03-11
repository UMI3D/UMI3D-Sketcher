using DigitalTwinMaker.Assets;
using dtm.graph;
using dtm.graphview;
using dtm.process.view.manipulator;

using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.process.view
{
    public class GoalGraphView : GraphView
    {
        public string Name { get; set; }

        public bool DisplayGuides { get; set; }

        #region Fields only for XRStories project

        public ScoreType ScoreType { get; set; }

        public string Duration { get; set; }

        public ResourceItem Thumbnail { get; set; }
        public float RequiredScore { get; internal set; }

        #endregion

        public GoalGraphView(GraphModelInformation information, GraphEditorWindow window) : base(information, window)
        {
            if (information is GoalGraphInformation goal)
            {
                Name = goal.graphName;
                DisplayGuides = goal.displayOperationGuides;
                ScoreType = goal.scoreType;
                Duration = goal.duration;
                RequiredScore = goal.requiredScore;

                var resourceThumbnail = AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
                {
                    if (asset is ResourceItem item)
                        if (item.Id == goal.thumbnailId)
                            return true;
                        else
                            return false;
                    else
                        return false;
                }) as ResourceItem;

                Thumbnail = resourceThumbnail;

                Container.AddManipulator(new RectangleSelectionManipulator(this));
                Container.Set(50, 5, ProcessEditorWindow.Instance.lineGridColor, ProcessEditorWindow.Instance.caseGridColor);
            }
            else
            {
                Debug.LogError("Impossible to recreate the goal graph.");
            }
        }
    }

}
