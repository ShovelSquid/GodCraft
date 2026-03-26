using System;
using Unity.Mathematics;
using UnityEngine;

public class SpecialOutline : Outline
{
    public AnimationCurve widthOnHover;
    private float hoverTime;
    private float width;

    void Start() {
        width = OutlineWidth;
    }

    public override void OnEnable()
    {
        base.OnEnable();
        hoverTime = 0;
    }


    public override void Update()
    {
        base.Update();
        hoverTime += Time.deltaTime;
        OutlineWidth = widthOnHover.Evaluate(hoverTime)*width;
        if (hoverTime > 1) {
            OutlineWidth = width*(math.cos(2*hoverTime)/2+1.3f);
        }
    }
}