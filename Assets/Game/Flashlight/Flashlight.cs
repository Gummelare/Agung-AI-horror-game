
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [SerializeField]
    private Light _light;

    [SerializeField]
    private PlayerCharacter _owner;

    [SerializeField]
    private float _initialBatteryLevel = 100;

    [SerializeField]
    private float _batterryDrainRate = 1;

    private float _batteryLevel;

    public bool HasFlashlight => _owner != null && _owner.Inventory != null && _owner.Inventory.CheckItem("FlashLight_001");

    public bool HasBattery => _batteryLevel > 0;

    private void Start()
    {
        _batteryLevel = _initialBatteryLevel;
        UpdateBatteryUI();
    }

    public void UseFlashlight()
    {
        if (HasFlashlight == true && _light != null)
        {
            if (HasBattery == true)
            {
                _light.enabled = !_light.enabled;
            }
            else
            {
                _light.enabled = false;
            }
        }
    }

    public void SetBatteryLevel(float BatteryLevel)
    {
        _batteryLevel = _batteryLevel + BatteryLevel;
        _batteryLevel = Mathf.Clamp(_batteryLevel, 0, _initialBatteryLevel);

        UpdateBatteryUI();
    }

    public void RefillBatteryLevel()
    {
        _batteryLevel = _initialBatteryLevel;
        _batteryLevel = Mathf.Clamp(_batteryLevel, 0, _initialBatteryLevel);

        UpdateBatteryUI();
    }

    private void Update()
    {
        UpdateFlashlightRotation();
        UpdateBatteryLevel();
    }

    private void UpdateFlashlightRotation()
    {
        if (_light != null && Camera.main != null)
        {
            _light.transform.rotation = Camera.main.transform.rotation;
        }
    }

    private void UpdateBatteryLevel()
    {
        if (_light != null && _light.enabled == true)
        {
            if (HasBattery == true)
            {
                _batteryLevel = _batteryLevel - _batterryDrainRate * Time.deltaTime;
            }
            else
            {
                _batteryLevel = 0;
                _light.enabled = false;
            }

            _batteryLevel = Mathf.Clamp(_batteryLevel, 0, _initialBatteryLevel);

            UpdateBatteryUI();
        }
    }

    private void UpdateBatteryUI()
    {
        if (HUDManager.Instance != null && HUDManager.Instance.BatteryLevelUI != null)
        {
            HUDManager.Instance.BatteryLevelUI.UpdateBatteryUI(_batteryLevel, _initialBatteryLevel);
        }
    }
}
