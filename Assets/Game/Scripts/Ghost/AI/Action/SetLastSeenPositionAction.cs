using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Last Seen Position from AI", story: "Set [LastSeenPosition] from [AI]", category: "Action", id: "53f35a91f902bde9650b802b1d698b36")]
public partial class SetLastSeenPositionFromAiAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> LastSeenPosition;
    [SerializeReference] public BlackboardVariable<GhostAiController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null && AI.Value.SightPerception == null)
        {
            return Status.Failure;
        }

        LastSeenPosition.Value = AI.Value.SightPerception.LastSeePosition;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}