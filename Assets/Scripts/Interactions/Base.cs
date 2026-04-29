using UnityEngine;

namespace MERoom.Interactions
{
    public abstract class ActionSO : ScriptableObject
    {
        // 실행할 함수 (실행 대상을 구별하기 위해 InteractableObject를 인자로 받음)
        public abstract void Execute(InteractableObject actor);
    }

    public abstract class ConditionSO : ScriptableObject
    {
        // 조건 판단 함수 (판단의 근거가될 InteractableObject를 인자로 받음)
        public abstract bool Evaluate(InteractableObject actor);
    }
}
