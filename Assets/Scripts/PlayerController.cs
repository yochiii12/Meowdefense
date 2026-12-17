using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [Header("Player Movement")]
    [SerializeField] public float _moveSpeed = 5f;
    [SerializeField] private Rigidbody2D _rb2D;

    [Header("Player Life")]
    [SerializeField] private int _maxHealth = 10;
    [SerializeField] private int _currentHealth;
    [SerializeField] private int _reboundForce = 5;
    [SerializeField] private float _reboundLockDuration = 0.15f;
    [SerializeField] private float _invulnerabilityDuration = 0.6f;
    private bool _isDead = false;
    public bool IsDead => _isDead;
    private float _reboundLockTimer = 0f;
    private Vector2 _movementInput;
    private bool _isTakingDamage = false;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsTakingDamage => _isTakingDamage;

    void Start()
    {
        if (_rb2D == null)
            _rb2D = GetComponent<Rigidbody2D>();

        _currentHealth = _maxHealth;
    }

    void Update()
    {
        if (_isDead)
        {
            _movementInput = Vector2.zero;
            return;
        }
        _movementInput.x = Input.GetAxisRaw("Horizontal");
        _movementInput.y = Input.GetAxisRaw("Vertical");

        _movementInput = _movementInput.normalized;
        if (_reboundLockTimer > 0f)
            _reboundLockTimer -= Time.deltaTime;
    }
    public void TakeDamage(int damageAmount, Vector2 damageSourcePosition)
    {
        if (_isTakingDamage || _reboundLockTimer > 0f || _isDead)
            return;
        _isTakingDamage = true;
        _reboundLockTimer = _reboundLockDuration;
        _currentHealth = Mathf.Max(0, _currentHealth - damageAmount);
        if (_currentHealth <= 0)
        {
            _isDead = true;
            if (_rb2D != null)
            {
                _rb2D.linearVelocity = Vector2.zero;
            }
            StopAllCoroutines();
            _isTakingDamage = false;

            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
            return;
        }
        Vector2 reboundDirection = new Vector2(transform.position.x - damageSourcePosition.x, transform.position.y - damageSourcePosition.y).normalized;
         if (_rb2D != null)
        {
            _rb2D.linearVelocity = Vector2.zero;
            _rb2D.AddForce(reboundDirection * _reboundForce, ForceMode2D.Impulse);
        }

         StartCoroutine(DamageRecoveryRoutine());
    }

    public void DeactivateDamage()
    {
        _isTakingDamage = false;
    }

    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(_invulnerabilityDuration);
        DeactivateDamage();
    }

    private void FixedUpdate()
    {
        if (_rb2D == null)
            return;

        if (_reboundLockTimer <= 0f)
        {
            _rb2D.linearVelocity = _movementInput * _moveSpeed;
        }
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)_movementInput);
    }
}