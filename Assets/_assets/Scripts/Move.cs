using UnityEngine;

public class Move : FixUpdateAct
{
    [SerializeField] internal float MoveSpeed;

    public override void doUpdate(Character aChar)
    {
        CheckMove(
            getMoveDirection(aChar.inputs),
            aChar.charCtrler,
            aChar.animator);
    }
    protected virtual Vector3 getMoveDirection(IControlInput inputs)
    {
        return new Vector3(inputs.GetHorizontalAxis(), 0, inputs.GetVerticalAxis()).normalized;
    }
    protected virtual void CheckMove(Vector3 direction, CharacterController characterController, Animator animator)
    {
        Vector3 movingSpeed = direction * MoveSpeed;
        characterController.SimpleMove(movingSpeed);
        animator.SetFloat(AnimID.MovePara, movingSpeed.magnitude);
    }
}
