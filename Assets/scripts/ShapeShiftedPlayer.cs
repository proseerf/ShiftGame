using System.Reflection.Metadata;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class ShapeShiftedPlayer : MonoBehaviour
{
    public bool grounded;
    public bool copyable;

    private HashSet<Collider> groundContacts = new HashSet<Collider>();
    private HashSet<Collider> copyableContacts = new HashSet<Collider>();

    public GameObject selectedObject;
    private bool inTheatre = false;

    [Header("controller")]
    [SerializeField] public PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        if(!inTheatre)
        {
            //Backstage Movement

            Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 acceleration; 

            if(flatVelocity.magnitude >= playerController.maxSpeed)
            {
                acceleration =
                    Vector3.down * playerController.gravity;
            }

            else
            {
                acceleration =
                    Vector3.down * playerController.gravity +
                    playerController.MovementInput * playerController.moveForce;
            }


            // Movement and gravity
            rb.AddForce(acceleration, ForceMode.Acceleration);

            //Debug.Log(flatVelocity.magnitude);

            // Jump
            if (playerController.JumpRequested)
            {
                if (grounded)
                {
                    Vector3 jump = Vector3.up * playerController.jumpForce;

                    rb.AddForce(jump, ForceMode.VelocityChange);
                }

                playerController.JumpRequested = false;
            }
        }
        else
        {
            //Theatre movement
            Vector3 inputRotation = new Vector3(-90f, 180f, 0f);
            Vector3 spaceMovement = Quaternion.Euler(inputRotation) * playerController.MovementInput;

            Vector3 planarVelocity = new Vector3(rb.linearVelocity.x,  rb.linearVelocity.y, 0f);
            Vector3 acceleration = new Vector3(0f,0f,0f); 

            if(planarVelocity.magnitude <= playerController.theatreMaxSpeed)
            {
                acceleration = spaceMovement * playerController.theatreMoveForce;
            }

            // Try to slow movement
            Vector3 restitutionForce = planarVelocity *  playerController.theatreRestitutionForce;
            acceleration -= restitutionForce;

            rb.AddForce(acceleration, ForceMode.Acceleration);

            //Theatre Rotation

            float yaw = 0f;
            float pitch = 0f;

            float rotationSensitivity = 5f;

            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * rotationSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * rotationSensitivity;
            }

            transform.Rotate(new Vector3(pitch, -yaw, 0f), Space.World);

            //Theatre Resized
            float scroll = Input.mouseScrollDelta.y;
            if(scroll != 0)
            {
                float scaleSensitivity = 0.02f;
                float scaleDelta = 1 + (scroll * scaleSensitivity);
                transform.localScale = new Vector3(transform.localScale.x * scaleDelta, 
                                                    transform.localScale.y * scaleDelta, 
                                                    transform.localScale.z * scaleDelta);
            }

        }
        
        if(playerController.CloneRequested)
        {
            playerController.CreateStaticCopy(gameObject, transform);
        }

        if(playerController.RemoveCloneRequested)
        {
            playerController.DestroyStaticCopy();
        }

        if(playerController.TeleportRequested != 0)
        {
            if(playerController.TeleportRequested == 1)
            {
                playerController.buttonLocation = transform.position;

                // account for object's with pivot away from centre
                Collider col = GetComponent<Collider>();
                Vector3 pivotToCentre = col.bounds.center - transform.position;

                Vector3 target = playerController.theatreLocation;
                if (playerController.theatreTeleportPoint != null)
                {
                    target = playerController.theatreTeleportPoint.position;
                }

                transform.position = target - pivotToCentre;

                // remove momentum
                Rigidbody body = GetComponent<Rigidbody>();
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                if(playerController.tutorialLogic != null)
                {
                    playerController.tutorialLogic.howToNavigateTheatre();
                }
                
                
            }
            if(playerController.TeleportRequested == 2)
            {
                transform.position = playerController.buttonLocation;
                transform.localScale = playerController.GetOGScale();
            }
            playerController.TeleportRequested = 0;
            playerController.ChangeViews();
        }

        // Copy
        if (playerController.CopyRequested)
        {
            playerController.CopyRequested = false;
            if(copyable)
            {
                reform(rb);
                playerController.blobObject.GetComponent<SoftBodyBlob>().Copy(selectedObject);
                //playerController.CopyRequested = false;
                //playerController.ShapeShift(gameObject,selectedObject);
            }
        }

        // Reform
        if (playerController.ReformRequested)
        {
            reform(rb);
        }
        
    }

    void reform(Rigidbody rb)
    {
            // Save the current Rigidbody velocity BEFORE destroying the object
            //Vector3 currentVelocity = rb.linearVelocity;

            // Position the blob where the shapeshifted object is
            playerController.blobObject.transform.position = transform.position;

            // Transfer velocity to the blob
            SoftBodyBlob blob =
                playerController.blobObject.GetComponent<SoftBodyBlob>();

            // Debug.Log("setting velocity: " + rb.linearVelocity);
            // blob.SetVelocity(rb.linearVelocity);

            // Switch camera target
            Camera.main.GetComponent<CameraFollow>().target =
                playerController.blobObject.transform;

            // Destroy shapeshifted object
            Destroy(gameObject);

            blob.selectedObject = selectedObject;

            // Show blob
            blob.ShowBlob();

            playerController.ReformRequested = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        Collider other = collision.collider;

        UpdateGroundContact(collision);

        if (other.CompareTag("copyable"))
        {
            copyableContacts.Add(other);
            UpdateSelectedObject();
        }
    }

    void OnCollisionStay(Collision collision)
    {
        // Keep grounded state updated while touching a surface.
        UpdateGroundContact(collision);
    }

    void OnCollisionExit(Collision collision)
    {
        Collider other = collision.collider;

        groundContacts.Remove(other);
        grounded = groundContacts.Count > 0;

        if (other.CompareTag("copyable"))
        {
            copyableContacts.Remove(other);
            UpdateSelectedObject();
        }
    }

    void UpdateGroundContact(Collision collision)
    {
        Collider other = collision.collider;

        // Only consider objects on the Ground layer.
        if ((playerController.groundLayer.value & (1 << other.gameObject.layer)) == 0)
        {
            groundContacts.Remove(other);
            grounded = groundContacts.Count > 0;
            return;
        }

        bool validGroundContact = false;

        // Check all contact points for an upward-facing surface.
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) >= playerController.minGroundNormalY)
            {
                validGroundContact = true;
                break;
            }
        }

        if (validGroundContact)
        {
            groundContacts.Add(other);
        }
        else
        {
            groundContacts.Remove(other);
        }

        grounded = groundContacts.Count > 0;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CameraSwap"))
        {
            playerController.isCameraSwappable = true;
            if(other.name == "CameraSwapTriggerRoom")
            {
                setTheatreMode(true);
            }
            if (other.name == "CameraSwapTrigger" && playerController.tutorialLogic != null)
            {
                playerController.tutorialLogic.setOnRug(true);
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CameraSwap"))
        {
            playerController.isCameraSwappable = false;
            if(other.name == "CameraSwapTriggerRoom")
            {
                setTheatreMode(false);
            }
            if (other.name == "CameraSwapTrigger" && playerController.tutorialLogic != null)
            {
                playerController.tutorialLogic.setOnRug(false);
            }
        }
    }

    void UpdateSelectedObject()
    {
        copyableContacts.RemoveWhere(c => c == null);

        copyable = copyableContacts.Count > 0;

        if (copyable)
        {
            selectedObject = null;

            foreach (Collider col in copyableContacts)
            {
                selectedObject = col.gameObject;
                break;
            }
        }
        else
        {
            selectedObject = null;
        }
    }

    private void setTheatreMode(bool onOff)
    {
        inTheatre = onOff;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.freezeRotation = onOff;
    }

    void returnToBlob()
    {
        
    }
}
