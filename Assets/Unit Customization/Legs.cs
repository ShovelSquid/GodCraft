using Unity.VisualScripting;
using UnityEngine;

public class Legs : Piece
{
    public float maxMoveSpeed;

    public override void Awake()
    {
        base.Awake();
        pieceType = PieceType.Legs;
    }
}
