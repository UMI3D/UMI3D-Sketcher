namespace Intraverse.Common.Services.Metadata
{
#nullable enable
    public class MetadataUserRequestBySimilaritySettings :
        MetadataUserRequestAdvancedSettings
    {
        public float? threshold = 0.7f;
        public int? resultNumber = 3;
    }
#nullable disable
}
