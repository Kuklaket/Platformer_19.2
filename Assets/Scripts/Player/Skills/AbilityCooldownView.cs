using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldownView : MonoBehaviour
{
    [SerializeField] private int _minValue = 0;
    [SerializeField] private int _maxValue = 100;
    [SerializeField] private Slider _slider;

    private Coroutine _coroutine;

    private void Awake()
    {
        _slider = GetComponent<Slider>();

        _slider.minValue = 0;
        _slider.maxValue = _maxValue;
        _slider.value = _maxValue;
    }

    public void StartAbilityProgress(float duration)
    {
        StartSmoothUpdate(duration, false);
    }

    public void StartCooldownProgress(float duration)
    {
        StartSmoothUpdate(duration, true);
    }

    private void StartSmoothUpdate(float duration, bool isRecharging)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(UpdateSmoothly(duration, isRecharging));
    }

    private IEnumerator UpdateSmoothly(float duration, bool isRecharging)
    {
        float startValue = _slider.value;
        float targetValue = isRecharging ? _maxValue : _minValue;
        float elapsedTime = 0f;

        float valueDifference = targetValue - startValue;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float currentTime = Mathf.Clamp01(elapsedTime / duration);

            _slider.value = startValue + valueDifference * currentTime;

            yield return null;
        }

        _slider.value = targetValue;
        _coroutine = null;
    }
}
