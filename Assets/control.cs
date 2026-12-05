using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class control : MonoBehaviour
{
    public GameObject guide;
    public GameObject levels;

    private bool waitingForKey = false;

    public void play()
    {
        guide.SetActive(true);
        waitingForKey = true;
    }

    void Update()
    {
        if (waitingForKey && Input.anyKeyDown)
        {
            waitingForKey = false;
            SceneManager.LoadScene(1);
        }
    }

    public void level()
    {
        levels.SetActive(true);
    }

    public void x()
    {
        levels.SetActive(false);
    }
}