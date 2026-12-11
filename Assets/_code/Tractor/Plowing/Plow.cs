using System.Collections.Generic;
using UnityEngine;

namespace Tractor
{
    public class Plow : MonoBehaviour, ICheckable
    {
        [Header("Кисти (для покраски)")]
        [SerializeField] List<PlowBrush> plowBrushes = new List<PlowBrush>();

        [Header("Текущие значения узлов (0…1)")]
        [Range(0f, 1f)] public float hitchCarriage = 0.5f;
        [Range(0f, 1f)] public float widthSwingBeam = 0.5f;
        [Range(0f, 1f)] public float wheelArm = 0.5f;

        [Header("Сопротивление")]
        public float baseResistance = 5000f;
        public float speedFactor = 0.5f;

        TractorTrailer trailer;

        // ============================================================
        // UNITY-МЕТОДЫ
        // ============================================================

        void Update()
        {
            if (trailer == null) return; // отцеплен — значения замирают

            float rightBack = trailer.GetVariableValue("hydroRightBack");
            float rightSide = trailer.GetVariableValue("hydroRightSide");
            float left = trailer.GetVariableValue("hydroLeft");

            hitchCarriage = (rightBack + 1f) / 2f;
            widthSwingBeam = (rightSide + 1f) / 2f;
            wheelArm = (left + 1f) / 2f;
        }

        // ============================================================
        // ПУБЛИЧНЫЕ МЕТОДЫ (управление)
        // ============================================================

        public void SetFieldPainter(PlowFieldPainter painter)
        {
            for (int i = 0; i < plowBrushes.Count; i++)
                if (plowBrushes[i] != null)
                    plowBrushes[i].SetFieldPainter(painter);
        }

        public void SetTrailer(TractorTrailer t)
        {
            trailer = t;
        }

        // ============================================================
        // СОПРОТИВЛЕНИЕ
        // ============================================================

        public float GetTotalPenetration()
        {
            if (plowBrushes.Count == 0) return 0f;

            float sum = 0f;
            for (int i = 0; i < plowBrushes.Count; i++)
                if (plowBrushes[i] != null)
                    sum += plowBrushes[i].PenetrationFactor;

            return sum / plowBrushes.Count;
        }

        public float GetResistanceForce(float speed)
        {
            float penetration = GetTotalPenetration();
            if (penetration <= 0f) return 0f;

            // Сопротивление растёт со скоростью (линейно или квадратично)
            float speedResistance = 1f + speed * speedFactor;
            return baseResistance * penetration * speedResistance;
        }

        // ============================================================
        // ICheckable
        // ============================================================

        public bool HasVariable(string conditionName)
        {
            switch (conditionName)
            {
                case "hitchCarriage":
                case "widthSwingBeam":
                case "wheelArm":
                    return true;
                default:
                    return false;
            }
        }

        public float GetVariableValue(string conditionName)
        {
            switch (conditionName)
            {
                case "hitchCarriage": return hitchCarriage;
                case "widthSwingBeam": return widthSwingBeam;
                case "wheelArm": return wheelArm;
                default:
                    Debug.LogWarning($"Plow: неизвестная переменная {conditionName}");
                    return 0f;
            }
        }
    }
}