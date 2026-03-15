using System.Collections;
using UnityEngine;

public class VampirismEffect : MonoBehaviour
{
    [SerializeField] private float _damagePerSecond = 10f;
    [SerializeField] private float _healPerSecond = 5f;
    [SerializeField] private float _tickRate = 0.5f;

    private NearestTargetFinder _targetFinder;
    private HealthSystem _playerHealth;
    private Coroutine _vampirismRoutine;

    private void Awake()
    {
        _targetFinder = GetComponent<NearestTargetFinder>();
        _playerHealth = GetComponentInParent<HealthSystem>();
        gameObject.SetActive(false);
    }

    public void StartVampirism(float duration)
    {
        if (_vampirismRoutine != null)
            StopCoroutine(_vampirismRoutine);

        _vampirismRoutine = StartCoroutine(VampirismRoutine(duration));
    }

    private IEnumerator VampirismRoutine(float duration)
    {
        float elapsedTime = 0f;
        float tickTimer = 0f;

        while (elapsedTime < duration)
        {
            if (_targetFinder.HasTargets)
            {
                tickTimer += Time.deltaTime;

                if (tickTimer >= _tickRate)
                {
                    tickTimer = 0f;

                    IDamageable target = _targetFinder.GetNearestTarget(transform.position);
                    if (target != null)
                    {
                        float damage = _damagePerSecond * _tickRate;
                        float heal = _healPerSecond * _tickRate;

                        target.TakeDamage(Mathf.RoundToInt(damage));
                        _playerHealth.AddHealth(Mathf.RoundToInt(heal));
                    }
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _vampirismRoutine = null;
    }
}