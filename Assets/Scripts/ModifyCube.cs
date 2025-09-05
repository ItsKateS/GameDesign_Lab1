using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModifyCube : MonoBehaviour
{
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            _rb.isKinematic = true;
            _rb.mass = 1.0f;
            _rb.drag = 0;
            _rb.angularDrag = 0.05f;
            _rb.useGravity = false;
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            _rb.isKinematic = false;
            _rb.mass = 5.0f;
            _rb.drag = 0;
            _rb.angularDrag = 0.05f;
            _rb.useGravity = true;
        }
    }
}
