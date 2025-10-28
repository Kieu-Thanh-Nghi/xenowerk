using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    internal IControlInput inputs = new ComputerControlInput();
    [SerializeField] internal CharacterController charCtrler;
    [SerializeField] internal Animator animator;
    [SerializeField] UpdateAct[] updateActs;
    [SerializeField] FixUpdateAct[] fixUpdateActs;

    private void OnValidate()
    {
        charCtrler = GetComponent<CharacterController>();
        updateActs = GetComponents<UpdateAct>();
        fixUpdateActs = GetComponents<FixUpdateAct>();
    }
    // Update is called once per frame
    void Update()
    {
        foreach(var anAct in updateActs)
        {
            anAct.doUpdate(this);
        }
    }

    private void FixedUpdate()
    {
        foreach (var anAct in fixUpdateActs)
        {
            anAct.doUpdate(this);
        }
    }
}

public abstract class UpdateAct : MonoBehaviour
{
    public abstract void doUpdate(Character aChar);
}
public abstract class FixUpdateAct : MonoBehaviour
{
    public abstract void doUpdate(Character aChar);
}

public interface IControlInput
{
    float GetHorizontalAxis();
    float GetVerticalAxis();
}

public class ComputerControlInput : IControlInput
{
    public float GetHorizontalAxis()
    {
        return Input.GetAxis(InputID.Horizontal);
    }

    public float GetVerticalAxis()
    {
        return Input.GetAxis(InputID.Vertical);
    }
}

public static class InputID
{
    public static string Horizontal = "Horizontal";
    public static string Vertical = "Vertical";
}
public static class AnimID
{
    internal static string MovePara = "speed";
}
