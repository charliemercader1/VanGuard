using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class board : MonoBehaviour
{
    public Animator animator;
    public Transform boardpoint;
    public Transform boardpoint2;
    public float BoardSpeed = 2f;
    private bool isMoving = false;
    // Start is called before the first frame update
    void Start()
    {   
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, boardpoint.position, BoardSpeed * Time.deltaTime);
            if(Vector3.Distance(transform.position, boardpoint.position) < 0.01f)
            {
                animator.SetBool("IsUsing", false);
            }
            
        }

        if (!isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, boardpoint2.position, BoardSpeed * Time.deltaTime);
        }

    }

    public void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            animator.SetBool("IsUsing", true);
            isMoving = true;
            collision.gameObject.transform.SetParent(transform);
        }
    }

    public void OnCollisionExit(Collision collision)
    {
       if (collision.gameObject.CompareTag("Player"))
        {
            isMoving = false;
            collision.gameObject.transform.SetParent(null);
        } 
    }

}
