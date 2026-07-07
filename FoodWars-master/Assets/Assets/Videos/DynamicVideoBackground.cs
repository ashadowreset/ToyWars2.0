using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
[RequireComponent(typeof(RawImage))]
public class DynamicVideoBackground : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    private RawImage rawImage;
    private RenderTexture renderTexture;

    private void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        rawImage = GetComponent<RawImage>();

        SetupRenderTexture();

        videoPlayer.targetTexture = renderTexture;
        rawImage.texture = renderTexture;
    }

    private void SetupRenderTexture()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
        }

        renderTexture = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        renderTexture.Create();
    }

    private void OnRectTransformDimensionsChange()
    {
        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            SetupRenderTexture();
            videoPlayer.targetTexture = renderTexture;
            rawImage.texture = renderTexture;
        }
    }

    private void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
        }
    }
}