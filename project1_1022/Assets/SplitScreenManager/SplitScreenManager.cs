using UnityEngine;

public class SplitScreenSetup : MonoBehaviour
{
    public Camera topCam;
    public Camera bottomCam;

    void Start()
    {
        // 设置上下分屏
        topCam.rect = new Rect(0f, 0.5f, 1f, 0.5f);
        bottomCam.rect = new Rect(0f, 0f, 1f, 0.5f);

        // 精准匹配可见世界范围
        MatchCameraHeights(topCam, bottomCam);
    }

    void MatchCameraHeights(Camera top, Camera bottom)
    {
        // 以世界空间高度为准，不让画面有失真
        float screenHeight = Screen.height;
        float topHeight = screenHeight * top.rect.height;
        float bottomHeight = screenHeight * bottom.rect.height;

        // 按真实像素比例调整 orthographic size
        bottom.orthographicSize = top.orthographicSize * (bottomHeight / topHeight);
    }
}