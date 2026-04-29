using UnityEngine;

using Unity.Cinemachine;

using System.Collections.Generic;
using System.Collections;

public class CameraManager : MonoBehaviour
{
    private CinemachineBrain _brain;

    public List<CinemachineCamera> room1Cameras;
    public List<CinemachineCamera> room2Cameras;

    private List<List<CinemachineCamera>> cameraRooms;

    public List<GameObject> cameraUIs = new List<GameObject>();

    [SerializeField]
    private int currentCameraIndex = 0;

    public int currentRoomIndex = 0;

    public static CameraManager Instance { get; private set; }

    bool wasCamMoving = false; // 클래스 변수 (밖에 선언)
    public bool canCameraControl = true;

    public PuzzleBase currentPuzzleScript;

    public enum CameraType
    {
        Room,
        Puzzle
    }

    public CameraType currentCameraType = CameraType.Room;

    public void SetCameraTypePuzzle(CinemachineCamera puzzleCam)
    {
        SetCamera(puzzleCam);
        currentCameraType = CameraType.Puzzle;

    }

    public void SetCameraTypeRoom()
    {
        //currentPuzzleScript.StopPuzzle();

        currentCameraType = CameraType.Room;
        SetCamera(cameraRooms[currentRoomIndex][currentCameraIndex]);

    }

    public void WhenPressStopButton()
    {
        currentPuzzleScript.StopPuzzle();
        SetCameraTypeRoom();
    }

    private void SetUI(int index)
    {


        cameraUIs[index].SetActive(true);
    }

    private void HideAllUIs()
    {
        foreach (var ui in cameraUIs)
        {
            ui.SetActive(false);
        }
    }

    void Awake()
    {
        Instance = this;
        _brain = Camera.main.GetComponent<CinemachineBrain>();
        cameraRooms = new List<List<CinemachineCamera>> { room1Cameras, room2Cameras };
        currentRoomIndex = 0;
        currentCameraIndex = 0;

        SetCameraTypeRoom(); // 시작할 때 룸 카메라로 설정
        SetUI(0);

    }

    void Update()
    {
        bool isBlending = _brain.IsBlending; // 현재 상태 (매 프레임)

        if (isBlending != wasCamMoving)
        {
            OnCameraMoving(isBlending); // 상태가 바뀔 때만 호출
        }

        wasCamMoving = isBlending; // 마지막에 상태 갱신


    }

    public void SetCamera(CinemachineCamera target)
    {
        HideAllUIs();
        foreach (var room in cameraRooms)
        {
            foreach (var cam in room)
            {
                cam.Priority = 0;
            }
        }

        target.Priority = 10;
    }

    void OnCameraMoving(bool moving)
    {
        canCameraControl = !moving; // 카메라가 움직이는 동안은 조작 불가능
        if (moving)
        {
            print("카메라 움직임 시작");

        }
        else
        {
            if (currentCameraType == CameraType.Room)
            {
                print("카메라 정지 - 룸 카메라");
                SetUI(0);
            }
            else
            {

                print("카메라 정지 - 퍼즐 카메라 ,0.3초후 해당 퍼즐 실행");
                canCameraControl = false; // 퍼즐 카메라로 전환 후 퍼즐이 시작되기전까지 카메라 조작 불가능
                StartCoroutine(DelayPuzzleStart());
                SetUI(1);
            }
        }
    }

    IEnumerator DelayPuzzleStart()
    {

        if (currentPuzzleScript != null)
        {
            yield return new WaitForSeconds(0.3f); // 0.3초 대기
            currentPuzzleScript.StartPuzzle();
        }
        canCameraControl = true; // 퍼즐 시작 후 다시 퍼즐정지 및 방카메라로 돌아가기 가능
    }






    public void ToRightCamera(bool isRight)
    {
        if (!canCameraControl)
        {
            print("카메라 이동 중에는 조작할 수 없습니다.");
            return;
        }

        var currentRoomCameras = cameraRooms[currentRoomIndex];

        currentCameraIndex += isRight ? 1 : -1;
        if (currentCameraIndex < 0)
        {
            currentCameraIndex = currentRoomCameras.Count - 1;
        }
        else if (currentCameraIndex >= currentRoomCameras.Count)
        {
            currentCameraIndex = 0;
        }


        SetCamera(currentRoomCameras[currentCameraIndex]);

    }



    public void SwitchRoom(int Roomindex, int setcameraindex = 0)
    {
        if (Roomindex < 0 || Roomindex >= cameraRooms.Count)
        {
            Debug.LogError("Invalid room index");
            return;
        }

        currentRoomIndex = Roomindex;
        currentCameraIndex = setcameraindex; // 방을 바꿀 때 카메라 인덱스 초기화
        SetCamera(cameraRooms[currentRoomIndex][currentCameraIndex]);
    }




}
