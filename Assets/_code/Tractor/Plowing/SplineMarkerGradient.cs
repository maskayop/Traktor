using UnityEngine;

namespace Tractor
{
    public class SplineMarkerGradient : MonoBehaviour
    {
        [Header("Контроллер точек")]
        public PointController pointController;

        [Header("Сколько маркеров видно вперёд")]
        public int visibleRange = 5;

        [Header("Минимальный скейл")]
        public float minScale = 0f;

        void OnEnable()
        {
            if (pointController != null)
                pointController.OnVisitedCountChanged += UpdateScales;
        }

        void OnDisable()
        {
            if (pointController != null)
                pointController.OnVisitedCountChanged -= UpdateScales;
        }

        void UpdateScales(int visitedCount)
        {
            for (int i = 0; i < pointController.pointMarkers.Count; i++)
            {
                var marker = pointController.pointMarkers[i];
                if (marker == null) continue;

                int distance = i - visitedCount;
                float scale;

                if (distance < 0)
                    scale = 0f;
                else if (distance == 0)
                    scale = 1f;
                else if (distance >= visibleRange)
                    scale = minScale;
                else
                    scale = Mathf.Lerp(1f, minScale, (float)distance / visibleRange);

                marker.transform.localScale = Vector3.one * scale;
            }
        }
    }
}