using UnityEngine;

namespace Tractor
{
    public class InputSystemLerpAnimator : MonoBehaviour
    {
        public enum ValueSource { Input, Variable }

        [Header("Источник значения")]
        public ValueSource source = ValueSource.Input;

        [Header("Из InputController (если source = Input)")]
        [SerializeField] string inputName;

        [Header("Из ICheckable (если source = Variable)")]
        [SerializeField] MonoBehaviour checkableBehaviour;
        [SerializeField] string variableName;
        [SerializeField] float minValue = 0f;
        [SerializeField] float maxValue = 1f;

        [Header("Positions")]
        [SerializeField] Vector3 startPosition;
        [SerializeField] Vector3 endPosition;

        [Header("Rotations")]
        [SerializeField] Vector3 startRotation;
        [SerializeField] Vector3 endRotation;

        InputController inputController;
        CustomInput input;
        ICheckable checkable;

        void Start()
        {
            inputController = InputController.Instance;

            if (source == ValueSource.Input)
            {
                input = inputController?.GetInputByName(inputName);
            }
            else
            {
                checkable = checkableBehaviour as ICheckable;
                if (checkable == null)
                    Debug.LogError($"InputSystemLerpAnimator: {checkableBehaviour} не реализует ICheckable!");
            }
        }

        void Update()
        {
            Animate();
        }

        void Animate()
        {
            float value = GetValue();
            if (float.IsNaN(value)) return;

            if (value >= 0)
            {
                transform.localPosition = Vector3.Lerp(startPosition, endPosition, value);
                transform.localRotation = Quaternion.Euler(Vector3.Lerp(startRotation, endRotation, value));
            }
            else
            {
                transform.localPosition = Vector3.Lerp(startPosition, -endPosition, -value);
                transform.localRotation = Quaternion.Euler(Vector3.Lerp(startRotation, -endRotation, -value));
            }
        }

        float GetValue()
        {
            if (source == ValueSource.Input)
            {
                if (input == null) return float.NaN;
                return input.InputValue;
            }
            else
            {
                if (checkable == null) return float.NaN;
                if (!checkable.HasVariable(variableName)) return float.NaN;

                float raw = checkable.GetVariableValue(variableName);
                // Нормализуем в 0…1
                return Mathf.InverseLerp(minValue, maxValue, raw);
            }
        }
    }
}