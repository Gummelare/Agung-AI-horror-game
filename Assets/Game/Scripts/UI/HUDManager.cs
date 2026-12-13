
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    [SerializeField]
    private StaminaUI _staminaUI;
    [SerializeField]
    private BatteryLevelUI _batteryLevelUI;
    [SerializeField]
    private InteractionInfoUI _interactionInfoUI;
    [SerializeField]
    private CrosshairUI _crosshairUI;

    private static HUDManager _instance;

    public static HUDManager Instance => _instance;
    public StaminaUI staminaUI => _staminaUI;
    public BatteryLevelUI BatteryLevelUI => _batteryLevelUI; 
    public InteractionInfoUI InteractionInfoUI => _interactionInfoUI;
    public CrosshairUI crosshairUI => _crosshairUI;
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }
}
