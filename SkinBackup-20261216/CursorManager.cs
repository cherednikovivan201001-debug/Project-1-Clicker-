using UnityEngine;

public enum CursorType
{
    Default,
    Green,
    Blue,
    Purple,
    Gold
}

public class CursorManager : MonoBehaviour
{
    private const string CursorKey = "SelectedCursor";

    [SerializeField] private Texture2D _defaultCursor;
    [SerializeField] private Texture2D _greenCursor;
    [SerializeField] private Texture2D _blueCursor;
    [SerializeField] private Texture2D _purpleCursor;
    [SerializeField] private Texture2D _goldCursor;

    public void SetCursor(CursorType cursorType)
    {
        Texture2D cursorTexture = cursorType switch
        {
            CursorType.Default => _defaultCursor,
            CursorType.Green => _greenCursor,
            CursorType.Blue => _blueCursor,
            CursorType.Purple => _purpleCursor,
            CursorType.Gold => _goldCursor,
            _ => _defaultCursor
        };

        Cursor.SetCursor(cursorTexture, Vector2.zero, CursorMode.Auto);

        PlayerPrefs.SetInt(CursorKey, (int)cursorType);
    }

    private void Start()
    {
        int savedCursor = PlayerPrefs.GetInt(CursorKey, 0);
        SetCursor((CursorType)savedCursor);
    }
        
    public void SetDefaultCursor()
    {
        SetCursor(CursorType.Default);
    }

    public void SetGreenCursor()
    {
        SetCursor(CursorType.Green);
    }

    public void SetBlueCursor()
    {
        SetCursor(CursorType.Blue);
    }

    public void SetPurpleCursor()
    {
        SetCursor(CursorType.Purple);
    }

    public void SetGoldCursor()
    {
        SetCursor(CursorType.Gold);
    }
}