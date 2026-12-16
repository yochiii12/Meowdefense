using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LifeBar : MonoBehaviour
{
    [SerializeField] public Image fillBarLife;
    [SerializeField] PlayerController playerController;
    [SerializeField] private float _maxHealth;

    private void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        _maxHealth = playerController.MaxHealth;
    }

    private void Update()
    {
        fillBarLife.fillAmount = playerController.CurrentHealth / _maxHealth;
    }
}
