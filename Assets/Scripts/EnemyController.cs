using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public enum TargetType
    {
        Player,
        Waypoint
    }
    [Header("Target & Detection")]
    [SerializeField] private TargetType _targetType = TargetType.Player;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _detectionRange = 5f;
    [SerializeField] private Rigidbody2D _rb2D;
    [SerializeField] private Transform _target;
    [SerializeField] Vector2 _moveDirection;

    [Header("Enemy Life")]
    [SerializeField] private int _maxHealth = 5;
    [SerializeField] private int _currentHealth;
    [SerializeField] private EnemyHealthBar enemyHealthbar;

    [Header("Combat")]
    [SerializeField] private int _damageAmount = 1;
    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private bool _destroyOnHit = false;

    private float _attackTimer;
    private bool _isDead = false;
    private Collider2D _collider2D;

    public bool IsDead => _isDead;

    private void Awake()
    {
        if (_collider2D == null)
            _collider2D = GetComponent<Collider2D>();
        if (_rb2D == null)
            _rb2D = GetComponent<Rigidbody2D>();
        if (enemyHealthbar == null)
            enemyHealthbar = GetComponentInChildren<EnemyHealthBar>(true);
    }

    private void Start()
    {
        _currentHealth = _maxHealth;
        _isDead = false;
        if (enemyHealthbar != null)
        {
            enemyHealthbar.UpdateHealthBar(_maxHealth, _currentHealth);
        }
        if (_target == null)
        {
            string targetTag = _targetType == TargetType.Player ? "Player" : "Waypoint";
            GameObject foundTarget = GameObject.FindGameObjectWithTag(targetTag);
            if (foundTarget != null)
            {
                _target = foundTarget.transform;
            }
        }

        if (_target != null && _targetType == TargetType.Player && _playerController == null)
        {
            _playerController = _target.GetComponent<PlayerController>();
        }
    }

    private void Update()
    {
        if (_isDead)
        {
            _moveDirection = Vector2.zero;
            return;
        }

        if (_attackTimer > 0f)
        {
            _attackTimer -= Time.deltaTime;
        }

        if (_targetType == TargetType.Player && _playerController != null && _playerController.IsDead)
        {
            _moveDirection = Vector2.zero;
            return;
        }

        if (_target != null)
        {
            float distance = Vector2.Distance(transform.position, _target.position);
            if (distance <= _detectionRange)
            {
               Vector2 direction = ((Vector2)_target.position - (Vector2)transform.position).normalized;
                _moveDirection = direction;

                if (_rb2D != null)
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    _rb2D.rotation = angle;
                }
                return;

            }
        }

        _moveDirection = Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (_isDead)
        {
            _rb2D.linearVelocity = Vector2.zero;
            return;
        }
        if (_rb2D == null)
            return;
        _rb2D.linearVelocity = _moveDirection * _speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isDead)
            return;
        if (_attackTimer > 0f)
            return;
        if (_targetType == TargetType.Player && collision.collider.CompareTag("Player"))
        {
            PlayerController playerController = collision.collider.GetComponent<PlayerController>();
            if (playerController != null && !playerController.IsDead && !playerController.IsTakingDamage)
            {
                playerController.TakeDamage(_damageAmount, transform.position);
                _attackTimer = _attackCooldown;
                if (_destroyOnHit)
                {
                    Destroy(gameObject);
                }
            }
        }
        else if (_targetType == TargetType.Waypoint && collision.collider.CompareTag("Waypoint"))
        {
            _attackTimer = _attackCooldown;

            if (_destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (enemyHealthbar != null)
        {
            enemyHealthbar.UpdateHealthBar(_maxHealth, _currentHealth);
        }

        if (_isDead)
            return;
        _currentHealth = Mathf.Max(0, _currentHealth - damageAmount);
        if (_currentHealth <= 0)
        {
            _isDead = true;
            if (_rb2D != null)
            {
                _rb2D.linearVelocity = Vector2.zero;
            }
            if (_collider2D != null)
            {
                _collider2D.enabled = false;
            }
            Destroy(gameObject);
        }
    }
}
