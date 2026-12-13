using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;
    [SerializeField] private Rigidbody2D _rb2D;
    [SerializeField] private Transform _target;
    [SerializeField] Vector2 _moveDirection; 

  private void Awake()
    {
        _rb2D = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (_target)
        {
            Vector3 _direction = (_target.position - transform.position).normalized;
            _moveDirection = _direction;

            float _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            _rb2D.rotation = _angle;
        }
    }

    private void FixedUpdate()
    {
        _rb2D.linearVelocity = _moveDirection * _speed;
    }
}
