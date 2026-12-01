
using System.Reflection.Metadata;
using UnityEngine;
using UnityEngine.Android;
using System.Collections.Generic;
using System;

public class PlayerController : MonoBehaviour
{
    [field: SerializeField]
    public Camera camera1 { get; private set; }

    [field: SerializeField]
    public Camera camera2 { get; private set; }

    [field: SerializeField]
    public Vector3 theatreLocation = new Vector3(0,0,0);
    public Transform theatreTeleportPoint;

    public Vector3 buttonLocation = new Vector3(0,0,0);

    public bool isCameraSwappable = false;
     [Header("Backstage Movement")]
    public float gravity = 9.81f;
     public float moveForce = 12f;
     public float jumpForce = 5f;
     public float maxSpeed = 5f;
     public float cooldownAmount = 2f;

     [Header("Theatre View Movement")]
     public float theatreMaxSpeed = 5f;
     public float theatreMoveForce = 12f;
     public float theatreRestitutionForce = 5f;
     public int copyLimit = 5;

    //hate this circular reference
    public GameObject blobObject;

    // Movement input supplied to SoftBodyBlob
    public Vector3 MovementInput;

    public bool JumpRequested { get;  set; }

    public bool CopyRequested { get;  set; }

    public bool RemoveCloneRequested { get;  set; }

    // 0 - No teleport requested
    // 1 - Go to Theatre Location
    // 2 - Go to Button Location
    public int TeleportRequested {get; set; }
    private bool inSubmissionRoom = false;

    public bool CloneRequested {get; set; }
    public bool ReformRequested { get;  set; }

    [Header("Ground Detection")]
    [SerializeField] public LayerMask groundLayer;
    [SerializeField] public float minGroundNormalY = 0.5f;



    [Header("TUTORIAL")]
    //if tutorial level, set to "1"
    //  Step guide:
    // 1 = tell how to move
    // 2 = tell how to shapeshift
    // 3 = tell how to reform
    // 4 = tell how to move in theatre
    // 5 = tell how to win
    // 6 = tell how to duplicate when in theatre
    public int tutorialStep = 0;

    public TutorialLogic tutorialLogic;


    private float cooldown = 0f;
    private Vector3 shapeOriginalScale;

    private Stack<GameObject> staticCopies = new Stack<GameObject>();

    void Start()
    {
        //user cam
        camera1.enabled = true;
        //theatre view cam
        camera2.enabled = false;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CameraSwap"))
        {
            isCameraSwappable = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CameraSwap"))
        {
            isCameraSwappable = false;
        }
    }

    public Vector3 GetOGScale()
    {
        return shapeOriginalScale;
    }

    public void CreateStaticCopy(GameObject argGameObject, Transform argTransform)
    {
        Collider collider = argGameObject.GetComponent<Collider>();
        collider.enabled = false;

        if(staticCopies.Count >= copyLimit)
        {
            return;
        }
        // Create a copy of the current GameObject
        GameObject copy = Instantiate(
            argGameObject,
            argTransform.position,
            argTransform.rotation
        );

        // Keep the same scale
        copy.transform.localScale = argTransform.lossyScale;

        // Remove everything except the mesh and renderer
        Component[] components = copy.GetComponents<Component>();

        foreach (Component component in components)
        {
            if (component is Transform ||
                component is MeshFilter ||
                component is MeshRenderer)
            {
                continue;
            }

            Destroy(component);
        }

        // Mark as static
        copy.isStatic = true;

        CloneRequested = false;

        staticCopies.Push(copy);
        collider.enabled = true;
    }

    public void DestroyStaticCopy()
    {
        if(staticCopies.Count > 0)
        {
            GameObject lastCopy = staticCopies.Pop();
            Destroy(lastCopy);
            RemoveCloneRequested = false;
        }
    }

    void Update()
    {
        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
        }
        // no update if paused
        if (PauseMenu.IsPaused)
        {
            MovementInput = Vector3.zero;
            return;
        }

        camera2.GetComponent<AudioSource>().volume = GameSettings.GetVolume();

        if(Input.GetKeyDown(KeyCode.X) && inSubmissionRoom)
        {
            CloneRequested = true;
            //returnToButton();
        }

        if(Input.GetKeyDown(KeyCode.C) && inSubmissionRoom)
        {
            RemoveCloneRequested = true;
        }

        if(Input.GetKeyDown(KeyCode.Tab) && isCameraSwappable)
        {
            if(camera1.enabled == true)
            {
                goToTheatreDisplay();
            }
            else
            {
                returnToButton();
            }
        }

        // Read movement input
        MovementInput = Vector3.zero;

        if (Input.GetKey(KeyCode.D))
            MovementInput.x += 1f;

        if (Input.GetKey(KeyCode.A))
            MovementInput.x -= 1f;

        if (Input.GetKey(KeyCode.W))
            MovementInput.z += 1f;

        if (Input.GetKey(KeyCode.S))
            MovementInput.z -= 1f;

        if (Input.GetKey(KeyCode.LeftControl))
            MovementInput.y -= 1f;

        MovementInput = Vector3.ClampMagnitude(MovementInput, 1f);
        
        // if using player cam (not in theatre view), move based on camera view not world view
        if (camera1 != null && camera1.enabled)
        {
            Vector3 camForward = camera1.transform.forward;
            Vector3 camRight = camera1.transform.right;

            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            MovementInput =
                camRight * MovementInput.x
                + camForward * MovementInput.z
                + Vector3.up * MovementInput.y;
        }

        // Request a jump once, rather than continuously
        if (Input.GetKeyDown(KeyCode.Space))
        {
            JumpRequested = true;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Debug.Log(cooldown);
            if (cooldown <= 0f)
            {
                cooldown = cooldownAmount;
                CopyRequested = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.R) && !inSubmissionRoom)
        {
            Debug.Log("r pressed");
            ReformRequested = true;
        }
    }
    public void ChangeViews()
    {
        SwapCamera();
        inSubmissionRoom = !inSubmissionRoom;
    }

    void SwapCamera()
    {
        camera1.enabled = !camera1.enabled;
        camera2.enabled = !camera2.enabled;
        if (camera2.enabled)
        {
            camera2.GetComponent<AudioSource>().spatialBlend = 0.5f;
        }
        else
        {
            camera2.GetComponent<AudioSource>().spatialBlend = 1f;
        }
        
    }

    void goToTheatreDisplay()
    {
        TeleportRequested = 1;
    }

    void returnToButton()
    {
        TeleportRequested = 2;
    }

    public void ShapeShift(
        GameObject currentObject,
        GameObject targetObject,
        bool destroyMode = true)
    {
        if (targetObject == null || currentObject == null)
            return;

        MeshFilter copiedMeshFilter =
            targetObject.GetComponent<MeshFilter>();

        Collider copiedCollider =
            targetObject.GetComponent<Collider>();

        SoftBodyBlob blob =
            blobObject.GetComponent<SoftBodyBlob>();

        if (copiedMeshFilter == null || blob == null)
            return;

        // Create temporary morph controller
        GameObject morphObject = new GameObject("MorphObject");

        MorphObject morph =
            morphObject.AddComponent<MorphObject>();

        // Calculate the morph
        morph.Begin(
            blobObject.transform,
            blob.positions,
            copiedMeshFilter.mesh,
            targetObject.transform
        );

        shapeOriginalScale = targetObject.transform.localScale;
        Debug.Log(shapeOriginalScale);

        // Animate the morph, then create the final object
        StartCoroutine(FinishShapeShift(
            currentObject,
            targetObject,
            copiedCollider,
            destroyMode,
            morph,
            blob
        ));
    }

    private System.Collections.IEnumerator FinishShapeShift(
        GameObject currentObject,
        GameObject targetObject,
        Collider copiedCollider,
        bool destroyMode,
        MorphObject morph,
        SoftBodyBlob blob)
    {
        // Animate the blob towards the target shape
        while (!morph.IsComplete)
        {
            Vector3[] morphedPositions =
                morph.Advance(Time.deltaTime);

            // Apply the new positions to the blob
            for (int i = 0; i < morphedPositions.Length; i++)
            {
                blob.positions[i] = morphedPositions[i];
            }

            yield return null;
        }

        // Apply final positions
        Vector3[] finalPositions = morph.CurrentPositions;

        for (int i = 0; i < finalPositions.Length; i++)
        {
            blob.positions[i] = finalPositions[i];
        }

        // Clean up the temporary morph controller
        Destroy(morph.gameObject);

        if (currentObject == null || targetObject == null)
            yield break;

        // Create final object
        GameObject newObject =
            new GameObject(targetObject.name + "_Copy");

        newObject.transform.position =
            currentObject.transform.position;

        newObject.transform.rotation =
            targetObject.transform.rotation;

        newObject.transform.localScale =
            targetObject.transform.localScale;

        // Add mesh components
        MeshFilter newMeshFilter =
            newObject.AddComponent<MeshFilter>();

        MeshRenderer newMeshRenderer =
            newObject.AddComponent<MeshRenderer>();

        newMeshFilter.sharedMesh =
            targetObject.GetComponent<MeshFilter>().sharedMesh;

        // give each objects submesh the blob material
        Material blobMaterial =
            currentObject.GetComponent<MeshRenderer>().sharedMaterial;

        int partCount = newMeshFilter.sharedMesh.subMeshCount;
        Material[] materials = new Material[partCount];

        for (int i = 0; i < partCount; i++)
        {
            materials[i] = blobMaterial;
        }
        newMeshRenderer.sharedMaterials = materials;

        // Add controls
        ShapeShiftedPlayer newControls =
            newObject.AddComponent<ShapeShiftedPlayer>();

        newControls.grounded = true;
        newControls.playerController = this;

        // Add Rigidbody
        Rigidbody rb =
            newObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = false;

        // Copy collider
        if (copiedCollider != null)
        {
            Collider newCollider =
                newObject.AddComponent(copiedCollider.GetType()) as Collider;

            newCollider.isTrigger = copiedCollider.isTrigger;
            newCollider.sharedMaterial = copiedCollider.sharedMaterial;

            patternMatchCollider(copiedCollider, newCollider);
        }

        // Update camera
        Camera.main.GetComponent<CameraFollow>().target =
            newObject.transform;

        //update eyes
        EyeTracking eyes = currentObject.GetComponent<EyeTracking>();
        eyes.enabled = false;

        EyeTracking newEyes = newObject.AddComponent<EyeTracking>();
        newEyes.enabled = false;

        newEyes.rightEye = eyes.rightEye;
        newEyes.leftEye = eyes.leftEye;

        newEyes.eyeAnchor = newObject.transform;

        newEyes.bodyCollider = newObject.GetComponent<Collider>();

        newEyes.eyeSpacing = eyes.eyeSpacing;
        newEyes.movementSpeed = eyes.movementSpeed;

        newEyes.enabled = true;

        newObject.transform.SetParent(currentObject.transform.parent);


        newObject.layer = 6;

        // Destroy original if requested
        if (destroyMode)
            Destroy(currentObject);
        else
            blob.HideBlob();
    }

    private void patternMatchCollider(Collider copiedCollider, Collider newCollider)
    {
        if (copiedCollider is BoxCollider originalBox &&
            newCollider is BoxCollider newBox)
        {
            newBox.center = originalBox.center;
            newBox.size = originalBox.size;
        }

        if (copiedCollider is SphereCollider originalSphere &&
            newCollider is SphereCollider newSphere)
        {
            newSphere.center = originalSphere.center;
            newSphere.radius = originalSphere.radius;
        }

        if (copiedCollider is CapsuleCollider originalCapsule &&
            newCollider is CapsuleCollider newCapsule)
        {
            newCapsule.center = originalCapsule.center;
            newCapsule.radius = originalCapsule.radius;
            newCapsule.height = originalCapsule.height;
            newCapsule.direction = originalCapsule.direction;
        }

        if (copiedCollider is MeshCollider originalMesh &&
            newCollider is MeshCollider newMesh)
        {
            newMesh.sharedMesh = originalMesh.sharedMesh;
            newMesh.convex = originalMesh.convex;
        }
    }
}
