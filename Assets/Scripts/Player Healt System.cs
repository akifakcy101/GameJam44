using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealtSystem : MonoBehaviour
{
    [Header("Healt Values")]
    [SerializeField] private float MaxHealt;
    [SerializeField] private float currentHealt;

    [Header("UI Elements")]
    [SerializeField] private Slider healtBar;

    private Action<float> OnHealtChanged;

    private void OnEnable()
    {
        OnHealtChanged += ChangeHealt;
        OnHealtChanged += UpdateHealtBar;
    }

    private void OnDisable()
    {
        OnHealtChanged -= ChangeHealt;
        OnHealtChanged -= UpdateHealtBar;
    }


    private void Start()
    {
        currentHealt = MaxHealt;
        healtBar.maxValue = MaxHealt;
        healtBar.value = MaxHealt;
    }

    private void ChangeHealt(float changeAmount)
    {
        currentHealt += changeAmount;
    }

    private void UpdateHealtBar(float changeAmount)
    {
        healtBar.value = currentHealt;
    }

    private void Update()
    {
        currentHealt = Math.Clamp(currentHealt, 0, MaxHealt);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Bullet"))
        {
            OnHealtChanged?.Invoke(-10);
        }
        else if(other.CompareTag("Healt"))
        {
            OnHealtChanged?.Invoke(10);
        }
    }

}
