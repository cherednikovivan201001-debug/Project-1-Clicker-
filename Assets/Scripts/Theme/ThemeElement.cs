using UnityEngine;
using UnityEngine.UI;

public class ThemeElement : MonoBehaviour
{
    private Image _image;
    private Button _button;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _button = GetComponent<Button>();
    }

    public void ApplyTheme(Color color)
    {
        _image.color = color;

        if (_button != null)
        {
            ColorBlock colors = _button.colors;

            colors.normalColor = color;
            colors.highlightedColor = color * 1.15f;
            colors.pressedColor = color * 0.85f;
            colors.selectedColor = color;

            _button.colors = colors;
        }
    }
}