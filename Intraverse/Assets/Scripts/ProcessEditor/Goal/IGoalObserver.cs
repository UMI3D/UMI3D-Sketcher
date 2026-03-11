using dtm.process.nodes;
using static dtm.process.GoalSimulator;

namespace dtm.process
{
    /// <summary>
    /// Interface to make a Dreamtime entity observe a <see cref="GoalGraphModel"/> updates about its simulation.
    /// </summary>
    public interface IGoalObserver
    {
        abstract void OnGoalUpdate(GoalGraphModel model, GoalState state, AbstractProcessNode nodeTriggeredUpdate);
    }
}
