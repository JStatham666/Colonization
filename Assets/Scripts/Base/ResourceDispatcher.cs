using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Scanner))]
public class ResourceDispatcher : MonoBehaviour
{
    private Scanner _scanner;

    private List<Resource> _freeResources = new();
    private HashSet<Resource> _assignedResources = new();

    private void Awake()
    {
        _scanner = GetComponent<Scanner>();
    }

    private void OnEnable()
    {
        _scanner.ResourceScanned += AddResources;
    }

    private void OnDisable()
    {
        _scanner.ResourceScanned -= AddResources;
    }

    public Resource GetClosestResource(Vector3 position)
    {
        if (_freeResources.Count == 0)
            return null;

        Resource closestResource = _freeResources
           .OrderBy(resource => (position - resource.transform.position).sqrMagnitude)
           .FirstOrDefault();

        if (closestResource != null)
        {
            _freeResources.Remove(closestResource);
            _assignedResources.Add(closestResource);
        }

        return closestResource;
    }

    public void RemoveResource(Resource resource)
    {
        _assignedResources.Remove(resource);
    }

    private void AddResources(List<Resource> detectedResources)
    {
        _freeResources.Clear();

        foreach (var resource in detectedResources)
        {
            if (_assignedResources.Contains(resource) == false)
                _freeResources.Add(resource);
        }
    }
}