using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

public class OriginalPositionMapper : MonoBehaviour
{
    public Material OriginalPositionMaterial;
    public float minimumDistance = 0.1f;
    public float grenadeMagnitude = 0.2f;
    public LayerMask interactableLayer;
    public MenuController menuController;

    [HideInInspector] public List<GameObject> allObjects = new();

    private List<Vector3> allOriginalPositions = new();
    private List<GameObject> mappedObjects = new();
    private List<GameObject> copiedObjects = new();

    public static void CenterMeshPivot(GameObject targetObject)
    {
        MeshFilter meshFilter = targetObject.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.mesh == null)
        {
            Debug.LogError("MeshFilter or mesh not found on the object: " + targetObject.name);
            return;
        }

        Mesh mesh = meshFilter.mesh;
        Vector3[] vertices = mesh.vertices;

        Vector3 center = Vector3.zero;
        foreach (Vector3 vertex in vertices)
        {
            center += vertex;
        }
        center /= vertices.Length;

        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] -= center;
        }
        mesh.vertices = vertices;

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        targetObject.transform.position += targetObject.transform.TransformPoint(center) - targetObject.transform.position;
    }

    public void GrabObject(GameObject obj)
    {
        if (IsObjectInList(obj))
        {
            int index = mappedObjects.FindIndex(mappedObj => mappedObj.Equals(obj));
            copiedObjects[index].GetComponent<MeshRenderer>().enabled = true;
            return;
        }

        MeshRenderer originalMeshRenderer = obj.GetComponent<MeshRenderer>();
        if (originalMeshRenderer == null)
        {
            Debug.LogWarning("No MeshRenderer found on the object.");
            return;
        }

        MeshFilter originalMeshFilter = obj.GetComponent<MeshFilter>();
        if (originalMeshFilter == null)
        {
            Debug.LogWarning("No MeshFilter found on the object.");
            return;
        }

        GameObject newObject = new(obj.name + "Parent");

        MeshFilter newMeshFilter = newObject.AddComponent<MeshFilter>();
        newMeshFilter.mesh = originalMeshFilter.mesh;

        MeshRenderer newMeshRenderer = newObject.AddComponent<MeshRenderer>();
        newMeshRenderer.material = OriginalPositionMaterial;

        newObject.transform.SetPositionAndRotation(obj.transform.position, obj.transform.rotation);
        newObject.transform.localScale = obj.transform.lossyScale;

        mappedObjects.Add(obj);
        copiedObjects.Add(newObject);
    }

    private bool IsObjectInList(GameObject obj)
    {
        return mappedObjects.Exists(mappedObj => mappedObj.Equals(obj));
    }

    public void CheckForReset(GameObject obj)
    {
        if (!IsObjectInList(obj))
        {
            Debug.Log("Object isn't mapped.");
            return;
        }

        int index = mappedObjects.FindIndex(mappedObj => mappedObj.Equals(obj));

        copiedObjects[index].GetComponent<MeshRenderer>().enabled = false;
        mappedObjects[index].transform.parent = transform;

        if (Vector3.Distance(mappedObjects[index].transform.position, copiedObjects[index].transform.position) < minimumDistance)
        {
            ResetObject(index);
        }
        else
        {
            copiedObjects[index].GetComponent<MeshRenderer>().enabled = false;
            mappedObjects[index].transform.parent = transform;
        }
    }

    private void ResetObject(int index)
    {
        mappedObjects[index].transform.SetPositionAndRotation(copiedObjects[index].transform.position, copiedObjects[index].transform.rotation);
        mappedObjects.RemoveAt(index);

        GameObject copiedObj = copiedObjects[index];
        Destroy(copiedObj);

        copiedObjects.RemoveAt(index);
    }

    void Start()
    {
        MeshFilter[] modelParts = GetComponentsInChildren<MeshFilter>();

        for (int i = 0; i < modelParts.Length; i++)
        {
            int layerIndex = Mathf.RoundToInt(Mathf.Log(interactableLayer.value, 2));

            modelParts[i].gameObject.layer = layerIndex;
            modelParts[i].transform.parent = transform;

            CenterMeshPivot(modelParts[i].gameObject);

            // Add MeshCollider
            modelParts[i].gameObject.AddComponent<MeshCollider>();

            // Add Rigidbody
            Rigidbody newRigidbody = modelParts[i].gameObject.AddComponent<Rigidbody>();
            newRigidbody.useGravity = false;
            newRigidbody.isKinematic = true;

            // Add Grabbable and GrabInteractable
            Grabbable newGrabbable = modelParts[i].gameObject.AddComponent<Grabbable>();
            newGrabbable.InjectOptionalRigidbody(newRigidbody);
            GrabInteractable newInteractable = modelParts[i].gameObject.AddComponent<GrabInteractable>();
            newInteractable.InjectRigidbody(newRigidbody);
            newInteractable.InjectOptionalPointableElement(newGrabbable);
        }

        foreach (MeshFilter part in modelParts)
        {
            allOriginalPositions.Add(part.transform.position);
            allObjects.Add(part.gameObject);
        }
    }

    private void Update()
    {
        if (menuController.grenadeEnabled)
        {
            foreach (GameObject obj in mappedObjects)
            {
                int index = mappedObjects.FindIndex(mappedObj => mappedObj.Equals(obj));
                ResetObject(index);
            }

            if (OVRInput.Get(OVRInput.RawButton.RThumbstickUp) || OVRInput.Get(OVRInput.RawButton.LThumbstickUp))
            {
                foreach (GameObject obj in allObjects)
                {
                    Vector3 currentPos = obj.transform.position;
                    Vector3 direction = (currentPos - transform.position).normalized;
                    float originalMagnitude = (allOriginalPositions[allObjects.IndexOf(obj)] - transform.position).magnitude;
                    obj.transform.position = currentPos + originalMagnitude * grenadeMagnitude * direction;
                }
            }
            else if (OVRInput.Get(OVRInput.RawButton.RThumbstickDown) || OVRInput.Get(OVRInput.RawButton.LThumbstickDown))
            {
                foreach (GameObject obj in allObjects)
                {
                    Vector3 currentPos = obj.transform.position;
                    Vector3 direction = transform.position - currentPos;
                    float originalMagnitude = (allOriginalPositions[allObjects.IndexOf(obj)] - transform.position).magnitude;
                    Vector3 movement = originalMagnitude * grenadeMagnitude * direction.normalized;

                    if ((currentPos - allOriginalPositions[allObjects.IndexOf(obj)]).magnitude <= 0.1f)
                    {
                        obj.transform.position = allOriginalPositions[allObjects.IndexOf(obj)];
                    }
                    else
                    {
                        obj.transform.position = currentPos + movement;
                    }
                }
            }
        }
    }
}