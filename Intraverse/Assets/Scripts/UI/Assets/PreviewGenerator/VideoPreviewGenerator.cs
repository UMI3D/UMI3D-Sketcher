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

        private readonly Queue<(string, Action<Texture2D>)> queue = new();

        private bool isProcessing = false;

        #endregion

        public void EnqueueGenerateTexture(string path, Action<Texture2D> resultCallback)
        {
            //queue.Enqueue((path, resultCallback));
            resultCallback?.Invoke(this.defaultPreview);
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
            this.isProcessing = true;

            this.resultCallback = resultCallback;

            this.videoPlayer.url = "file:///" + path;
            this.videoPlayer.frame = 3;
            this.videoPlayer.Stop();
            this.videoPlayer.renderMode = VideoRenderMode.APIOnly;
            this.videoPlayer.sendFrameReadyEvents = true;
            this.videoPlayer.frameReady += FrameReady;
            this.videoPlayer.Prepare();
            StartCoroutine(PrepareVideo());
        }

        private void FrameReady(VideoPlayer vp, long frameIndex)
        {
            this.videoPlayer.Pause();
            this.thumbnailVid.texture = vp.texture;

            Texture2D thumbnail = Get2DTexture();

            this.thumbnailVid.texture = thumbnail;

            this.resultCallback?.Invoke(thumbnail);

            this.videoPlayer.sendFrameReadyEvents = false; //To stop frameReady events

            this.thumbnailOk = true;
        }

        private IEnumerator PrepareVideo()
        {
            yield return new WaitUntil(() => this.videoPlayer.isPrepared);

            this.videoPlayer.Play();

            this.videoPlayer.isLooping = true;

            yield return new WaitUntil(() => this.thumbnailOk);

            this.videoPlayer.Pause();

            GC.Collect();

            this.isProcessing = false;
            this.thumbnailOk = false;
        }

        private Texture2D Get2DTexture()
        {
            var thumbnail = new Texture2D(this.thumbnailVid.texture.width, this.thumbnailVid.texture.height, TextureFormat.RGBA32, false);
            RenderTexture cTexture = RenderTexture.active;
            var rTexture = new RenderTexture(this.thumbnailVid.texture.width, this.thumbnailVid.texture.height, 32);
            Graphics.Blit(this.thumbnailVid.texture, rTexture);

            RenderTexture.active = rTexture;
            thumbnail.ReadPixels(new Rect(0, 0, rTexture.width, rTexture.height), 0, 0);
            thumbnail.Apply();
            _ = thumbnail.GetPixels();

            RenderTexture.active = cTexture;

            rTexture.Release();

            return thumbnail;
        }
    }
}