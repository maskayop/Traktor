using UnityEngine;

namespace Tractor
{
    public class PlowBrushTest : MonoBehaviour
    {
        public PlowFieldPainter fieldPainter;
        public float brushRadius = 2f;

        void Update()
        {
            if (fieldPainter == null) return;

            // Проверяем, что бокс над полем (рейкаст вниз)
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 5f))
            {
                if (hit.collider.gameObject == fieldPainter.gameObject)
                {
                    fieldPainter.PaintAt(hit.point, brushRadius);
                }
            }
        }
    }
}
