using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Wait Until Reach Destination",
    story: "[Agent] Wait Until Reach Destination",
    category: "Action",
    id: "7dc9e5afc5b6fdd1bd40e26c84f98138"
)]
public partial class WaitUntilReachDestinationAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GhostAiController> Agent;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Agent.Value == null)
        {
            return Status.Failure;
        }

        NavMeshAgent agent = Agent.Value.NavMeshAgent;

        if (agent == null)
        {
            return Status.Failure;
        }

        if (agent.pathPending == true)
        {
            return Status.Running;
        }

        if (agent.remainingDistance > agent.stoppingDistance + 0.5f)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}