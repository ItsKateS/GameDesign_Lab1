using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModifySphere : MonoBehaviour
{
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            _rb.mass = 150.0f;
            _rb.drag = 0;
            _rb.angularDrag = 0.05f;
            _rb.useGravity = false;
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            _rb.mass = 5.0f;
            _rb.drag = 0;
            _rb.angularDrag = 0.05f;
            _rb.useGravity = true;
        }
    }
}
