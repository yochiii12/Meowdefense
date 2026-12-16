using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Candy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private int _damage;
    [SerializeField] private float _lifetime = 2f;

    private Vector2 _moveDirection = Vector2.up;
    
    private void Start()
    {
        Destroy(gameObject, _lifetime);
    }

    public void LaunchCandy(Vector2 direction)
    {
         _moveDirection = direction.normalized;
    }

    private void Update()
    {
        transform.Translate(_moveDirection * (_speed * Time.deltaTime), Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();
            if (enemy == null)
            {
                enemy = collision.GetComponentInParent<EnemyController>();
            }

            if (enemy != null)
            {
                enemy.TakeDamage(_damage);
            }

            Destroy(gameObject);
        }
    }
}