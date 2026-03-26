using UnityEngine;

public class Selectable : MonoBehaviour
{
    [Header("State Logic")]
    public bool building;
    public bool dragging;
    public bool hovering;
    public Outline outline;

    [Header("Drag Settings")]
    public float dragLerpSpeed = 15f;
    [HideInInspector] public Vector3 dragTargetPosition;
    private Vector3 dragAnchorOffset; // offset from object pivot to the grab point

    void Start()
    {
        outline = gameObject.GetComponent<Outline>();
    }

    void Update()
    {
        if (dragging)
        {
            // Lerp the object toward the cursor's drag target, offset by where we grabbed
            Vector3 targetPos = dragTargetPosition - dragAnchorOffset;
            transform.position = Vector3.Lerp(transform.position, targetPos, dragLerpSpeed * Time.deltaTime);
        }
    }

    public void Hover(bool on)
    {
        if (on)
        {
            if (outline != null)
            {
                outline.enabled = true;
            }
            hovering = true;

        }
        else
        {
            if (outline != null)
            {
                outline.enabled = false;
            }
            hovering = false;
        }
    }

    public void Drag(bool on, Vector3 grabPoint)
    {
        if (on)
        {
            dragging = true;
            // Store offset from object pivot to where the cursor grabbed
            dragAnchorOffset = grabPoint - transform.position;
            dragTargetPosition = grabPoint;
        }
        else
        {
            dragging = false;
        }
    }
}