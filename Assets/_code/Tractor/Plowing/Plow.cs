using System.Collections.Generic;
using UnityEngine;

namespace Tractor
{
    public class Plow : MonoBehaviour
    {
        [SerializeField] List<PlowBrush> plowBrushes = new List<PlowBrush>();

        public void SetFieldPainter(PlowFieldPainter painter)
        {
            for (int i = 0; i < plowBrushes.Count; i++)
                if (plowBrushes[i] != null)
                    plowBrushes[i].SetFieldPainter(painter);
        }
    }
}
