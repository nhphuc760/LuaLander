using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLevel : MonoBehaviour
{
    [SerializeField] int level;
    [SerializeField] Transform LanderStartPosition;
    [SerializeField] Transform cameraTargetStart;
    [SerializeField]
    float zoomOrthographicSize = 25f;
    public int GetLevelNumber()
    {
        return level;
    }
    public Vector3 GetStartPosition()
    {
        return LanderStartPosition.position;
    }
    public Transform GetCameraTargetTransform()
    {
        return cameraTargetStart;
    }
    public float GetZoomOrthographicSize()
    {
        return zoomOrthographicSize;
    }
}
