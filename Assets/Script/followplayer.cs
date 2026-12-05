using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class followplayer : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -20);
    public float smoothSpeed = 3f;
    
    void LateUpdate()
    {
        if(target != null)
        {
            Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        }
    }
}
