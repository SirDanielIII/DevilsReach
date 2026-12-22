using UnityEngine;
using UnityEngine.UI;

// A clipped-corner border drawn at the panel's actual size, without stretching the trim.
public sealed class BrassFrame : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var bounds = GetPixelAdjustedRect();
        void Layer(float inset, float shift, Color32 color)
        {
            float left = bounds.xMin + inset, right = bounds.xMax - inset;
            float top = bounds.yMax - inset + shift, bottom = bounds.yMin + inset + shift;
            float cut = Mathf.Min(22 - inset / 2, (top - bottom) * .24f);
            int first = mesh.currentVertCount;
            void Point(float x, float y) => mesh.AddVert(new Vector3(x, y, 0), color, Vector2.zero);
            Point(left + cut, top);
            Point(right - cut, top);
            Point(right, top - cut);
            Point(right, bottom + cut);
            Point(right - cut, bottom);
            Point(left + cut, bottom);
            Point(left, bottom + cut);
            Point(left, top - cut);
            for (int i = 1; i < 7; ++i)
                mesh.AddTriangle(first, first + i, first + i + 1);
        }
        Layer(0, -7, new Color32(28, 14, 19, 125));
        Layer(0, 0, new Color32(41, 19, 13, 255));
        Layer(4, 0, new Color32(120, 65, 35, 255));
        Layer(9, 0, new Color32(232, 164, 83, 255));
        Layer(12, 0, new Color32(57, 29, 22, 255));
    }
}
