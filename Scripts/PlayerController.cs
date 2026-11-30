using System;
using UnityEngine;
using UnityEngine.PlayerLoop;
using static Iinteractble;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public Camera playerCam;
    public float interactRange = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveY = Input.GetAxis("vertical");
            

            Vector3 movement = new Vector3(moveX, 0f, moveY) * speed * Time.deltaTime;
            
           
            transform.Translate(movement);

        }
        //Checks for key input.
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = playerCam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
            //Finds the camera and releases a raycast from the center of the camera
            if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
            {
                IInteractable interactableObj = hit.collider.GetComponent<IInteractable>();
                if (interactableObj != null)
                {
                    interactableObj.Interact();
                }
                //Sends out a raycast and if it hits a collider it checks of an object has the interface for the interact program and runs it.
            }

        }
    }

        

}
