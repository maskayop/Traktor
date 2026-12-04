using UnityEngine;

namespace Tractor
{
    public class PlowBrush : MonoBehaviour
    {
        public PlowFieldPainter fieldPainter;
        public float brushRadius = 2f;

        [SerializeField] LayerMask groundLayer;

        void Update()
        {
            if (fieldPainter == null) return;

            // Рейкаст только по слою
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 5f, groundLayer))
            {
                if (hit.collider.gameObject == fieldPainter.gameObject)
                    fieldPainter.PaintAt(hit.point, brushRadius);
            }
        }

        public void SetFieldPainter(PlowFieldPainter painter)
        {
            fieldPainter = painter;
        }
    }
}
