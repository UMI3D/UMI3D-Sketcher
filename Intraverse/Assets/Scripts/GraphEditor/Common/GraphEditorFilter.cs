using System;

namespace Intraverse.GraphEditor.Common
{
    /// <summary>
    /// A group of filter, can be used to set <see cref="Model.GraphNamedEntity.Filter"/>.
    /// Filter are only used by the view to improve user experience, they are not security rules at all.
    /// </summary>
    public class GraphEditorFilter
    {
        /// <summary>
        /// For now only implement for ResourceInformation.
        /// </summary>
        public const string extensionFilter = "extension:";

        /// <summary>
        /// For now only implement for AbstractComponent.
        /// </summary>
        public const string typeFilter = "type:";

        public const string imageResourceFilter = extensionFilter + ".jpg;.jpeg;.png;.tif;.gif;.exr";

        public const string objectResourceFilter = extensionFilter + ".bundle;.glb;.gltf;.obj";

        public const string soundResourceFilter = extensionFilter + ".mp3;.ogg;.wav;.flac;.aif;.aiff;.mod;.it;.xm";

        public const string videoResourceFilter = extensionFilter + ".asf;.avi;.dv;.m4v;.mov;.mp4;.mpg;.mpeg;.ogv;.vp8;.webm;.wmv";

        public const string poseResourceFilter = extensionFilter + ".umi3dpose";

        /// <summary>
        /// Returns a filter which tells view object of type <paramref name="types"/> are expected.
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        public static string GetFilterForType(params Type[] types)
        {
            string res = typeFilter;

            foreach (Type t in types)
            {
                res += t.AssemblyQualifiedName + ";";
            }

            return res;
        }
    }
}

