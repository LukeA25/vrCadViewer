using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserRenderer : MonoBehaviour
{
    public LayerMask interactableLayer;
    public LineRenderer rayRenderer;
    public int isRight;
    public Transform rayOrigin;

    private readonly OVRInput.RawButton[] triggers = new OVRInput.RawButton[]
    { OVRInput.RawButton.LIndexTrigger, OVRInput.RawButton.RIndexTrigger };

    private void OnEnable()
    {
        rayRenderer.startColor = Color.red;
        rayRenderer.endColor = Color.red;
    }

    void Update()
    {
        if (OVRInput.Get(triggers[isRight]))
        {
            rayRenderer.enabled = true;

            Ray ray = new(rayOrigin.position, rayOrigin.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, 5, interactableLayer))
            {
                rayRenderer.SetPosition(0, rayOrigin.position);
                rayRenderer.SetPosition(1, hit.point);
            }
            else
            {
                rayRenderer.SetPosition(0, rayOrigin.position);
                rayRenderer.SetPosition(1, rayOrigin.position + rayOrigin.forward * 5);
            }
        }
        else
        {
            rayRenderer.enabled = false;
        }
    }
}
