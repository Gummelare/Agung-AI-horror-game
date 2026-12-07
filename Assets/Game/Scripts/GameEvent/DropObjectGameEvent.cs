using UnityEngine;

public class DropObjectGameEvent : GameEventBase
{
    [SerializeField]
    private Rigidbody _dropObjectPhysics;

    public override void Trigger()
    {
        if (_dropObjectPhysics != null)
        {
            _dropObjectPhysics.useGravity = true;
        }

        base.Trigger();
    }
}