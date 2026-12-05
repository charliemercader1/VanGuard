using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class timer : MonoBehaviour
{
    public TextMeshProUGUI time;
    public int Timer;
    public float uh;

    void Update()
    {
        uh += Time.deltaTime;
        Timer = (int)uh;

        int minutes = Timer / 60;
        int seconds = Timer % 60;

        time.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}