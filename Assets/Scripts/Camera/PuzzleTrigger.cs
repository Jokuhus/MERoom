using MERoom.Interactions;
using Unity.Cinemachine;
using UnityEngine;

public class PuzzleTrigger : InteractableObject, ISetPuzzleCam
{

    public CinemachineCamera puzzleCamera;
    //public IPuzzleStartStop puzzleScript;


    public PuzzleBase puzzleScript;



    public void SetPuzzleCam()
    {
        if (CameraManager.Instance.currentCameraType == CameraManager.CameraType.Puzzle)
        {
            print("이미 퍼즐 카메라입니다.");
            return;
        }

        CameraManager.Instance.SetCameraTypePuzzle(puzzleCamera);
        print("퍼즐 카메라로 전환");
        CameraManager.Instance.currentPuzzleScript = puzzleScript;

    }



}
