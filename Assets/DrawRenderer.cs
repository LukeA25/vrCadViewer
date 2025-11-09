using System.Collections.Generic;
using UnityEngine;

public class DrawRenderer : MonoBehaviour
{
    public Material lineMaterial;
    public Material highlightMaterial;
    public Transform rayOrigin;
    public int isRight;
    public LayerMask interactableLayer;
    public MeshRenderer sphereMesh;

    private readonly OVRInput.RawButton[] triggers = new OVRInput.RawButton[]
    { OVRInput.RawButton.LIndexTrigger, OVRInput.RawButton.RIndexTrigger };

    private GameObject currentStroke;
    private LineRenderer line;
    private bool isDrawing = false;
    private bool prev = false;
    private Vector3 lastPoint;
    private List<Vector3> points = new();

    private GameObject hoveredObject;
    private Material originalMaterial;

    public float spacing = 0.005f;
    public float lineWidth = 0.01f;
    public Color lineColor = Color.green;

    void Update()
    {
        bool trigger = OVRInput.Get(triggers[isRight]);

        if (trigger && !prev && hoveredObject == null)
            StartDrawing();

        if (trigger && isDrawing)
            AddPoint();

        if (!trigger && prev)
            EndDrawing();

        prev = trigger;

        if (!isDrawing)
        {
            HandleHoverAndDelete(trigger);
        }
    }

    private void HandleHoverAndDelete(bool triggerDown)
    {
        Ray ray = new(rayOrigin.position, rayOrigin.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f, interactableLayer))
        {
            GameObject hitObj = hit.collider.gameObject;

            if (hitObj != hoveredObject && hitObj.TryGetComponent(out LineRenderer lr))
            {
                ClearHover();
                hoveredObject = hitObj;
                originalMaterial = lr.material;
                lr.material = highlightMaterial;
            }

            if (triggerDown && hoveredObject)
            {
                Destroy(hoveredObject);
                hoveredObject = null;
            }
        }
        else
        {
            ClearHover();
        }
    }

    private void ClearHover()
    {
        if (hoveredObject != null && hoveredObject.TryGetComponent(out LineRenderer lr))
        {
            lr.material = originalMaterial;
        }
        hoveredObject = null;
    }

    private void StartDrawing()
    {
        currentStroke = new GameObject("LineStroke");
        line = currentStroke.AddComponent<LineRenderer>();

        int layerIndex = Mathf.RoundToInt(Mathf.Log(interactableLayer.value, 2));
        currentStroke.layer = layerIndex;

        line.material = lineMaterial;
        line.startColor = lineColor;
        line.endColor = lineColor;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.numCapVertices = 4;
        line.numCornerVertices = 4;
        line.positionCount = 0;
        line.useWorldSpace = true;

        points.Clear();
        lastPoint = rayOrigin.position;
        AddPoint();
        isDrawing = true;
    }

    private void AddPoint()
    {
        Vector3 currentPos = rayOrigin.position;

        if (points.Count == 0 || Vector3.Distance(lastPoint, currentPos) > spacing)
        {
            points.Add(currentPos);
            line.positionCount = points.Count;
            line.SetPosition(points.Count - 1, currentPos);
            lastPoint = currentPos;
        }
    }

    private void EndDrawing()
    {
        isDrawing = false;

        if (currentStroke && line)
        {
            Mesh mesh = new Mesh();
            line.BakeMesh(mesh, true);
            var collider = currentStroke.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            collider.convex = true;
        }

        line = null;
        currentStroke = null;
        points.Clear();
    }
}