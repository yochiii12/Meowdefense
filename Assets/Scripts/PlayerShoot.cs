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

    private void Update()
    {
        Vector2 mouseWordlPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWordlPosition - (Vector2)transform.position;

        ShootController.up = Vector2.MoveTowards(ShootController.up, direction, _rotationSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        GameObject spawnedCandy = Instantiate(candy, ShootController.position, ShootController.rotation);
        Candy candyScript = spawnedCandy.GetComponent<Candy>();

        if (candyScript != null)
        {
            candyScript.LaunchCandy(ShootController.up);
        }
    }
}
