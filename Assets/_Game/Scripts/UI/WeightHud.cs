using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class WeightHud : MonoBehaviour
{
    [SerializeField] private TMP_Text _weightText;
    [SerializeField] private TMP_Text _chainText;
    [SerializeField] private string _weightTemplate = "重さ：";
    [SerializeField] private string _chainNameTemplate = "鎖：";
    [SerializeField] private string _chainMeterTemplate = " m";
    [SerializeField] private string _slash = "/";

    [SerializeField] private WeightController _weightController;
    [SerializeField] private ChainController _chainContoroller;

    private WeightLevel _previousWeightLevel;
    private float _previousChainLength;
    private float _previousLimitChainLength;

    private WeightLevel _currentWeightLevel => _weightController.CurrentWeightLevel;
    private float _currentLimitChainLength => _weightController.CurrentLimitChainLength;
    private float _currentChainLength => _chainContoroller.UICurrentChainLength;
    private void Awake()
    {
        if (
            _weightController == null ||
            _chainContoroller == null
        )
        {
            Debug.LogError("アタッチされていないSerializeFieldがあります。", this);
            enabled = false;
            return;
        }

    }
    void Start()
    {
        _previousWeightLevel = _currentWeightLevel;
        _previousChainLength = _currentChainLength;
        _previousLimitChainLength = _currentLimitChainLength;
        UpdateWeightText();
        UpdateChainText();
    }

    void LateUpdate()
    {
        if (_previousWeightLevel != _currentWeightLevel)
        {
            UpdateWeightText();
            _previousWeightLevel = _currentWeightLevel;
        }
        if (Mathf.RoundToInt(_previousChainLength * 10f) != Mathf.RoundToInt(_currentChainLength * 10f))
        {
            UpdateChainText();
            _previousChainLength = _currentChainLength;
        }
        if (Mathf.RoundToInt(_previousLimitChainLength * 10f) != Mathf.RoundToInt(_currentLimitChainLength * 10f))
        {
            UpdateChainText();
            _previousLimitChainLength = _currentLimitChainLength;
        }

    }
    private void UpdateWeightText()
    {
        _weightText.text = $"{_weightTemplate}{_currentWeightLevel}";
    }

    private void UpdateChainText()
    {
        if (_chainContoroller.IsLengthLimitOver)
        {
            _chainText.text = $"{_chainNameTemplate}<color=#FF5555>{_currentChainLength:F1}</color=#FF5555>{_slash}{_currentLimitChainLength:F1}{_chainMeterTemplate}";
            return;
        }
        _chainText.text = $"{_chainNameTemplate}{_currentChainLength:F1}{_slash}{_currentLimitChainLength:F1}{_chainMeterTemplate}";

    }
}
