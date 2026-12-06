using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class WeightButton : MonoBehaviour
{
    private WeightController _weightOnButton;
    [SerializeField] private WeightLevel _targetWeightLevel;
    [SerializeField] private UnityEvent _buttonPressed;
    [SerializeField] private bool _wasPressed;
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<WeightController>(out var weight))
        {
            _weightOnButton = weight;
        }
    }

    void OnTriggerExit(Collider other)
    {
        _weightOnButton = null;
    }

    void Update()
    {
        if (_weightOnButton != null)
        {
            CheckWeight();  
       }
    }

    private void CheckWeight()
    {
        if (_weightOnButton.IsHold && _wasPressed)
        {
            return;
        }
        if (_weightOnButton.CurrentWeightLevel == _targetWeightLevel)
        {
            _buttonPressed?.Invoke();
            _wasPressed = true;
        }

    }
}
