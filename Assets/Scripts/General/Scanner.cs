using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scanner : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _scanRadius = 30f;

    private Collider[] _resourcesBuffer = new Collider[10];

    public List<Resource> Scan()
    {
        List<Resource> detectedResources = new List<Resource>();

        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, _scanRadius, _resourcesBuffer, _layerMask);

        for (int i = 0; i < hitCount; i++)
        {
            Collider collider = _resourcesBuffer[i];

            if (collider.TryGetComponent(out Resource resource))
                detectedResources.Add(resource);
        }

        return detectedResources;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _scanRadius);
    }
}