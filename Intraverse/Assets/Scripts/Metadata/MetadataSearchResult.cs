

using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class MetadataSearchResult
    {
        public MetadataSearchResult() { }
        public Metadata Document { get; set; }
        public double SimilarityScore { get; set; }

    }

}
