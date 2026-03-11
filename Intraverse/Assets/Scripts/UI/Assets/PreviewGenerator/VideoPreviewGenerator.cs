using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace DigitalTwinMaker.Assets.Preview
{
    /// <summary>
    /// For now, generating a preview from video is too heavy, so we only use a default preview.
    /// </summary>
    public class VideoPreviewGenerator : MonoBehaviour
    {
        #region Fields

        [SerializeField]
        private VideoPlayer videoPlayer;

        [SerializeField]
        private RawImage thumbnailVid;

        [SerializeField]
        private Texture2D defaultPreview;

        private Action<Texture2D> resultCallback;

        private bool thumbnailOk;

        private readonly Queue<(string, Action<Texture2D>)> queue = new Queue<(string, Action<Texture2D>)>();

        private bool isProcessing = false;


        #endregion

        public void EnqueueGenerateTexture(string path, Action<Texture2D> resultCallback)
        {
            //queue.Enqueue((path, resultCallback));
            resultCallback?.Invoke(defaultPreview);
        }

        /*private void Update()
        {
            if (queue.Count > 0 && !isProcessing && !SketchAPI.IsSaveLoading)
            {
                var entry = queue.Dequeue();

                GenerateTexture(entry.Item1, entry.Item2);
            }
        }*/

        public void GenerateTexture(string path, Action<Texture2D> resultCallback)
        {
            isProcessing = true;

            this.resultCallback = resultCallback;

            videoPlayer.url = "file:///" + path;
            videoPlayer.frame = 3;
            videoPlayer.Stop();
            videoPlayer.renderMode = VideoRenderMode.APIOnly;
            videoPlayer.sendFrameReadyEvents = true;
            videoPlayer.frameReady += FrameReady;
            videoPlayer.Prepare();
            StartCoroutine(PrepareVideo());
        }

        private void FrameReady(VideoPlayer vp, long frameIndex)
        {
            videoPlayer.Pause();
            thumbnailVid.texture = vp.texture;

            Texture2D thumbnail = Get2DTexture();

            thumbnailVid.texture = thumbnail;

            resultCallback?.Invoke(thumbnail);

            videoPlayer.sendFrameReadyEvents = false; //To stop frameReady events
            vp = null;

            thumbnailOk = true;
        }

        private IEnumerator PrepareVideo()
        {
            yield return new WaitUntil(() => videoPlayer.isPrepared);

            videoPlayer.Play();

            videoPlayer.isLooping = true;

            yield return new WaitUntil(() => thumbnailOk);

            videoPlayer.Pause();

            GC.Collect();

            isProcessing = false;
            thumbnailOk = false;
        }

        private Texture2D Get2DTexture()
        {
            var thumbnail = new Texture2D(thumbnailVid.texture.width, thumbnailVid.texture.height, TextureFormat.RGBA32, false);
            RenderTexture cTexture = RenderTexture.active;
            var rTexture = new RenderTexture(thumbnailVid.texture.width, thumbnailVid.texture.height, 32);
            Graphics.Blit(thumbnailVid.texture, rTexture);

            RenderTexture.active = rTexture;
            thumbnail.ReadPixels(new Rect(0, 0, rTexture.width, rTexture.height), 0, 0);
            thumbnail.Apply();

            Color[] pixels = thumbnail.GetPixels();

            RenderTexture.active = cTexture;

            rTexture.Release();

            return thumbnail;
        }
    }
}