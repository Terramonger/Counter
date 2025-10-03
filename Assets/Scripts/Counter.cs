using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private int _increment = 1;
    [SerializeField] private float _timeDelay = 0.5f;

    private int _value;
    private Coroutine _coroutine;
    private bool _isButtonPressed;

    public event Action<int> ValueChanged;

    private void OnEnable()
    {
        _inputHandler.ButtonPresed += OnButtonPressed;
    }

    private void OnDisable()
    {
        _inputHandler.ButtonPresed -= OnButtonPressed;
    }

    private void OnButtonPressed()
    {
        if (_isButtonPressed)
        {
            StopIncrease();
            _isButtonPressed = false;
        }
        else
        {
            StartIncrease();
            _isButtonPressed = true;
        }
    }

    private void StartIncrease()
    {
        StopIncrease();

        _coroutine = StartCoroutine(Increase());
    }

    private void StopIncrease()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);

            _coroutine = null;
        }
    }

    private IEnumerator Increase()
    {
        WaitForSeconds timeDelay = new WaitForSeconds(_timeDelay);

        bool enabled = true;

        while (enabled)
        {
            _value += _increment;
            ValueChanged?.Invoke(_value);

            yield return timeDelay;
        }
    }
}
