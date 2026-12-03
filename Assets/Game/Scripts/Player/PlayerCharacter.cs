
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField]
    private CharacterMovement _movement;

    [SerializeField]
    private PlayerCharacterStamina _stamina;

    [SerializeField]
    private InventoryManager _inventory;

    [SerializeField]
    private CameraManager _camera;

    public CharacterMovement Movement => _movement;
    public PlayerCharacterStamina Stamina => _stamina;
    public InventoryManager Inventory => _inventory;
    public CameraManager Camera => _camera;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
