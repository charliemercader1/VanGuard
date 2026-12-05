using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heli : MonoBehaviour
{
    public float speed = 50f;
    public float slowdownDistance = 2f;
    public Transform pos1;
    public Transform pos2;
    public Transform pos3;
    public Transform spawn;
    public bool isPos1;
    public bool isPos2;
    public bool isPos3;
    public GameObject player;
    public GameObject helispawn;
    public GameObject gui;
    public followplayer camScript;
    public timer taym;

    public CanvasGroup blackScreen;
    public float fadeSpeed = 1f;

    private bool isFadingIn = false;
    private bool isFadingOut = false;
    private bool playerShown = false;

    void Start()
    {
        taym.enabled = false;
        gui.SetActive(false);
        if (camScript != null)
        {
            camScript.target = transform;
        }

        blackScreen.alpha = 0f;
    }

    void Update()
    {
        if (isPos1)
        {
            float distance1 = Vector3.Distance(transform.position, pos1.position);
            float currentSpeed1 = speed * Mathf.Clamp01(distance1 / slowdownDistance);
            transform.position = Vector3.MoveTowards(transform.position, pos1.position, currentSpeed1 * Time.deltaTime);

            if (distance1 < 0.01f)
            {
                isPos1 = false;
                Invoke("gotopos2", 0.2f);
            }
        }

        if (isPos2)
        {
            float distance2 = Vector3.Distance(transform.position, pos2.position);
            float currentSpeed2 = speed * Mathf.Clamp01(distance2 / slowdownDistance);
            transform.position = Vector3.MoveTowards(transform.position, pos2.position, currentSpeed2 * Time.deltaTime);

            if (distance2 < 0.01f)
            {
                isPos2 = false;
                isFadingIn = true; 
            }
        }

        if (isFadingIn)
        {
            blackScreen.alpha += fadeSpeed * Time.deltaTime;

            if (blackScreen.alpha >= 1f)
            {
                blackScreen.alpha = 1f;
                isFadingIn = false;

                if (!playerShown)
                {
                    player.SetActive(true);
                    if (camScript != null)
                        camScript.target = player.transform;
                    playerShown = true;
                    gui.SetActive(true);
                    
                }

                isFadingOut = true;
            }
        }

        if (isFadingOut)
        {
            blackScreen.alpha -= fadeSpeed * Time.deltaTime;

            if (blackScreen.alpha <= 0f)
            {
                blackScreen.alpha = 0f;
                isFadingOut = false;
                Invoke("gotopos3", 2f);
                taym.enabled = true;
            }
        }

        if (isPos3)
        {
            float distance3 = Vector3.Distance(transform.position, pos3.position);
            float currentSpeed3 = speed * Mathf.Clamp01(distance3 / slowdownDistance);
            transform.position = Vector3.MoveTowards(transform.position, pos3.position, currentSpeed3 * Time.deltaTime);

            if (distance3 < 0.01f)
            {
                Instantiate(helispawn, spawn.position, spawn.rotation);
                Destroy(gameObject);
            }
        }
    }

    void gotopos2()
    {
        isPos2 = true;
    }
    void gotopos3()
    {
        isPos3 = true;
    }
}