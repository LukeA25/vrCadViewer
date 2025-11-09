using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EzySlice;

public class Slicer : MonoBehaviour
{
    public Transform plane;
    public int callInterval = 3;
    public OriginalPositionMapper mapper;
    public GameObject defaultParent;
    public GameObject anchor;

    [HideInInspector] public bool isEnabled = false;

    private List<GameObject> hullObjects = new();
    private Vector3 lastPosition = new();
    private Quaternion lastRotation = new();

    void Update()
    {
        if (isEnabled && Time.frameCount % callInterval == 0 && (lastPosition != plane.position || lastRotation != plane.rotation))
        {
            List<GameObject> tempObjects = hullObjects;
            hullObjects = Slice();
            lastPosition = plane.position;
            lastRotation = plane.rotation;
            DestroyAll(tempObjects);
        }
    }

    public void ToggleHoldPlane()
    {
        if (isEnabled)
        {
            if (anchor.transform.parent == defaultParent.transform)
            {
                anchor.transform.SetParent(null);
            }
            else
            {
                anchor.transform.SetParent(defaultParent.transform);
                anchor.transform.SetLocalPositionAndRotation(new Vector3(0, 0, 0.075f), Quaternion.Euler(0,270,0));
            }
        }
    }

    public void Enable()
    {
        if (hullObjects.Count == 0)
        {
            plane.gameObject.GetComponent<MeshRenderer>().enabled = true;

            hullObjects = Slice();
            lastPosition = plane.position;
            lastRotation = plane.rotation;
        }
        isEnabled = true;
    }

    public void Disable()
    {
        isEnabled = false;

        if (hullObjects.Count == 0)
        {
            plane.gameObject.GetComponent<MeshRenderer>().enabled = false;

            DestroyAll(hullObjects);
            hullObjects = new();
            foreach (GameObject obj in mapper.allObjects)
            {
                obj.GetComponent<MeshRenderer>().enabled = true;
            }

            anchor.transform.SetParent(defaultParent.transform);
            anchor.transform.SetLocalPositionAndRotation(new Vector3(0, 0, 0.075f), Quaternion.Euler(0, 270, 0));
        }
    }


private List<GameObject> Slice()
    {
        List<GameObject> tempHullObjects = new();

        foreach (GameObject obj in mapper.allObjects)
        {
            SlicedHull hull = obj.Slice(plane.position, plane.up);
            obj.GetComponent<MeshRenderer>().enabled = false;

            if (hull != null)
            {
                GameObject lower = hull.CreateLowerHull(obj);

                Vector3 localPosition = lower.transform.localPosition;
                Quaternion localRotation = lower.transform.localRotation;
                Vector3 localScale = lower.transform.localScale;

                // Position transformation
                Vector3 worldPosition = mapper.transform.position +
                                        mapper.transform.rotation * Vector3.Scale(localPosition, mapper.transform.localScale);

                // Rotation transformation
                Quaternion worldRotation = mapper.transform.rotation * localRotation;

                // Apply transformations to obj2
                lower.transform.position = worldPosition;
                lower.transform.rotation = worldRotation;
                lower.transform.localScale = Vector3.Scale(localScale, mapper.transform.localScale);

                tempHullObjects.Add(lower);
            }
            else
            {
                Vector3 planeNormal = plane.up;
                Vector3 pointOnPlane = plane.position;

                Vector3 objectPosition = obj.transform.position;

                float distanceToPlane = Vector3.Dot(planeNormal, objectPosition - pointOnPlane);

                if (distanceToPlane < 0)
                {
                    obj.GetComponent<MeshRenderer>().enabled = true;
                }
            }
        }

        return tempHullObjects;
    }

    private void DestroyAll(List<GameObject> objectsToDestroy)
    {
        foreach(GameObject hullObject in objectsToDestroy)
        {
            Destroy(hullObject);
        }
    }
}
