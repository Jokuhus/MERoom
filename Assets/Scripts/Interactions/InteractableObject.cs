using System;
using System.Collections.Generic;
using UnityEngine;

namespace MERoom.Interactions
{
    // 조건 (ConditionSO)과 결과 (ActionSO)의 한 세트
    [Serializable]
    public struct InteractionBundle
    {
        public string BundleName; // 인스펙터 식별용
        public List<ConditionSO> Conditions; // 조건: 모두 true 여야 통과
        public List<ActionSO> Actions; // 행동: 모든 조건이 충족될 시 실행될 행동들
    }

    public class InteractableObject : MonoBehaviour
    {
        public string GUID; // DataManager와 통신할 고유 ID

        // 위에서부터 차례대로 우선순위
        [SerializeField] private List<InteractionBundle> _interactions;

        // 레이캐스트가 이 오브젝트를 맞췄을 때 호출되는 진입점
        public void OnInteract()
        {
            foreach (var bundle in _interactions)
            {
                if (CheckConditions(bundle.Conditions))
                {
                    ExecuteActions(bundle.Actions);
                    return; // 가장 먼저 조건이 맞는 번들 하나만 실행하고 종료
                }
            }
        }

        // 조건 검사 함수
        private bool CheckConditions(List<ConditionSO> conditions)
        {
            if (conditions == null || conditions.Count == 0) return true; // 조건이 없으면 무조건 통과

            foreach (var condition in conditions)
            {
                // 하나라도 거짓이면 이 번들은 실행X
                if (!condition.Evaluate(this)) return false;
            }
            return true;
        }

        // 행도 실행 함수
        private void ExecuteActions(List<ActionSO> actions)
        {
            foreach (var action in actions)
            {
                action.Execute(this);
            }
        }
    }
}
