using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cube : InteractSystem
{
    public override void OnInteract()
    {
        transform.position = new Vector3(0, 15, 0);
    }
}
