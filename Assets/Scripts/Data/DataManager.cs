using System.Collections.Generic;
using MERoom.Core;
using MERoom.Internal.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using MERoom.Items;

namespace MERoom.Data
{
    public class DataManager : Singleton<DataManager>
    {
        private Dictionary<string, ItemDataSO> _itemDatabase = new(); // 모든 아이템 SO
        public GameData CurrentGameData; // 모든 아이템 상태 정보
        public bool IsDatabaseReady { get; private set; } = false;

        private async void Start()
        {
            await InitializeDatabaseAsync();
        }

        private async Task InitializeDatabaseAsync()
        {
            // "ItemData" 라벨이 붙은 모든 itemDataSO를 비동기로 로드
            AsyncOperationHandle<IList<ItemDataSO>> handle = Addressables.LoadAssetsAsync<ItemDataSO>("ItemData", null);

            await handle.Task; // 로딩이 완료될 때까지 대기

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                foreach (var asset in handle.Result)
                {
                    if (!_itemDatabase.ContainsKey(asset.GUID))
                    {
                        _itemDatabase.Add(asset.GUID, asset);
                    }
                }

                IsDatabaseReady = true;
            }
        }

        // 현재 아이템과 오브젝트 상태 정보를 저장하는 객체를 반환
        public ItemState GetItemState(string guid) => CurrentGameData.ItemStates.FirstOrDefault(s => s.GUID == guid);
        public ObjectState GetObjectState(string guid) => CurrentGameData.ObjectStates.FirstOrDefault(s => s.GUID == guid);

        public ItemDataSO GetItemData(string guid)
        {
            if (_itemDatabase.TryGetValue(guid, out var data)) return data;
            return null;
        }

        public void SaveGame()
        {
            string json = JsonUtility.ToJson(CurrentGameData, true);
            File.WriteAllText(GetSavePath(), json);
        }

        public void LoadGame()
        {
            string savePath = GetSavePath();
            string json = "";

            // 기존 세이브 파일 존재 확인
            if (File.Exists(savePath))
            {
                json = File.ReadAllText(savePath);
            }
            else
            {
                // 세이브 파일이 없을 경우 초기 설정 파일을 읽음
                string initPath = Path.Combine(Application.streamingAssetsPath, "initial_data.json");

                if (File.Exists(initPath))
                {
                    json = File.ReadAllText(initPath);
                    File.WriteAllText(savePath, json);
                }
                else
                {
                    Debug.LogError("초기 데이터파일(initial_data.json)이 StreamingAssets에 없습니다.");
                }
            }

            try
            {
                CurrentGameData = JsonUtility.FromJson<GameData>(json);

            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load game data: {e.Message}");
                // 예외 발생 시 새 게임 데이터로 초기화
                CurrentGameData = new GameData();
                // TODO 혹은 로딩 실패 메세지 출력후 게임 종료
            }
        }

        private string GetSavePath() => System.IO.Path.Combine(Application.persistentDataPath, "save.json");

        protected override void OnSceneLoad(Scene scene, LoadSceneMode mode)
        {
        }
    }
}
