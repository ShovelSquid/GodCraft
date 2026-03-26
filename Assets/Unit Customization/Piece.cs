using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class Piece : Selectable
{
    [Header("Piece Properties")]
    public float mass;
    public float strength;      // how much weight can be lifted
    public List<Port> ports;
    public enum PieceType {
        Legs,
        Chest,
        Arm,
        Head
    }
    public PieceType pieceType;


    public virtual void Awake()
    {
        
    }

    void OnTriggerEnter(Collider area)
    {
        if (building)
        {
            if (area.tag == "Selector")
            {
                
            }
        }

    }
}
