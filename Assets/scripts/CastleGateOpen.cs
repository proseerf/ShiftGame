using UnityEngine;

public class CastleGateOpen : MonoBehaviour
{
    public Transform button;
    public CameraFollow playerCamera;
    public float pressDistance = 1.5f;
    public Vector3 openRotation = new Vector3(-90f, 0f, 0f);
    public float openSpeed = 90f;

    private bool isOpen = false;
    private Quaternion targetRotation;

    void Start()
    {
        targetRotation = transform.localRotation;
    }

    void Update()
    {
        bool onBtn = PlayerIsOnButton();

        if (!isOpen && onBtn)
        {
            isOpen = true;
            targetRotation = Quaternion.Euler(openRotation);
        }

        // rotate door on hinge, over time
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime);
    }

    bool PlayerIsOnButton()
    {
        // use cameras target to determine player location 
        Transform player = playerCamera.target;

        if (player == null)
            return false;

        if (button == null)
            return false;

        return Vector3.Distance(player.position, button.position) <= pressDistance;
    }
}       
