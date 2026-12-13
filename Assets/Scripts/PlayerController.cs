using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public float _moveSpeed = 5f;
    [SerializeField] private Rigidbody2D _rb2D;

    private Vector2 _movementInput;

    void Start()
    {
        _rb2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        _movementInput.x = Input.GetAxisRaw("Horizontal");
        _movementInput.y = Input.GetAxisRaw("Vertical");

        _movementInput = _movementInput.normalized;
    }

    private void FixedUpdate()
    {
        _rb2D.linearVelocity = _movementInput * _moveSpeed;
    }
}
