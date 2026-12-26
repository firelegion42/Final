using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class AttackBehaviour : EnemyBehaviour
{

    [Inject]
    public void Construct(PlayerInput playerInput)
    {
        _player = playerInput.transform;
    }


    public override float Evaluate()
    {
        var distance = Vector3.Distance(transform.position, _player.position);
        var utility = _utilityCurve.Evaluate(1 - distance / _radius);
        if (utility > 0)
        {
            return Mathf.Clamp01(utility);
        }
        else
        {
            return 0.1f;
        }
    }

    public override void Execute()
    {
        throw new System.NotImplementedException();
    }

  
}
