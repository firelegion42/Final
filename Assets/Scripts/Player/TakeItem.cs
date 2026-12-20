using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

public class TakeItem : MonoBehaviour, IInteractable
{
    private InventoryManager _inventoryManager;

    public InventoryManager Inventory => _inventoryManager;


    [SerializeField] private UnityEvent EnteredItemZone;

     [SerializeField]  private UnityEvent ExitedItemZone;

    private readonly List<Collider> _objectsNear = new List<Collider>();


    [Inject]
    public void Construct(InventoryManager inventoryManager)
    {
        _inventoryManager = inventoryManager;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ITakeable takeable))
        {
            _objectsNear.Add(other);
            RefreshHint();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _objectsNear.Remove(other);
        RefreshHint();
    }

   public void Interact()
    {
        Collider closestTarget = FindClosestTarget();

        if(closestTarget == null)
        {
            return;
        }

        closestTarget.GetComponent<ITakeable>().Interact(this);
        _objectsNear.Remove(closestTarget);
        RefreshHint();
    }

    private void RefreshHint()
    {
        if(_objectsNear.Count > 0)
        {
            EnteredItemZone.Invoke();
        }

        else
        {
            ExitedItemZone.Invoke();
        }
    }

    private Collider FindClosestTarget()
    {
        Collider bestTarget = null;
        
        float closestDistance = float.MaxValue;

        for (int i = 0; i < _objectsNear.Count; i++)
        {
            if (_objectsNear[i] == null)
            {
                continue;
            }

            float distance = (_objectsNear[i].transform.position - transform.position).sqrMagnitude;

            if(distance < closestDistance)
            {
                closestDistance = distance;
                bestTarget = _objectsNear[i];
            }
        }

        return bestTarget;
    }
}

