using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float _minX;
    [SerializeField] private float _maxX;
    [SerializeField] private float _minZ;
    [SerializeField] private float _maxZ;

    [SerializeField] private int _enemiesNumber;
    [SerializeField] private float _spawnInterval;

    [Inject] private System.Func<BehaviourManager> _createEnemy;

    private ObjectPool<BehaviourManager> _pool;

    private float _spawnTimer;

    private void Start()
    {
        _pool = new ObjectPool<BehaviourManager>(CreatePooledEnemy, ActivateEnemy, DeactivateEnemy);
    }

    private void DeactivateEnemy(BehaviourManager enemy)
    {
        enemy.gameObject.SetActive(false);
    }

    private void ActivateEnemy(BehaviourManager enemy)
    {
        enemy.gameObject.SetActive(true);
    }

    private void Update()
    {

        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer > 0f || _pool.CountActive >= _enemiesNumber)
        {
            return;
        }

        _spawnTimer = _spawnInterval;
        SummonEnemy();
    }

    private BehaviourManager CreatePooledEnemy()
    {
        BehaviourManager enemy = _createEnemy();
        enemy.gameObject.SetActive(false);
        return enemy;
    }

    public void ReleaseEnemy(BehaviourManager enemy)
    {
        _pool.Release(enemy);
    }

    private void SummonEnemy()
    {
        BehaviourManager enemy = _pool.Get();
        enemy.transform.position = GetRandomPosition();
    }

    private Vector3 GetRandomPosition()
    {
        var randomX = Random.Range(_minX, _maxX);
        var randomZ = Random.Range(_minZ, _maxZ);
        return new Vector3(randomX, 0f, randomZ);
    }
}
