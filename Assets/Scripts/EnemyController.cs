using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public enum TargetType
    {
        Player,
        Shelf,
        Random
    }

    [Header("Target & Detection")]
    [SerializeField] private TargetType _targetType = TargetType.Random;
    [SerializeField, Range(0f, 1f)] private float _chasePlayerChance = 0.3f;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _detectionRange = 15f;
    [SerializeField] private Rigidbody2D _rb2D;
    [SerializeField] private Transform _target;
    [SerializeField] private Vector2 _moveDirection;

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
    private TargetType _activeTargetType;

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

        AssignTarget();
    }

    private void AssignTarget()
    {
        if (_targetType == TargetType.Random)
        {
            _activeTargetType = (Random.value <= _chasePlayerChance) ? TargetType.Player : TargetType.Shelf;
        }
        else
        {
            _activeTargetType = _targetType;
        }

        if (_target == null)
        {
            string targetTag = _activeTargetType == TargetType.Player ? "Player" : "Shelf";
            GameObject foundTarget = GameObject.FindGameObjectWithTag(targetTag);

            if (foundTarget == null)
            {
                string fallbackTag = _activeTargetType == TargetType.Player ? "Shelf" : "Player";
                foundTarget = GameObject.FindGameObjectWithTag(fallbackTag);
                if (foundTarget != null)
                {
                    _activeTargetType = fallbackTag == "Player" ? TargetType.Player : TargetType.Shelf;
                }
            }

            if (foundTarget != null)
            {
                _target = foundTarget.transform;
            }
        }

        if (_target != null && _activeTargetType == TargetType.Player && _playerController == null)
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

        if (_activeTargetType == TargetType.Player && _playerController != null && _playerController.IsDead)
        {
            _moveDirection = Vector2.zero;
            return;
        }

        if (_target != null)
        {
            float distance = Vector2.Distance(transform.position, _target.position);
            if (_activeTargetType == TargetType.Shelf || distance <= _detectionRange)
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
            if (_rb2D != null)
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

        if (collision.collider.CompareTag("Player"))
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
        else if (collision.collider.CompareTag("Shelf"))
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
        if (_isDead)
            return;

        _currentHealth = Mathf.Max(0, _currentHealth - damageAmount);

        if (enemyHealthbar != null)
        {
            enemyHealthbar.UpdateHealthBar(_maxHealth, _currentHealth);
        }

        if (_currentHealth <= 0)
        {
            _isDead = true;

            if (GameManager.instance != null)
            {
                GameManager.instance.RegisterKill();
            }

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