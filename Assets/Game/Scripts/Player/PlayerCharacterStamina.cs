
using System.Collections;
using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [SerializeField]
    private CharacterMovement _CharacterMovement;
    [SerializeField]
    private float _maxStamina = 100;
    [SerializeField]
    private float _sprintStaminaCost = 20;
    [SerializeField]
    private float _staminaRegenValue = 20;

    private float _currentStamina;
    private Coroutine _StopRegenStaminaCoroutine;
    private bool _isWaitingRegenStamina;

    private void Start()
    {
        _currentStamina = _maxStamina;
        HUDManager.Instance.staminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    }

    private void Update()
    {
        CalculateStamina();
    }

    public void CalculateStamina()
    {
        if (_CharacterMovement == null)
        {
            return;
        }

        if (_CharacterMovement.IsSprint)
        {
            if (_StopRegenStaminaCoroutine != null)
            {
                StopCoroutine(_StopRegenStaminaCoroutine);
                _StopRegenStaminaCoroutine = null;
            }

            _isWaitingRegenStamina = false;

            if (_currentStamina > 0)
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }
            else
            {
                _CharacterMovement.SetSprint(false);
            }
        }
        else
        {
            if (_currentStamina < _maxStamina)
            {
                _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
            }
            else if (_isWaitingRegenStamina == false)
            {
                _StopRegenStaminaCoroutine = StartCoroutine(StopRegenStaminaWait());
                _isWaitingRegenStamina = true;
            }
        }

        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina);
        UpdateStaminaUI();
    }

    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);

        if (HUDManager.Instance != null && HUDManager.Instance.staminaUI != null)
        {
            HUDManager.Instance.staminaUI.SetVisible(false);
        }
    }

    private void UpdateStaminaUI()
    {
        if (HUDManager.Instance == null || HUDManager.Instance.staminaUI == null)
        {
            Debug.LogWarning("HUDManager atau StaminaUI belum tersedia!");
            return;
        }

        HUDManager.Instance.staminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    }
}
