using UnityEngine;

namespace Tractor
{
    public class TractorTrailer : MonoBehaviour, ICheckable
    {
        [Header("Автоотцепка")]
        public float autoDetachAngle = 90f;

        RCCP_CarController carController;
        RCCP_TrailerController currentTrailer;

        public RCCP_TrailerController CurrentTrailer => currentTrailer;
        public bool HasTrailer() => currentTrailer != null;

        bool isPlow = false;

        RCCP_TrailerController lastTrailer;
        PlowFieldPainter lastField;

        public bool HasVariable(string conditionName)
        {
            switch (conditionName)
            {
                case "hasTrailer":
                    return true;
                default:
                    return false;
            }
        }

        public float GetVariableValue(string conditionName)
        {
            switch (conditionName)
            {
                case "hasTrailer":
                    return HasTrailer() ? 1f : 0f;
                default:
                    Debug.LogWarning($"TractorTrailer: неизвестная переменная {conditionName}");
                    return 0f;
            }
        }

        public void Init(RCCP_CarController car)
        {
            carController = car;
        }

        void Update()
        {
            if (carController == null) return;

            CheckTrailer();
            CheckAutoDetach();
            UpdatePlowField();
        }

        void CheckTrailer()
        {
            if (carController.OtherAddonsManager && carController.OtherAddonsManager.TrailAttacher)
                currentTrailer = carController.OtherAddonsManager.TrailAttacher.attachedTrailer;
            else
                currentTrailer = null;
        }

        void CheckAutoDetach()
        {
            if (currentTrailer == null) return;

            float angle = Vector3.Angle(carController.transform.forward, currentTrailer.transform.forward);

            if (angle > autoDetachAngle)
            {
                Debug.Log($"Угол {angle:F1}° превышен — отцепляем!");
                DetachTrailer();
            }
        }

        public void DetachTrailer()
        {
            if (currentTrailer != null)
            {
                var plow = currentTrailer.GetComponent<Plow>();
                if (plow != null)
                    plow.SetFieldPainter(null);
            }

            currentTrailer?.DetachTrailer();

            // Явный сброс состояния плуга
            isPlow = false;
            lastField = null;
        }

        public void ForceDetachTrailer()
        {
            // Сначала пробуем через currentTrailer
            if (currentTrailer != null)
            {
                var plow = currentTrailer.GetComponent<Plow>();
                if (plow != null)
                    plow.SetFieldPainter(null);

                currentTrailer.DetachTrailer();
                currentTrailer = null;

                // Явный сброс состояния плуга
                isPlow = false;
                lastField = null;
                return;
            }

            // Если currentTrailer уже null, ищем через RCCP-менеджер
            if (carController != null &&
                carController.OtherAddonsManager != null &&
                carController.OtherAddonsManager.TrailAttacher != null)
            {
                var attached = carController.OtherAddonsManager.TrailAttacher.attachedTrailer;
                if (attached != null)
                {
                    var plow = attached.GetComponent<Plow>();
                    if (plow != null)
                        plow.SetFieldPainter(null);

                    attached.DetachTrailer();
                    carController.OtherAddonsManager.TrailAttacher.attachedTrailer = null;

                    // Явный сброс состояния плуга
                    isPlow = false;
                    lastField = null;
                }
            }
        }

        public bool IsPlow() => isPlow;

        public void SetFieldForPlow(PlowFieldPainter painter)
        {
            if (currentTrailer == null) return;

            var plow = currentTrailer.GetComponent<Plow>();
            if (plow != null)
                plow.SetFieldPainter(painter);
        }

        void UpdatePlowField()
        {
            // Смена прицепа — обновляем isPlow и сразу назначаем поле
            if (currentTrailer != lastTrailer)
            {
                lastTrailer = currentTrailer;
                isPlow = currentTrailer != null && currentTrailer.GetComponent<Plow>() != null;

                if (isPlow)
                {
                    var activeField = ExercisesController.Instance?.GetActiveField();
                    var plow = currentTrailer.GetComponent<Plow>();
                    if (plow != null)
                        plow.SetFieldPainter(activeField);
                    lastField = activeField;
                }
                else
                {
                    lastField = null;
                }

                return;
            }

            // Если прицеп — плуг, следим за сменой активного поля
            if (isPlow)
            {
                var activeField = ExercisesController.Instance?.GetActiveField();
                if (activeField != lastField)
                {
                    lastField = activeField;
                    var plow = currentTrailer.GetComponent<Plow>();
                    if (plow != null)
                        plow.SetFieldPainter(activeField);
                }
            }
        }
    }
}