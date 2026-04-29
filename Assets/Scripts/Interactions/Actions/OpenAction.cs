using MERoom.Data;
using UnityEngine;

namespace MERoom.Interactions
{
    [CreateAssetMenu(menuName = "Actions/OpenAction")]
    public class OpenAction : ActionSO
    {
        public string Target;

        public override void Execute(InteractableObject actor)
        {
            var TargetState = DataManager.Instance.GetObjectState(Target);
            var MoveRoom = actor.GetComponent<IMoveRoom>();

            if (MoveRoom != null)
            {
                MoveRoom.MoveRoom();
            }
        }
    }
}