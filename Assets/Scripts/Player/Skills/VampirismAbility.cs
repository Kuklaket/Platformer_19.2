using System.Collections;
using UnityEngine;

public class VampirismAbility : MonoBehaviour
{
    [SerializeField] private int _cooldown = 4;
    [SerializeField] private int _duration = 6;
    [SerializeField] private VampirismEffect _vampirismEffect;
    [SerializeField] private AbilityCooldownView _cooldownView;

    private bool _isReady = true;
    private Coroutine _abilityRoutine;

    private void Awake()
    {
        if (_vampirismEffect == null)
            _vampirismEffect = GetComponentInChildren<VampirismEffect>();

            _cooldownView = GetComponentInChildren<AbilityCooldownView>();
    }

    public void ExecuteAura()
    {
        if (!_vampirismEffect.gameObject.activeSelf && _isReady)
        {
            if (_abilityRoutine != null)
                StopCoroutine(_abilityRoutine);

            _abilityRoutine = StartCoroutine(AbilityRoutine());
        }
    }

    private IEnumerator AbilityRoutine()
    {
        _isReady = false;

        _vampirismEffect.gameObject.SetActive(true);
        _vampirismEffect.StartVampirism(_duration);
        _cooldownView.StartAbilityProgress(_duration);

        yield return new WaitForSeconds(_duration);

        _vampirismEffect.gameObject.SetActive(false);
        _cooldownView.StartCooldownProgress(_cooldown);

        yield return new WaitForSeconds(_cooldown);

        _isReady = true;
        _abilityRoutine = null;
    }
}