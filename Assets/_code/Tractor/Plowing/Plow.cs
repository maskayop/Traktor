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

        TractorTrailer trailer;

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

        void Update()
        {
            if (trailer == null) return; // отцеплен — значения замирают

            // Читаем гидравлику из TractorTrailer и преобразуем в 0…1
            float rightBack = trailer.GetVariableValue("hydroRightBack");     // −1…+1
            float rightSide = trailer.GetVariableValue("hydroRightSide");     // −1…+1
            float left = trailer.GetVariableValue("hydroLeft");               // −1…+1

            // Преобразуем −1…+1 в 0…1
            hitchCarriage = (rightBack + 1f) / 2f;
            widthSwingBeam = (rightSide + 1f) / 2f;
            wheelArm = (left + 1f) / 2f;
        }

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
    }
}