using UnityEngine;

public class CursorManager : MonoBehaviour
{

    public Texture2D cursorTex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Cursor.SetCursor(cursorTex, Vector2.zero, CursorMode.ForceSoftware);
    }


}
