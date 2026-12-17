using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CooldownBar : MonoBehaviour
{
    [SerializeField] private PlayerShoot _playerShoot;
    [SerializeField] private Image _burstBarImage;

    private void Update()
    {
        if (_playerShoot != null && _burstBarImage != null)
        {
            _burstBarImage.fillAmount = _playerShoot.CurrentCooldown / _playerShoot.MaxCooldown;
        }
    }
}
