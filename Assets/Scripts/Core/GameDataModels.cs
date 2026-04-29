using System;
using System.Collections.Generic;

namespace MERoom.Core
{
    // 아이템의 현재 상태
    [Serializable]
    public class ItemState
    {
        public string GUID;
        public bool IsAcquired;
        public bool IsUsed;
    }

    // 퍼즐이나 오브젝트의 상태
    [Serializable]
    public class ObjectState
    {
        public string GUID;
        public bool IsActive;
        public int IntState; // 비밀번호 입력값이나 스위치 단계등
    }

    // 전체 세이브 데이터
    [Serializable]
    public class GameData
    {
        public List<ItemState> ItemStates = new();
        public List<ObjectState> ObjectStates = new();
        public string CurrentScene;
        public string LastSaveTime;
    }
}
