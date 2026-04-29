using UnityEngine;

namespace MERoom.Interactions
{
    [CreateAssetMenu(menuName = "Conditions/HasItemCondition")]
    public class HasItemCondition : ConditionSO
    {
        public string RequiredItem;

        public override bool Evaluate(InteractableObject actor)
        {
            return false;
        }
    }
}