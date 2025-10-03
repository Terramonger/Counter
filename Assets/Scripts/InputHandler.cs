using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private const int Button = 0;

    public event Action ButtonPresed;

    private void Update()
    {
        if (Input.GetMouseButtonDown(Button))
        {
            ButtonPresed?.Invoke();
        }
    }
}
