using UnityEngine;
using System.Collections.Generic;
using UnityEditor.PackageManager;

public class Port : MonoBehaviour
{
    public Piece parentPiece;
    public Piece connectedPiece;
    public List<Piece.PieceType> connectablePieces;
    public bool connected;
    [Range(0, 1)]
    public int receiver;        // 0 for input 1 for output

    public bool building;
    public bool dragging;
    public List<Port> highlightedPorts;


    public bool CanConnect(Port connector, out string error) {
        if (connected) {
            error = "Port is already connected";
            return false;
        }
        if (!connectablePieces.Contains(connector.parentPiece.pieceType)) {
            error = $"Cannot connect {connector.parentPiece.pieceType} to this port";
            return false;
        }
        error = null;
        return true;
    }

    public void Connect(Port connector, out string error) {
        if (!CanConnect(connector, out string err)) {
            if (err != null) {Debug.Log(err);}
        }
        connectedPiece = connector.parentPiece;
        connected = true;
        error = null;

        SnapToTransform(connector.transform);
    }

    private void SnapToTransform(Transform target)
    {
        // Move parentPiece so this port aligns with the connector's position/rotation

        // Rotation: rotate parentPiece so this port matches connector's rotation
        Quaternion rotDiff = target.rotation * Quaternion.Inverse(transform.rotation);
        parentPiece.transform.rotation = rotDiff * parentPiece.transform.rotation;

        // Position: shift parentPiece by the gap between this port and the connector
        Vector3 posDiff = target.position - transform.position;
        parentPiece.transform.position += posDiff;

        // Parent to root
        parentPiece.transform.SetParent(target);
    }

    public void Disconnect() {
        connectedPiece = null;
        connected = false;
    }

    [ContextMenu("Drop")]
    public void Drop()
    {
        dragging = false;
        Connect(highlightedPorts[0], out _);
        highlightedPorts.Clear();
    }

    void OnTriggerEnter(Collider other)
    {
        if (building && dragging)
        {
            if (other.transform.GetComponent<Port>() is Port p)
            {
                if (highlightedPorts.Contains(p))
                {
                    
                }
                else if (CanConnect(p, out _))
                {
                    highlightedPorts.Add(p);
                    Debug.Log("Can connect");
                }
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (building && dragging)
        {
            if (highlightedPorts.Count > 1)
            {
                SortPorts();
            }
        }
    }

void SortPorts()
{
    highlightedPorts.Sort((a, b) =>
    {
        float distA = Vector3.Distance(transform.position, a.transform.position);
        float distB = Vector3.Distance(transform.position, b.transform.position);
        return distA.CompareTo(distB);
    });
}
}
