using System.Collections.Generic;
using UnityEngine;

namespace Tractor
{
    public class PointController : MonoBehaviour
    {
        public enum CollectionMode { AnyOrder, Sequential }
        [Header("Режим сбора точек")]
        public CollectionMode collectionMode = CollectionMode.AnyOrder;

        [Header("Точки-маркеры (объекты в сцене)")]
        public List<GameObject> pointMarkers = new List<GameObject>();

        [Header("Радиус срабатывания")]
        public float triggerRadius = 5f;

        [Header("Префаб вешки")]
        public GameObject stakePrefab;

        Transform tractor;

        int visitedCount = 0;
        List<bool> visited;
        List<GameObject> spawnedStakes = new List<GameObject>();

        public int VisitedCount => visitedCount;
        public int TotalPoints => pointMarkers.Count;
        public bool IsComplete => visitedCount >= pointMarkers.Count;

        bool canUpdate = false;

        public event System.Action<int> OnVisitedCountChanged;

        void Start()
        {
            for (int i = 0; i < pointMarkers.Count; i++)
                if (pointMarkers[i] != null)
                    pointMarkers[i].SetActive(false);
        }

        void Update()
        {
            if (!canUpdate) return;
            if (tractor == null || visited == null || IsComplete) return;

            if (collectionMode == CollectionMode.Sequential)
                CheckSequential();
            else
                CheckAnyOrder();
        }

        void CheckSequential()
        {
            int i = visitedCount;
            if (i >= pointMarkers.Count) return;
            if (i >= visited.Count) return;
            if (pointMarkers[i] == null) return;

            if (IsTractorNear(pointMarkers[i]))
                MarkVisited(i);
        }

        void CheckAnyOrder()
        {
            for (int i = 0; i < pointMarkers.Count; i++)
            {
                if (visited[i] || pointMarkers[i] == null) continue;

                if (IsTractorNear(pointMarkers[i]))
                    MarkVisited(i);
            }
        }

        bool IsTractorNear(GameObject marker)
        {
            float dist = Vector3.Distance(tractor.position, marker.transform.position);
            return dist <= triggerRadius;
        }

        void MarkVisited(int index)
        {
            if (index < 0 || index >= visited.Count) return;
            if (index >= pointMarkers.Count) return;

            visited[index] = true;
            visitedCount++;
            OnVisitedCountChanged?.Invoke(visitedCount);

            pointMarkers[index].SetActive(false);

            if (stakePrefab != null)
            {
                GameObject stake = Instantiate(stakePrefab, pointMarkers[index].transform.position, Quaternion.identity);
                spawnedStakes.Add(stake);
            }
        }

        public void Init(Transform tractorTransform)
        {
            tractor = tractorTransform;
        }

        public void SetCanUpdate(bool state)
        {
            canUpdate = state;
        }

        public void ResetPoints(bool showMarkers = true)
        {
            for (int i = 0; i < spawnedStakes.Count; i++)
                if (spawnedStakes[i] != null)
                    Destroy(spawnedStakes[i]);
            spawnedStakes.Clear();

            for (int i = 0; i < pointMarkers.Count; i++)
                if (pointMarkers[i] != null)
                    pointMarkers[i].SetActive(showMarkers);

            visitedCount = 0;
            visited = new List<bool>(pointMarkers.Count);
            for (int i = 0; i < pointMarkers.Count; i++)
                visited.Add(false);

            OnVisitedCountChanged?.Invoke(visitedCount);
        }

        public void ClearMarkers()
        {
            for (int i = 0; i < pointMarkers.Count; i++)
                if (pointMarkers[i] != null)
                    Destroy(pointMarkers[i]);
            pointMarkers.Clear();
        }

        public void AddMarker(GameObject marker)
        {
            pointMarkers.Add(marker);
        }
    }
}