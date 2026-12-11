using UnityEngine;

namespace Tractor
{
    public class PlowBrush : MonoBehaviour
    {
        [Header("Покраска")]
        public PlowFieldPainter fieldPainter;
        public float brushRadius = 2f;

        [Header("Погружение")]
        [Tooltip("Расстояние от лопатки до земли, при котором она считается 'в земле'")]
        public float maxDistance = 1f;
        [Tooltip("Минимальное расстояние (полное погружение)")]
        public float minDistance = 0.1f;

        [SerializeField] LayerMask groundLayer;

        public float PenetrationFactor { get; private set; } = 0f;

        // ============================================================
        // UNITY-МЕТОДЫ
        // ============================================================

        void Update()
        {
            if (fieldPainter == null) return;

            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, maxDistance, groundLayer))
            {
                PenetrationFactor = Mathf.InverseLerp(maxDistance, minDistance, hit.distance);
                PenetrationFactor = Mathf.Clamp01(PenetrationFactor);

                if (PenetrationFactor > 0f && hit.collider.gameObject == fieldPainter.gameObject)
                {
                    float currentRadius = brushRadius * PenetrationFactor;
                    fieldPainter.PaintAt(hit.point, currentRadius);
                }
            }
            else
            {
                PenetrationFactor = 0f;
            }
        }

        // ============================================================
        // ПУБЛИЧНЫЕ МЕТОДЫ
        // ============================================================

        public void SetFieldPainter(PlowFieldPainter painter)
        {
            fieldPainter = painter;
        }
    }
}