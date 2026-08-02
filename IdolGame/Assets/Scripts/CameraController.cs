using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float speed = 2f;
    float vertical;
    float horizontal;
    
    void Start()
    {
        
    }

    void Update()
    {
        vertical = Input.GetAxis("Vertical");
        horizontal = Input.GetAxis("Horizontal");

        Vector3 dir = new Vector3(horizontal, vertical, 0);
        //Vector3 moveDirection = transform.TransformDirection(new Vector3(dir.x, dir.y, 0));
        
        transform.position += dir * speed * Time.deltaTime;
    }
}

