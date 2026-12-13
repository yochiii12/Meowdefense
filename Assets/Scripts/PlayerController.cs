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
    [SerializeField] private int _reboundForce = 5;
    private Vector2 _movementInput;
    private int _currentHealth;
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
        _movementInput.x = Input.GetAxisRaw("Horizontal");
        _movementInput.y = Input.GetAxisRaw("Vertical");

        _movementInput = _movementInput.normalized;
    }
    public void TakeDamage(int damageAmount, Vector2 damageSourcePosition)
    {
        if (!_isTakingDamage)
        {
            _isTakingDamage = true;
            Vector2 reboundDirection = new Vector2(transform.position.x - damageSourcePosition.x, transform.position.y - damageSourcePosition.y).normalized;
            _rb2D.AddForce(reboundDirection * _reboundForce, ForceMode2D.Impulse);
        }
    }

    public void DeactivateDamage()
    {
        _isTakingDamage = false;
    }

    private void FixedUpdate()
    {
        if (_rb2D == null)
            return;
        _rb2D.linearVelocity = _movementInput * _moveSpeed;
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)_movementInput);
    }
}