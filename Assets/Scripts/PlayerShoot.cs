using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Aim")]
    [SerializeField] private float _rotationSpeed = 12f;

    [Header("Shoot")]
    [SerializeField] private Transform ShootController;
    [SerializeField] private GameObject candy;

    [Header("Golden Mechanic - Burst Fire")]
    [SerializeField] private int _burstCount = 3;
    [SerializeField] private float _timeBetweenBursts = 0.12f;
    [SerializeField] private float _restTime = 4f;
    [SerializeField, Range(0f, 359f)] private float _angleSpread = 20f;

    private bool _isShootingBurst = false;
    private float _currentCooldown;

    public float CurrentCooldown => _currentCooldown;
    public float MaxCooldown => _restTime;

    private void Start()
    {
       
        _currentCooldown = _restTime;
    }

    private void Update()
    {
        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWorldPosition - (Vector2)transform.position;

        ShootController.up = Vector2.MoveTowards(ShootController.up, direction, _rotationSpeed * Time.deltaTime);

       
        if (Input.GetButtonDown("Fire1"))
        {
            ShootSingle(ShootController.up);
        }

        if (Input.GetMouseButtonDown(1) && !_isShootingBurst && _currentCooldown >= _restTime)
        {
            StartCoroutine(ShootRoutine());
        }

        if (!_isShootingBurst && _currentCooldown < _restTime)
        {
            _currentCooldown = Mathf.Min(_currentCooldown + Time.deltaTime, _restTime);
        }
    }

    private void ShootSingle(Vector2 shootDirection)
    {
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        GameObject spawnedCandy = Instantiate(candy, ShootController.position, rotation);
        Candy candyScript = spawnedCandy.GetComponent<Candy>();

        if (candyScript != null)
        {
            candyScript.LaunchCandy(shootDirection.normalized);
        }
    }

    private IEnumerator ShootRoutine()
    {
        _isShootingBurst = true;
        _currentCooldown = 0f;

        float targetAngle = Mathf.Atan2(ShootController.up.y, ShootController.up.x) * Mathf.Rad2Deg;
        float startAngle = targetAngle;
        float currentAngle = startAngle;
        float angleStep = 0f;

        if (_angleSpread != 0f && _burstCount > 1)
        {
            angleStep = _angleSpread / (_burstCount - 1);
            float halfAngleSpread = _angleSpread / 2f;
            startAngle = targetAngle - halfAngleSpread;
            currentAngle = startAngle;
        }

        for (int i = 0; i < _burstCount; i++)
        {
            float angleToUse = (_angleSpread != 0f)
                ? currentAngle
                : Mathf.Atan2(ShootController.up.y, ShootController.up.x) * Mathf.Rad2Deg;

            Vector2 burstDir = new Vector2(
                Mathf.Cos(angleToUse * Mathf.Deg2Rad),
                Mathf.Sin(angleToUse * Mathf.Deg2Rad)
            );

            ShootSingle(burstDir);
            currentAngle += angleStep;

            yield return new WaitForSeconds(_timeBetweenBursts);
        }

        _isShootingBurst = false;
    }
}