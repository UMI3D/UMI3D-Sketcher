using System.Collections.Generic;

namespace DigitalTwinMaker
{
    /// <summary>
    /// All the elements necessay to upload all the files via the resources server
    /// </summary>
    public class FileListToUpload
    {
        public byte[] bytes;
        public string gatesFile = "";
        public string parametersFile = "";
        public string librariesFile = "";
        public string saveVersion = null;

        public string baseFolder = "";

        public List<string> resourcesPaths = new();
        public List<string> modsPaths = new();
        public List<string> twinPaths = new();
    }
}