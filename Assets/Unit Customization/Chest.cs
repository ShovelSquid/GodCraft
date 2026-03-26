using UnityEngine;

public class Chest : Piece
{
    public override void Awake()
    {
        base.Awake();
        pieceType = PieceType.Chest;
    }
}
