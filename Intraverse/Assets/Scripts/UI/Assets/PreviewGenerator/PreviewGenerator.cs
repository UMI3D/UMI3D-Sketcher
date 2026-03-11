using inetum.unityUtils;
using System;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker.Assets.Preview
{
    /// <summary>
    /// This class is reponsible for generating a thumbnail for <see cref="AbstractAssetItem"/>.
    /// </summary>
    public class PreviewGenerator : SingleBehaviour<PreviewGenerator>
    {

        [SerializeField]
        private ImagePreviewGenerator imageGenerator;

        [SerializeField]
        private VideoPreviewGenerator videoGenerator;

        /// <summary>
        /// Tries to generate a preview texture of <paramref name="information"/>.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        public void GeneratePreview(string path, Action<Texture2D> resultCallback)
        {
            Texture2D preview = null;

            string fileExtension = path.Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension.Substring(0, fileExtension.Length - 1);

            switch (fileExtension.ToLower())
            {
                case "jpg":
                case "jpeg":
                case "png":
                    preview = imageGenerator.GenerateTexture(path);
                    resultCallback?.Invoke(preview);
                    break;
                case "mp4":
                case "avi":
                case "mov":
                case "mkv":
                    videoGenerator.EnqueueGenerateTexture(path, resultCallback);
                    break;
                default:
                    break;
            }
        }
    }
}
