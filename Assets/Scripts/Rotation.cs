using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float rotationSpeed = 45f;
    //public Rigidbody rb;

    //private void Start()
    //{
    //    rb = GetComponent<Rigidbody>();
    //}

    //void FixedUpdate()
    //{
    //    if (rb != null)
    //    {
    //        Quaternion rotation = Quaternion.Euler(0, rotationSpeed * Time.fixedDeltaTime, 0);
    //        rb.MoveRotation(rb.rotation * rotation);
    //    }
    //}

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
}
