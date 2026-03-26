using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Cursor : MonoBehaviour
{
    public List<Selectable> over;
    public bool building;
    public bool dragging;
    public bool hovering;
    public Selectable hover;
    public Selectable dragTarget;

    private Vector3 dragWorldPoint;  // the point on the camera plane the cursor drives
    private float dragDepth;         // distance from camera at drag start


    void Update()
    {
        if (!dragging) {

            over = GetSelectablesUnderCursor();
            Selectable topmost = over.Count > 0 ? over[0] : null;
            if (topmost != hover) {
                if (hover != null) hover.Hover(false);
                if (topmost != null) topmost.Hover(true);
                hover = topmost;
            }
        }
        // Start drag on click
        if (Input.GetMouseButtonDown(0) && hover != null && !dragging)
        {
            StartDrag(hover);
        }

        // Update drag target position on camera plane
        if (dragging && dragTarget != null)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = dragDepth;
            dragWorldPoint = Camera.main.ScreenToWorldPoint(mousePos);
            dragTarget.dragTargetPosition = dragWorldPoint;
        }

        // End drag on release
        if (Input.GetMouseButtonUp(0) && dragging)
        {
            StopDrag();
        }

        foreach (Selectable s in over) Debug.Log(s.gameObject.name);
    }

    void StartDrag(Selectable target)
    {
        dragging = true;
        dragTarget = target;

        // Record depth (distance from camera to object) so we drag on the same plane
        dragDepth = Camera.main.WorldToScreenPoint(target.transform.position).z;

        // Record the offset between the hit point and the object's position
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = dragDepth;
        dragWorldPoint = Camera.main.ScreenToWorldPoint(mousePos);

        target.Drag(true, dragWorldPoint);
    }

    void StopDrag()
    {
        if (dragTarget != null)
        {
            dragTarget.Drag(false, Vector3.zero);
        }
        dragTarget = null;
        dragging = false;
    }

    List<Selectable> GetSelectablesUnderCursor()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Camera.main.nearClipPlane + 1000f;
        transform.position = Camera.main.ScreenToWorldPoint(mousePos);
        mousePos.z = Camera.main.nearClipPlane;
        Vector3 p = Camera.main.ScreenToWorldPoint(mousePos);
        Ray ray = new Ray(p, transform.position - p);
        Debug.DrawLine(ray.origin, ray.GetPoint(1000f), Color.white);
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity, LayerMask.GetMask("Selector"), QueryTriggerInteraction.Collide);

        List<Selectable> selectables = new List<Selectable>();
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<Selectable>() is Selectable s) {
                selectables.Add(s);
            }
        }
        return selectables;
    }
}