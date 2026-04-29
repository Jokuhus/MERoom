using UnityEngine;
using Unity.Cinemachine;

public class FixedFPSCamera : MonoBehaviour
{
    public Transform lookTarget;
    public CinemachineCamera myCam;

    public float sensitivity = 200f;

    public float verticalLimit = 5f;   // 상하 제한
    public float horizontalLimit = 5f; // 좌우 제한

    float xRotation = 0f;
    float yRotation = 0f;

    private float _baseX; // 시작 각도 (상하)
    private float _baseY; // 시작 각도 (좌우)

    CinemachineBrain brain;

    void Start()
    {
        brain = Camera.main.GetComponent<CinemachineBrain>();

        // 초기 각도 저장
        _baseX = lookTarget.localEulerAngles.x;
        _baseY = transform.eulerAngles.y;

        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    // void Update()
    // {
    //     camSmoothMove();

    // }

    // TODO: Smooth Camera movement following mouse pointer
    void camSmoothMove()
    {
        var activeCam = brain.ActiveVirtualCamera;
        if (activeCam == null) return;

        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // 누적 회전값
        yRotation += mouseX;
        xRotation -= mouseY;

        // 제한 적용 (기준 ±10도)
        xRotation = Mathf.Clamp(xRotation, -verticalLimit, verticalLimit);
        yRotation = Mathf.Clamp(yRotation, -horizontalLimit, horizontalLimit);

        // 적용
        lookTarget.localRotation = Quaternion.Euler(_baseX + xRotation, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, _baseY + yRotation, 0f);
    }
}