using System.Collections.Generic;
using UnityEngine;
using static Tractor.ExerciseStep;

namespace Tractor
{
    public class Exercise : MonoBehaviour
    {
        // ============================================================
        // ПОЛЯ И СВОЙСТВА
        // ============================================================

        public int id;

        [Header("Трансформы")]
        public Transform spawnPoint;

        [Header("Описание задания")]
        public string exerciseName;

        [TextArea(1, 50)]
        public string exerciseDescription;

        [Header("Шаги")]
        public List<ExerciseStep> steps = new List<ExerciseStep>();

        ExercisesController exercisesController;
        ExerciseStep currentStep;
        int currentStepId;

        TractorController tractorController;
        ExerciseAdditionalObjects exerciseAdditionalObjects;

        // ============================================================
        // UNITY-МЕТОДЫ
        // ============================================================

        void Start()
        {
            exerciseAdditionalObjects = GetComponent<ExerciseAdditionalObjects>();
            EnableAdditionalGameObjects(false);
        }

        // ============================================================
        // ПУБЛИЧНЫЕ МЕТОДЫ УПРАВЛЕНИЯ ЗАДАНИЕМ
        // ============================================================

        public void Init(ExercisesController INexercisesController)
        {
            exercisesController = INexercisesController;

            if (!exercisesController || !tractorController)
                return;

            InitSteps();
        }

        public void StartExercise()
        {
            if (steps.Count == 0)
                return;

            tractorController = FindAnyObjectByType<TractorController>();

            if (tractorController == null)
                return;

            ResetAllSteps();
            ResetAllPointControllers(false);

            currentStepId = 0;
            currentStep = steps[currentStepId];

            tractorController.ResetTractor();
            tractorController.PlaceTractor(spawnPoint);

            EnableAdditionalGameObjects(true);
            InitSteps();
        }

        public void StartNextStep()
        {
            currentStepId++;

            if (currentStepId < steps.Count)
                currentStep = steps[currentStepId];
            else
                CompleteExercise();

            InitSteps();
        }

        public void CompleteExercise()
        {
            currentStep = null;
            currentStepId = -1;

            exercisesController.CompleteExercise();
        }

        // ============================================================
        // ИНИЦИАЛИЗАЦИЯ ШАГОВ
        // ============================================================

        void InitSteps()
        {
            InitAllSteps();

            if (!tractorController)
                return;

            if (currentStepId == -1)
                return;

            UpdateDestinationTransform();
            ResetAllPointControllers(false);
            EnableCurrentStepMarkers();
            EnableCurrentStepObjects();
        }

        void InitAllSteps()
        {
            foreach (var step in steps)
                step.Init(tractorController);
        }

        void UpdateDestinationTransform()
        {
            if (steps[currentStepId].tractorBehavior == TractorController.TractorBehavior.Main)
            {
                Transform destinationTransform = null;

                if (steps[currentStepId].GetAdditionalObjects())
                    destinationTransform = steps[currentStepId].GetAdditionalObjects().GetDestinationMarkerTransform();

                tractorController.DestinationTransform = destinationTransform;
            }
            else
            {
                tractorController.DestinationTransform = null;
            }
        }

        void EnableCurrentStepMarkers()
        {
            var currentAdditional = steps[currentStepId].GetAdditionalObjects();
            if (currentAdditional != null)
            {
                var generator = currentAdditional.GetComponent<SplinePointGenerator>();
                if (generator != null)
                    generator.GenerateMarkers();

                currentAdditional.ResetPointController(true);
            }
        }

        void EnableCurrentStepObjects()
        {
            steps[currentStepId].EnableDestinationMarker(true);
            steps[currentStepId].EnableAdditionalGameObjects(true);
        }

        // ============================================================
        // СБРОС СОСТОЯНИЯ
        // ============================================================

        void ResetAllSteps()
        {
            foreach (ExerciseStep s in steps)
            {
                s.result = StepResult.No;
                s.SetCurrentStepTime(0);
                s.ResetAllAdditionalConditions();
            }
        }

        void ResetAllPointControllers(bool showMarkers)
        {
            for (int i = 0; i < steps.Count; i++)
            {
                var additional = steps[i].GetAdditionalObjects();
                if (additional != null)
                    additional.ResetPointController(showMarkers);
            }
        }

        // ============================================================
        // ГЕТТЕРЫ И СЛУЖЕБНЫЕ МЕТОДЫ
        // ============================================================

        public ExerciseStep GetCurrentExerciseStep()
        {
            return currentStep;
        }

        public int GetCurrentStepId()
        {
            return currentStepId;
        }

        public void EnableAdditionalGameObjects(bool state)
        {
            if (!exerciseAdditionalObjects)
                return;

            exerciseAdditionalObjects.EnableAdditionalGameObjects(state);
        }
    }
}
