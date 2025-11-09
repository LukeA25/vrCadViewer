using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPosition : MonoBehaviour
{
    public Transform headPosition;
    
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
    }
}
