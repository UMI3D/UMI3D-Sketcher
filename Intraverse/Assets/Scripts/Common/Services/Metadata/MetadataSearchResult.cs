namespace Intraverse.Common.Services.Metadata
{
#nullable enable
    public class MetadataSearchResult
    {
        public MetadataSearchResult() { }
        public Metadata Document { get; set; }
        public double SimilarityScore { get; set; }
    }
#nullable disable
}
