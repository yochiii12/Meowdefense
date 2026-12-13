using System.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Area and Prefabs")]
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private GameObject[] _enemyPrefabs;
    [SerializeField] private float _spawnInterval = 1f;

    private float _minX;
    private float _maxX;
    private float _minY;
    private float _maxY;
    private float _nextSpawnTimer;

    private void Start()
    {
        CalculateSpawnBounds();
    }

    private void Update()
    {
        if (_enemyPrefabs == null || _enemyPrefabs.Length == 0) return;

        _nextSpawnTimer += Time.deltaTime;
        if (_nextSpawnTimer >= _spawnInterval)
        {
            _nextSpawnTimer = 0f;
            SpawnEnemy();
        }
    }

    private void CalculateSpawnBounds()
    {
        if (_spawnPoints == null || _spawnPoints.Length == 0) return;

        _maxX = _spawnPoints.Max(point => point.position.x);
        _minX = _spawnPoints.Min(point => point.position.x);
        _maxY = _spawnPoints.Max(point => point.position.y);
        _minY = _spawnPoints.Min(point => point.position.y);
    }

    private void SpawnEnemy()
    {
        int enemyIndex = Random.Range(0, _enemyPrefabs.Length);
        Vector2 randomPosition = new Vector2(
            Random.Range(_minX, _maxX),
            Random.Range(_minY, _maxY)
        );

        Instantiate(_enemyPrefabs[enemyIndex], randomPosition, Quaternion.identity);
    }
}