using UnityEngine;

namespace Tractor
{
    public class TractorTrailer : MonoBehaviour, ICheckable
    {
        [Header("Автоотцепка")]
        public float autoDetachAngle = 90f;

        [Header("Гидравлика (абстрактные цилиндры)")]
        public float hydraulicSpeed = 0.5f;
        [Range(-1f, 1f)] public float hydroRightBack = 0f;
        [Range(-1f, 1f)] public float hydroRightSide = 0f;
        [Range(-1f, 1f)] public float hydroLeft = 0f;

        RCCP_CarController carController;
        RCCP_TrailerController currentTrailer;

        public RCCP_TrailerController CurrentTrailer => currentTrailer;
        public bool HasTrailer() => currentTrailer != null;

        bool isPlow = false;
        RCCP_TrailerController lastTrailer;
        PlowFieldPainter lastField;

        float hydroRightBackF, hydroRightBackB;
        float hydroRightSideF, hydroRightSideB;
        float hydroLeftF, hydroLeftB;

        // ============================================================
        // UNITY-МЕТОДЫ
        // ============================================================

        void Update()
        {
            if (carController == null) return;

            CheckTrailer();
            CheckAutoDetach();
            UpdatePlowField();
            IntegrateHydraulics();
        }

        // ============================================================
        // ИНИЦИАЛИЗАЦИЯ
        // ============================================================

        public void Init(RCCP_CarController car)
        {
            carController = car;
        }

        // ============================================================
        // ПРИЦЕП (обнаружение, автоотцепка, отцепление)
        // ============================================================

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
                {
                    plow.SetFieldPainter(null);
                    plow.SetTrailer(null);
                }
            }

            currentTrailer?.DetachTrailer();
            isPlow = false;
            lastField = null;
        }

        public void ForceDetachTrailer()
        {
            if (currentTrailer != null)
            {
                var plow = currentTrailer.GetComponent<Plow>();
                if (plow != null)
                {
                    plow.SetFieldPainter(null);
                    plow.SetTrailer(null);
                }

                currentTrailer.DetachTrailer();
                currentTrailer = null;
                isPlow = false;
                lastField = null;
                return;
            }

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

                    isPlow = false;
                    lastField = null;
                }
            }
        }

        public bool IsPlow() => isPlow;

        public Plow GetPlow()
        {
            if (currentTrailer == null) return null;
            return currentTrailer.GetComponent<Plow>();
        }

        // ============================================================
        // ПОЛЕ (назначение плугу)
        // ============================================================

        public void SetFieldForPlow(PlowFieldPainter painter)
        {
            if (currentTrailer == null) return;

            var plow = currentTrailer.GetComponent<Plow>();
            if (plow != null)
                plow.SetFieldPainter(painter);
        }

        void UpdatePlowField()
        {
            if (currentTrailer != lastTrailer)
            {
                lastTrailer = currentTrailer;
                isPlow = currentTrailer != null && currentTrailer.GetComponent<Plow>() != null;

                if (isPlow)
                {
                    var activeField = ExercisesController.Instance?.GetActiveField();
                    var plow = currentTrailer.GetComponent<Plow>();
                    if (plow != null)
                    {
                        plow.SetFieldPainter(activeField);
                        plow.SetTrailer(this);
                    }
                    lastField = activeField;
                }
                else
                {
                    lastField = null;
                }

                return;
            }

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

        // ============================================================
        // ГИДРАВЛИКА
        // ============================================================

        public void SetHydraulicInput(string name, float forward, float backward)
        {
            switch (name)
            {
                case "hydroRightBack":
                    hydroRightBackF = Mathf.Clamp01(forward);
                    hydroRightBackB = Mathf.Clamp01(backward);
                    break;
                case "hydroRightSide":
                    hydroRightSideF = Mathf.Clamp01(forward);
                    hydroRightSideB = Mathf.Clamp01(backward);
                    break;
                case "hydroLeft":
                    hydroLeftF = Mathf.Clamp01(forward);
                    hydroLeftB = Mathf.Clamp01(backward);
                    break;
            }
        }

        void IntegrateHydraulics()
        {
            hydroRightBack = IntegrateAxis(hydroRightBack, hydroRightBackF, hydroRightBackB);
            hydroRightSide = IntegrateAxis(hydroRightSide, hydroRightSideF, hydroRightSideB);
            hydroLeft = IntegrateAxis(hydroLeft, hydroLeftF, hydroLeftB);
        }

        float IntegrateAxis(float current, float forward, float backward)
        {
            float speed = forward - backward;
            return Mathf.Clamp(current + speed * hydraulicSpeed * Time.deltaTime, -1f, 1f);
        }

        // ============================================================
        // ICheckable
        // ============================================================

        public bool HasVariable(string conditionName)
        {
            switch (conditionName)
            {
                case "hasTrailer":
                case "hydroRightBack":
                case "hydroRightSide":
                case "hydroLeft":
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
                case "hydroRightBack": return hydroRightBack;
                case "hydroRightSide": return hydroRightSide;
                case "hydroLeft": return hydroLeft;
                default:
                    Debug.LogWarning($"TractorTrailer: неизвестная переменная {conditionName}");
                    return 0f;
            }
        }
    }
}