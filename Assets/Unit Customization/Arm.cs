using UnityEngine;

public class Arm : Piece
{
    public override void Awake()
    {
        base.Awake();
        pieceType = PieceType.Arm;
    }
}
