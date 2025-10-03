using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CounterWiev : MonoBehaviour
{
    private const string ZeroNumber = "0";
    [SerializeField] private Counter _counter;
    [SerializeField] private TextMeshProUGUI _counterText;

    private void Start()
    {
        _counterText.text = ZeroNumber;
    }

    private void OnEnable()
    {
        _counter.ValueChanged += DisplayValue;
    }

    private void OnDisable()
    {
        _counter.ValueChanged -= DisplayValue;
    }

    private void DisplayValue(int value)
    {
        _counterText.text = "Count: " + value.ToString();
    }
}