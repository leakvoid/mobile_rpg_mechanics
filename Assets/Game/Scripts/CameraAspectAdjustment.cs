using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraAspectAdjustment : MonoBehaviour
{
    void Start()
    {
        Camera mainCamera = Camera.main;
        float targetAspect = 9f / 16f; // 16:9 portrait
        float currentAspect = (float)Screen.width / Screen.height;

        if (Mathf.Abs(currentAspect - targetAspect) > 0.01f)
        {
            Rect viewportRect = mainCamera.rect;
            if (currentAspect > targetAspect)
            {
                // Device is wider than 16:9, add pillarboxes
                float scale = currentAspect / targetAspect;
                viewportRect.width = 1f / scale;
                viewportRect.x = (1f - viewportRect.width) / 2f;
            }
            else
            {
                // Device is taller than 16:9, add letterboxes
                float scale = targetAspect / currentAspect;
                viewportRect.height = 1f / scale;
                viewportRect.y = (1f - viewportRect.height) / 2f;
            }
            mainCamera.rect = viewportRect;
        }
    }
}
