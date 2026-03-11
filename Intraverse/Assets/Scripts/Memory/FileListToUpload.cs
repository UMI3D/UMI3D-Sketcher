using System.Collections;
using System.Collections.Generic;
using System.IO;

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

        public List<string> resourcesPaths = new List<string>();
        public List<string> modsPaths = new List<string>();
        public List<string> twinPaths = new List<string>();
    }
}