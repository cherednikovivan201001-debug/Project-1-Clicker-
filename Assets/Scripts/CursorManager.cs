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

    private static Texture2D activePointer;

    public Texture2D Preview(CursorType cursorType)
    {
        return cursorType switch
        {
            CursorType.Green => _greenCursor,
            CursorType.Blue => _blueCursor,
            CursorType.Purple => _purpleCursor,
            CursorType.Gold => _goldCursor,
            _ => _defaultCursor
        };
    }

    public void SetCursor(CursorType cursorType)
    {
        Apply(cursorType);
        PlayerPrefs.SetInt(CursorKey, (int)cursorType);
        PlayerPrefs.Save();
    }

    private void Start()
    {
        Apply((CursorType)Mathf.Clamp(PlayerPrefs.GetInt(CursorKey), 0, 4));
    }

    private void Apply(CursorType type)
    {
        var source = Preview(type);
        if (!source) return;
        // The source sprites have transparent margins and are GPU-only.
        const int size = 48;
        var previous = RenderTexture.active;
        var buffer = RenderTexture.GetTemporary(size, size, 0, RenderTextureFormat.ARGB32);
        var pointer = new Texture2D(size, size, TextureFormat.RGBA32, false);
        try
        {
            Graphics.Blit(source, buffer, Vector2.one * .76f, Vector2.one * .12f);
            RenderTexture.active = buffer;
            pointer.ReadPixels(new Rect(0, 0, size, size), 0, 0);
            pointer.Apply(false);
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(buffer);
        }

        var pixels = pointer.GetPixels32();
        int tip = System.Array.FindLastIndex(pixels, pixel => pixel.a > 135);
        var hotspot = tip < 0 ? Vector2.zero : new Vector2(tip % size, size - 1 - tip / size);
        Cursor.SetCursor(pointer, hotspot, CursorMode.Auto);
        if (activePointer) Destroy(activePointer);
        activePointer = pointer;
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
