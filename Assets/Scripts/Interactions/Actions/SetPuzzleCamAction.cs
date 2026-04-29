using UnityEngine;

namespace MERoom.Interactions
{
    [CreateAssetMenu(menuName = "Actions/SetPuzzleCamAction")]
    public class SetPuzzleCamAction : ActionSO
    {
        public override void Execute(InteractableObject actor)
        {
            var puzzleCam = actor.GetComponent<ISetPuzzleCam>();
            puzzleCam.SetPuzzleCam();
        }
    }
}