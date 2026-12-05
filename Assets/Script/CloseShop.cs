using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseShop : MonoBehaviour
{
    public GameObject close;

    public void Close()
    {
        close.SetActive(false);
    }
}
