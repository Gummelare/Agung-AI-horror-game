using UnityEngine;

public class DisplayCursor : MonoBehaviour
{
    public void showCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
