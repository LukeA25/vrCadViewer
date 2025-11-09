using UnityEngine;
using Oculus.Interaction;

public class RaycastGrab : MonoBehaviour
{
    public LayerMask interactableLayer;
    public LineRenderer rayRenderer;
    public float rayDistance = 10f;
    public float constantRayLength = 2f;
    public Transform rayOrigin;
    public int isRightHand;

    private GrabInteractable currentInteractable = null;
    private bool isHolding = false;
    private OriginalPositionMapper posMapper = null;
    private readonly OVRInput.RawButton[][] controls = new OVRInput.RawButton[][]
    {
        new OVRInput.RawButton[] { OVRInput.RawButton.LIndexTrigger, OVRInput.RawButton.RIndexTrigger },
        new OVRInput.RawButton[] { OVRInput.RawButton.LThumbstickUp, OVRInput.RawButton.RThumbstickUp },
        new OVRInput.RawButton[] { OVRInput.RawButton.LThumbstickDown, OVRInput.RawButton.RThumbstickDown },
        new OVRInput.RawButton[] { OVRInput.RawButton.LThumbstickLeft, OVRInput.RawButton.RThumbstickLeft },
        new OVRInput.RawButton[] { OVRInput.RawButton.LThumbstickRight, OVRInput.RawButton.RThumbstickRight }
    };

    private void OnEnable()
    {
        rayRenderer.startColor = Color.cyan;
        rayRenderer.endColor = Color.cyan;
    }

    public void OnTriggerDown()
    {
        if (isHolding) return;

        Ray ray = new(rayOrigin.position, rayOrigin.forward);
        
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayer))
        {
            GrabInteractable grabInteractable = hit.collider.GetComponent<GrabInteractable>();

            if (grabInteractable != null)
            {
                currentInteractable = grabInteractable;
                StartGrab();
            }
        }
    }

    public void OnTriggerUp()
    {
        if (isHolding)
        {
            ReleaseGrab();
        }
    }

    void StartGrab()
    {
        if (currentInteractable == null) return;

        isHolding = true;
        posMapper = currentInteractable.GetComponentInParent<OriginalPositionMapper>();
        posMapper.GrabObject(currentInteractable.gameObject);

        currentInteractable.transform.SetParent(rayOrigin);
    }

    void ReleaseGrab()
    {
        if (currentInteractable == null) return;

        isHolding = false;

        posMapper.CheckForReset(currentInteractable.gameObject);

        currentInteractable = null;
        posMapper = null;
    }

    void Update()
    {
        Ray ray = new(rayOrigin.position, rayOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayer))
        {
            rayRenderer.SetPosition(0, rayOrigin.position);

            if (!isHolding && OVRInput.Get(controls[0][isRightHand]))
            {
                OnTriggerDown();
            }
            else if (isHolding && !OVRInput.Get(controls[0][isRightHand]))
            {
                OnTriggerUp();
            }
            
            if (OVRInput.Get(controls[1][isRightHand]))
            {
                Vector3 currentDirectionVector = hit.point - rayOrigin.position;
                Vector3 newPosition = rayOrigin.position + (currentDirectionVector.normalized * (currentDirectionVector.magnitude + 0.015f));
                Vector3 newObjectPosition = currentInteractable.transform.position + (currentDirectionVector.normalized * 0.015f);
                rayRenderer.SetPosition(1, newPosition);
                if (isHolding)
                {
                    currentInteractable.transform.SetPositionAndRotation(newObjectPosition, currentInteractable.transform.rotation);
                }
            }
            else if (OVRInput.Get(controls[2][isRightHand]))
            {
                Vector3 currentDirectionVector = hit.point - rayOrigin.position;
                Vector3 newPosition = hit.point;
                Vector3 newObjectPosition = currentInteractable.transform.position;
                if ((newPosition - rayOrigin.position).magnitude > 0.015f)
                {
                    newPosition = rayOrigin.position + (currentDirectionVector.normalized * (currentDirectionVector.magnitude + 0.015f));
                    newObjectPosition = currentInteractable.transform.position - (currentDirectionVector.normalized * 0.015f);
                }
                rayRenderer.SetPosition(1, newPosition);
                if (isHolding)
                {
                    currentInteractable.transform.SetPositionAndRotation(newObjectPosition, currentInteractable.transform.rotation);
                }
            }
            else
            {
                rayRenderer.SetPosition(1, hit.point);
            }
        }
        else if (!isHolding)
        {
            rayRenderer.SetPosition(0, rayOrigin.position);
            rayRenderer.SetPosition(1, rayOrigin.position + rayOrigin.forward * rayDistance);
        }
    }
}