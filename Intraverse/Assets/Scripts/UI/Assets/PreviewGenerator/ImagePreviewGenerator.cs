using System.IO;
using UnityEngine;

namespace DigitalTwinMaker.Assets.Preview
{
    public class ImagePreviewGenerator : MonoBehaviour
    {
        public Texture2D GenerateTexture(string path)
        {
            Texture2D preview = null;

            byte[] fileData;

            if (File.Exists(path))
            {
                fileData = File.ReadAllBytes(path);
                preview = new Texture2D(2, 2);
                preview.LoadImage(fileData);
            }
            else
            {
                UnityEngine.Debug.LogError("Impossible to find : " + path);
            }

            return preview;
        }
    }
}