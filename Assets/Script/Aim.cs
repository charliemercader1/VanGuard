using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Aim : MonoBehaviour
{
    public Transform firepoint;
    public GameObject bulletPrefab;
    public Vector2 lookdirection;
    public float lookAngle;
    
    void Update()
    {
        lookdirection = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        lookAngle = Mathf.Atan2(lookdirection.y, lookdirection.x) * Mathf.Rad2Deg;

        firepoint.rotation = Quaternion.Euler(0, 0, lookAngle);
    }
}
