using System.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private GameObject[] _enemyPrefabs;

    [Header("Wave Settings")]
    [SerializeField] private float _spawnInterval = 2f;

    private float _minX;
    private float _maxX;
    private float _minY;
    private float _maxY;
    private bool _hasBounds;
    private float _nextSpawnTimer;

    private void Start()
    {
        CalculateSpawnBounds();
    }

    private void Update()
    {
        if (!_hasBounds || _enemyPrefabs == null || _enemyPrefabs.Length == 0) return;

        int currentWave = GameManager.instance != null ? GameManager.instance.currentWave : 1;
        float adjustedInterval = Mathf.Clamp(_spawnInterval - (currentWave * 0.2f), 0.3f, 5f);

        _nextSpawnTimer += Time.deltaTime;
        if (_nextSpawnTimer >= adjustedInterval)
        {
            _nextSpawnTimer = 0f;
            SpawnEnemy(currentWave);
        }
    }

    private void CalculateSpawnBounds()
    {
        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            _hasBounds = false;
            return;
        }

        _maxX = _spawnPoints.Max(point => point.position.x);
        _minX = _spawnPoints.Min(point => point.position.x);
        _maxY = _spawnPoints.Max(point => point.position.y);
        _minY = _spawnPoints.Min(point => point.position.y);
        _hasBounds = true;
    }

    private void SpawnEnemy(int wave)
    {
        int enemyIndex = 0;

        if (wave < 3)
        {
            enemyIndex = 0;
        }
        else if (wave < 6)
        {
            int maxIndex = Mathf.Min(2, _enemyPrefabs.Length);
            enemyIndex = Random.Range(0, maxIndex);
        }
        else
        {
            enemyIndex = Random.Range(0, _enemyPrefabs.Length);
        }

        Vector2 randomPosition = new Vector2(
            Random.Range(_minX, _maxX),
            Random.Range(_minY, _maxY)
        );

        Instantiate(_enemyPrefabs[enemyIndex], randomPosition, Quaternion.identity);
    }

    private void OnDrawGizmosSelected()
    {
        if (_spawnPoints == null || _spawnPoints.Length == 0) return;

        float maxX = _spawnPoints.Max(point => point.position.x);
        float minX = _spawnPoints.Min(point => point.position.x);
        float maxY = _spawnPoints.Max(point => point.position.y);
        float minY = _spawnPoints.Min(point => point.position.y);

        Vector3 center = new Vector3((minX + maxX) * 0.5f, (minY + maxY) * 0.5f, 0f);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, size);
    }
}