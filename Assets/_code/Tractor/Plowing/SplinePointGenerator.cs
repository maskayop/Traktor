using UnityEngine;
using UnityEngine.Splines;

namespace Tractor
{
    public class SplinePointGenerator : MonoBehaviour
    {
        [Header("Сплайн")]
        public SplineContainer spline;

        [Header("Префаб маркера")]
        public GameObject markerPrefab;

        [Header("Общее количество маркеров")]
        public int markerCount = 20;
        public float spacing;

        [Header("Контроллер точек")]
        public PointController pointController;

        bool generated = false;

        public void GenerateMarkers()
        {
            if (generated) return;
            if (spline == null || markerPrefab == null || pointController == null)
                return;

            pointController.ClearMarkers();

            if (markerCount < 2)
            {
                Debug.LogWarning("SplinePointGenerator: markerCount должен быть >= 2");
                return;
            }

            float length = spline.CalculateLength();
            // Расстояние между маркерами (для информации)
            spacing = length / (markerCount - 1);

            for (int i = 0; i < markerCount; i++)
            {
                float t = (float)i / (markerCount - 1);
                Vector3 pos = spline.EvaluatePosition(t);
                GameObject marker = Instantiate(markerPrefab, pos, Quaternion.identity);
                pointController.AddMarker(marker);
            }

            generated = true;
        }

        public void ResetGenerator()
        {
            generated = false;
        }
    }
}
