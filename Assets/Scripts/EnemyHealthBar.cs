using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image enemyHealthbar;
    [SerializeField] private Vector3 _offset;

    public void UpdateHealthBar(float _maxenemyHealth, float _currentenemyHealth)
    {
        enemyHealthbar.fillAmount = _currentenemyHealth / _maxenemyHealth;
    }

    private void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
        if (transform.parent != null)
        {
            transform.position = transform.parent.position + _offset;
        }
    }
}
