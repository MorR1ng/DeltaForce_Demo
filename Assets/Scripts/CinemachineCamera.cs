using Cinemachine;
using UnityEngine;

public class CinemachineCamera : MonoBehaviour
{
    public CinemachineFreeLook cam;

    public float horizontalSpeed; // 视角灵敏度
    public float verticalSpeed; // 视角灵敏度
    public float zoomSpeed; // 缩放灵敏度
    public float minZoom; // 最小缩放
    public float maxZoom; // 最大缩放

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void FixedUpdate()
    {
        // 鼠标控制旋转 (FreeLook相机)
        if (cam != null)
        {
            cam.m_XAxis.Value += Input.GetAxis("Mouse X") * horizontalSpeed * Time.deltaTime;
            cam.m_YAxis.Value -= Input.GetAxis("Mouse Y") * verticalSpeed * Time.deltaTime;
        }

        // 滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0 && cam != null)
        {
            // 调整三个rig地半径
            for (int i = 0; i < 3; i++)
            {
                cam.m_Orbits[i].m_Radius = Mathf.Clamp(
                    cam.m_Orbits[i].m_Radius - scroll * zoomSpeed,
                    minZoom, maxZoom
                );
            }
        }


    }
}
