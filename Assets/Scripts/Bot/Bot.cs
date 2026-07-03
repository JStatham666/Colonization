using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Collector))]
public class Bot : MonoBehaviour
{
    [SerializeField] private float _collectionDelay = 0.5f;

    private Base _currentBase;
    private Mover _mover;
    private Resource _ñurrentResource;
    private Vector3 _resourceDropPoint;

    private Action<Vector3> _onDestinationReached;

    public Collector Collector { get; private set; }
    public bool IsAssigned { get; private set; }

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        Collector = GetComponent<Collector>();
    }

    private void OnDisable()
    {
        if (_onDestinationReached != null)
            _mover.DestinationReached -= _onDestinationReached;
        _onDestinationReached = null;
    }

    public void SetBase(Base currentBase)
    {
        _currentBase = currentBase;
    }

    public void AssignTaskCollectResource(Resource resource, Transform dropPoint)
    {
        if (IsAssigned || resource == null || dropPoint == null)
            return;

        _ñurrentResource = resource;
        _resourceDropPoint = dropPoint.position;
        IsAssigned = true;

        SubscribeToDestination(OnReachedResource);
        _mover.MoveTo(resource.transform.position);
    }

    public void AssignTaskBuildNewBase(Vector3 newBasePosition)
    {
        IsAssigned = true;

        SubscribeToDestination(OnReachedNewBase);
        _mover.MoveTo(newBasePosition);
    }

    private Resource TakeResourceForBase()
    {
        IsAssigned = false;
        return Collector.Drop(_resourceDropPoint);
    }

    private void SubscribeToDestination(Action<Vector3> handler)
    {
        if (_onDestinationReached != null)
            _mover.DestinationReached -= _onDestinationReached;

        _onDestinationReached = handler;
        _mover.DestinationReached += handler;
    }

    private void UnsubscribeCurrent()
    {
        if (_onDestinationReached != null)
        {
            _mover.DestinationReached -= _onDestinationReached;
            _onDestinationReached = null;
        }
    }

    private void OnReachedResource(Vector3 position)
    {
        if (_ñurrentResource == null)
        {
            IsAssigned = false;
            UnsubscribeCurrent();
            return;
        }

        if (Collector.HaveResource == false)
        {
            StartCoroutine(CollectAndGoToBase());
        }
    }

    private IEnumerator CollectAndGoToBase()
    {
        UnsubscribeCurrent();

        yield return new WaitForSeconds(_collectionDelay);

        if (Collector.TryCollect(_ñurrentResource))
        {
            SubscribeToDestination(OnReachedDropPoint);
            _mover.MoveTo(_resourceDropPoint);
            _ñurrentResource = null;
        }
        else
        {
            IsAssigned = false;
        }
    }

    private void OnReachedDropPoint(Vector3 position)
    {
        UnsubscribeCurrent();

        Resource deliveredResource = TakeResourceForBase();

        if (deliveredResource != null && _currentBase != null)
        {
            _currentBase.OnBotDeliveredResource(this, deliveredResource);
        }
    }

    private void OnReachedNewBase(Vector3 position)
    {
        UnsubscribeCurrent();

        _currentBase?.CreateNewBase(position, this);

        IsAssigned = false;
    }
}