using UnityEngine;

namespace MERoom.Items
{
    [CreateAssetMenu(menuName = "Items/ItemData")]
    public class ItemDataSO : ScriptableObject
    {
        public string GUID; // 고유 식별자
        public string DisplayName; // 인게임 표시 이름
        [TextArea] public string Description; // 아이템 설명
        public Sprite Icon; // 인벤토리 아이콘
        public GameObject Prefab; // 필드에 배치될 3D 모델
    }
}
