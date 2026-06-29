using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _stoppingDistance = 0.5f;

    private NavMeshAgent _agent;
    private bool _isMoving;

    public event Action<Vector3> DestinationReached;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.stoppingDistance = _stoppingDistance;
    }

    private void Update()
    {
        if (_isMoving && _agent.pathPending == false)
        {
            if (_agent.remainingDistance <= _stoppingDistance)
            {
                if (_agent.hasPath == false || _agent.velocity.sqrMagnitude == 0f)
                {
                    _isMoving = false;
                    DestinationReached?.Invoke(_agent.destination);
                }
            }
        }
    }

    public void MoveTo(Vector3 position)
    {
        _isMoving = true;
        _agent.SetDestination(position);
    }
}