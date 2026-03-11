using Intraverse.EventModule.Common;
using System;

namespace Intraverse.GraphEditor.Controller
{
    public static class ProcessToGraphConverter
    {
        [Obsolete("Kept for compatibility, does nothing")]
        public static void TryConvert(dtm.process.ProcessInformation _)
        {

        }

        [Obsolete("Kept for compatibility, does nothing")]
        public static IntraverseEvent? GetIntraverseEventFromProcessEvent(string _)
        {
            return null;
        }

        [Obsolete("Kept for compatibility, does nothing")]
        public static IntraverseEvent? GetIntraverseEventFromOperation(string _)
        {
            return null;
        }
    }
}

namespace dtm.process
{
    /// <summary>
    ///  Serializable class to save data about a <see cref="ProcessEditorModel"/>.
    /// </summary>
    [System.Serializable]
    public class ProcessInformation : Gfi.Utils.Json.JsonEntity
    {
    }
}