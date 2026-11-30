using UnityEngine;
using static Iinteractble;


public class PlayerScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;
    private Rigidbody rb;
    private float rotationX = 0f;
    private float rotation;
    private float hInput;
    private float vInput;
    public Camera playerCam;
    public float interactRange = 10f;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        hInput = Input.GetAxis("Horizontal");
        vInput = Input.GetAxis("Vertical");

        rotationX -= mouseY;
        rotation = Mathf.Clamp(rotationX, -90f, 90f);
        transform.Rotate(Vector3.up * mouseX);
        cameraTransform.localRotation = Quaternion.Euler(rotation, 0f, 0f);



        //Checks for key input.
        if (Input.GetKeyDown(KeyCode.E))
        {


          
                // Create a ray from the center of the screen
                Ray ray = playerCam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));

                // Perform the raycast
                if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
                {
                    // TRY to get the IInteractable interface off the object we hit
                    IInteractable interactableObj = hit.collider.GetComponent<IInteractable>();

                    // If it's not null, it means the object HAS the interface!
                    if (interactableObj != null)
                    {
                        interactableObj.Interact(); // Execute the contract!
                    }
                }
            }

        
    }

    void FixedUpdate()
    {
        Vector3 localTarget = new Vector3(hInput, 0, vInput).normalized;

        Vector3 worldTarget = transform.TransformDirection(localTarget);
        Vector3 targetVelocity = worldTarget * moveSpeed;

        Vector3 velocityChange = targetVelocity - rb.linearVelocity;

        rb.AddForce(velocityChange, ForceMode.VelocityChange);

    }
}
