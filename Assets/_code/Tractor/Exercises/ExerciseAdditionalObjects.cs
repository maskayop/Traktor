using System.Collections.Generic;
using UnityEngine;

namespace Tractor
{
    public class ExerciseAdditionalObjects : MonoBehaviour
    {
        public GameObject destinationMarker;
        public List<GameObject> gameObjectsToEnable = new List<GameObject>();

        [Header("Прицеп")]
        [SerializeField] GameObject trailerObject;
        [SerializeField] Transform trailerSpawnPoint;

        [Header("Поле")]
        [SerializeField] GameObject fieldObject;

        [Header("Контроллер точек")]
        [SerializeField] PointController pointController;

        [Header("Дополнительные условия")]
        public List<ExerciseStep> additionalConditions = new List<ExerciseStep>();

        PlowFieldPainter fieldPainter;

        void Awake()
        {
            if (fieldObject != null)
                fieldPainter = fieldObject.GetComponent<PlowFieldPainter>();
        }

        public void EnableDestinationMarker(bool state)
        {
            if (!destinationMarker)
                return;

            destinationMarker.SetActive(state);
        }

        public void EnableAdditionalGameObjects(bool state)
        {
            for (int i = 0; i < gameObjectsToEnable.Count; i++)
                if (gameObjectsToEnable[i])
                    gameObjectsToEnable[i].SetActive(state);

            EnableTrailer(state);
            EnableField(state);
            EnableDestinationMarker(state);
        }

        public void InitAdditionalConditions(TractorController tractorController)
        {
            if (pointController != null)
            {
                pointController.Init(tractorController.transform);
                tractorController.PointController = pointController;
            }

            for (int i = 0; i < additionalConditions.Count; i++)
                additionalConditions[i].Init(tractorController);
        }

        public Transform GetDestinationMarkerTransform()
        {
            if (destinationMarker)
                return destinationMarker.transform;
            else
                return null;
        }

        public void ResetAllAdditionalConditions()
        {
            for (int i = 0; i < additionalConditions.Count; i++)
            {
                additionalConditions[i].result = ExerciseStep.StepResult.Done;
                additionalConditions[i].SetCurrentStepTime(0);
            }
        }

        public void ResetTrailer()
        {
            if (trailerObject == null) return;

            var rccpTrailer = trailerObject.GetComponent<RCCP_TrailerController>();
            if (rccpTrailer != null)
                rccpTrailer.DetachTrailer();

            if (trailerSpawnPoint != null)
            {
                trailerObject.transform.position = trailerSpawnPoint.position;
                trailerObject.transform.rotation = trailerSpawnPoint.rotation;
            }
        }

        public void EnableTrailer(bool state)
        {
            if (trailerObject == null) return;

            if (state)
                ResetTrailer();
            else
            {
                var rccpTrailer = trailerObject.GetComponent<RCCP_TrailerController>();
                if (rccpTrailer != null)
                    rccpTrailer.DetachTrailer();
            }

            trailerObject.SetActive(state);
        }

        public void EnableField(bool state)
        {
            if (fieldObject == null) return;

            fieldObject.SetActive(state);

            if (state)
            {
                if (fieldPainter != null)
                {
                    fieldPainter.ResetMask();
                    ExercisesController.Instance?.SetActiveField(fieldPainter);
                }
            }
            else
            {
                ExercisesController.Instance?.SetActiveField(null);
            }
        }

        public void ResetPointController(bool showMarkers = true)
        {
            if (pointController != null)
            {
                pointController.ResetPoints(showMarkers);
                pointController.SetCanUpdate(showMarkers);
            }

            if (!showMarkers)
            {
                var generator = GetComponent<SplinePointGenerator>();
                if (generator != null)
                    generator.ResetGenerator();
            }
        }
    }
}