using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractSystem : MonoBehaviour
{
    public InputActionReference interactAction;
    public bool isInteractable;

    public virtual void OnInteract(){}
    
    public void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Interactable"))
        {
            InteractSystem interactable = other.GetComponent<InteractSystem>();
            if(interactAction.action.WasPressedThisFrame() && interactable != null)
            {
                interactable.OnInteract();
            }
        }
    }
    
    public void OnEnable()
    {
        if(interactAction != null)
        {
            interactAction.action.Enable();
        }
    }
    public void OnDisable()
    {
        if(interactAction != null)
        {
            interactAction.action.Disable();
        }
    }

}
