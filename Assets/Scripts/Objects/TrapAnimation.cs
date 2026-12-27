using DG.Tweening;
using UnityEngine;

public class TrapAnimation : MonoBehaviour
{
    [SerializeField] private float _distance;

    [SerializeField] private float _travelTime;

    [SerializeField] private float _waitTime;

    [SerializeField] private float _rotationSpeed;

    private float _delay;
   

    private void Start()
    {
        _delay = (Random.Range(0, _waitTime));
        Debug.Log("delay is " + _delay + "sec");


        transform.DORotate(new Vector3(0f, 0f, 360f), 360f / _rotationSpeed, RotateMode.LocalAxisAdd).SetRelative().SetEase(Ease.Linear).SetLoops(-1).SetLink(gameObject);

        Sequence dotweenSequence = DOTween.Sequence();
        dotweenSequence.AppendInterval(_delay / 2f);
        dotweenSequence.Append(transform.DOMoveZ(_distance, _travelTime).SetRelative());
        dotweenSequence.AppendInterval(_delay / 2f);
        dotweenSequence.SetLoops(-1, LoopType.Yoyo);
    }
}
