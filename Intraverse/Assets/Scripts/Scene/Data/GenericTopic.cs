
namespace DigitalTwinMaker.Scene
{
    public class GenericTopic : DataEntry
    {
        public AbstractTopicType TopicType;

        public override void LoadEntry(DataEntry entry, bool forceUpdateComponent = false)
        {
            if (entry is GenericTopic)
            {
                if (TopicType != ((GenericTopic)entry).TopicType)
                {
                    TopicType = ((GenericTopic)entry).TopicType;
                    forceUpdateComponent = true;
                }
            }

            base.LoadEntry(entry, forceUpdateComponent);
        }
    }
}