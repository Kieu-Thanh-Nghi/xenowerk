using UnityEngine;

public class Move : UpdateAct
{
    [SerializeField] internal float MoveSpeed;

    public override void doUpdate(Character aChar)
    {
        CheckMove(
            getMoveDirection(aChar.inputs),
            aChar.charCtrler);
    }
    protected virtual Vector3 getMoveDirection(IControlInput inputs)
    {
        return new Vector3(inputs.GetHorizontalAxis(), 0, inputs.GetVerticalAxis()).normalized;
    }
    protected virtual void CheckMove(Vector3 direction, CharacterController characterController)
    {
        characterController.SimpleMove(direction * MoveSpeed);
    }
}
