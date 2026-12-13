
using System.Collections;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class GhostAiController : MonoBehaviour
{
    [SerializeField]
    private BehaviorGraphAgent _behaviorGraphAgent;

    [SerializeField]
    private NavMeshAgent _navMeshAgent;

    [SerializeField]
    private PlayerCharacter _target;

    [SerializeField]
    private SightPerception _sightPerception;

    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public PlayerCharacter Target => _target;
    public SightPerception SightPerception => _sightPerception;

    public UnityEvent OnDespawn;

    private bool _hasHitPlayer;

    public void Despawn()
    {
        StartCoroutine(DespawnAfterEndOfFrame());
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
        if (_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.SetVariableValue("CanSeeTarget", false);
            _behaviorGraphAgent.enabled = false;
        }

        if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh == true)
        {
            _navMeshAgent.ResetPath();
            _navMeshAgent.enabled = false;
        }

        OnDespawn?.Invoke();

        yield return new WaitForEndOfFrame();

        gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckPlayerHit(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        CheckPlayerHit(other);
    }

    private void CheckPlayerHit(Collider other)
    {
        if (_hasHitPlayer == true)
        {
            return;
        }

        PlayerCharacter character = other.GetComponentInParent<PlayerCharacter>();

        if (character == null)
        {
            character = other.GetComponentInChildren<PlayerCharacter>();
        }

        if (character != null)
        {
            _hasHitPlayer = true;
            character.Death();
        }
    }
}
