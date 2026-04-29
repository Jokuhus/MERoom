using MERoom.Data;
using UnityEngine;

namespace MERoom.Interactions
{
    [CreateAssetMenu(menuName = "Actions/MoveRoom")]
    public class MoveRoom : ActionSO
    {

        public override void Execute(InteractableObject actor)
        {
            var MoveRoom = actor.GetComponent<IMoveRoom>();

            if (MoveRoom != null)
            {
                MoveRoom.MoveRoom();
            }
        }
    }
}