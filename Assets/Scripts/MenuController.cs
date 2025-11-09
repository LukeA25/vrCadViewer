using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

public class MenuController : MonoBehaviour
{
    public Transform headPosition;
    public List<GameObject> controllerAnchors = new();
    public GameObject ISDK;
    public bool grenadeEnabled = false;
    public Slicer slicer;

    public void SetPosition()
    {
        Vector3 forwardVector = headPosition.forward * 0.5f;
        Vector3 downVector = new(0f, -0.5f, 0f);
        Vector3 sideVector = Vector3.Cross(forwardVector, downVector);
        Vector3 newPosition = headPosition.position + forwardVector + downVector + sideVector;

        transform.position = newPosition;
        transform.forward = headPosition.forward;
    }

    public void ToggleEnabled()
    {
        Canvas UIcanvas = GetComponent<Canvas>();
        UIcanvas.enabled = !UIcanvas.enabled;

        ISDK.SetActive(!ISDK.activeInHierarchy);
    }

    public void ChangeMode(int action)
    {
        foreach (GameObject anchor in controllerAnchors)
        {
            anchor.GetComponent<RaycastGrab>().enabled = false;
            anchor.GetComponent<LaserRenderer>().enabled = false;
            anchor.GetComponent<LineRenderer>().enabled = false;
            grenadeEnabled = false;

            DrawRenderer renderer = anchor.GetComponent<DrawRenderer>();
            renderer.enabled = false;
            renderer.sphereMesh.enabled = false;
        }

        if (slicer.isEnabled)
        {
            slicer.Disable();
        }

        if (action == 0) // Laser
        {
            foreach (GameObject anchor in controllerAnchors)
            {
                anchor.GetComponent<LaserRenderer>().enabled = true;
            }
        }
        else if (action == 1) // Grab
        {
            foreach (GameObject anchor in controllerAnchors)
            {
                anchor.GetComponent<LineRenderer>().enabled = true;
                anchor.GetComponent<RaycastGrab>().enabled = true;
            }
        }
        else if (action == 2) // Slice
        {
            slicer.Enable();
        }
        else if (action == 3) // Explode
        {
            grenadeEnabled = true;
        }
        else if (action == 4) // Draw
        {
            foreach (GameObject anchor in controllerAnchors)
            {
                DrawRenderer renderer = anchor.GetComponent<DrawRenderer>();
                renderer.enabled = true;
                renderer.sphereMesh.enabled = true;
            }
        }


        ToggleEnabled();
    }
}