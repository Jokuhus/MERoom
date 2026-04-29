using MERoom.Interactions;
using UnityEngine;

public class ToiletDoor : InteractableObject, IMoveRoom
{
    public void MoveRoom()
    {
        // TODO: 하드 코딩된 부분 수정 필요
        int roomindex = CameraManager.Instance.currentRoomIndex == 0 ? 1 : 0;
        // TODO: currentCameraIndex?
        int cameraindex = CameraManager.Instance.currentRoomIndex == 0 ? 0 : 1;

        CameraManager.Instance.SwitchRoom(roomindex, cameraindex);
        print("화장실 문을 통해 방 이동");
    }
}
