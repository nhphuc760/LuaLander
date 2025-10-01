using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CinemachineZoom2D : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera cinemachineCamera;
    public static CinemachineZoom2D Ins { get; private set; }

    const float NORMAL_ORTHOGRAPHICSIZE = 10f; 
    float targetOrthographicSize = 10f;
    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;

        }
        else
            Destroy(gameObject);
    }
   

    // Update is called once per frame
    void Update()
    {
        float lerpTime = 2f;

        cinemachineCamera.m_Lens.OrthographicSize = Mathf.Lerp(cinemachineCamera.m_Lens.OrthographicSize, targetOrthographicSize, Time.deltaTime * lerpTime) ; 
    }

    public void SetTargetOrthographicSize(float size)
    {
        targetOrthographicSize = size;
    }
    public void SetNormalOrthographicSize()
    {
        SetTargetOrthographicSize(NORMAL_ORTHOGRAPHICSIZE);
    }
}
