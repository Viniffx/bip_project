using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class EditorUIFactory
{
    public static GameObject CriarObjetoUI(string name, Transform parent, params Type[] components)
    {
        Type[] types = new Type[components.Length + 1];
        types[0] = typeof(RectTransform);
        Array.Copy(components, 0, types, 1, components.Length);

        GameObject child = new GameObject(name, types);
        Undo.RegisterCreatedObjectUndo(child, "Criar " + name);
        Undo.SetTransformParent(child.transform, parent, "Organizar " + name);
        return child;
    }

    public static GameObject CriarObjetoRaiz(string name, params Type[] components)
    {
        GameObject root = new GameObject(name, components);
        Undo.RegisterCreatedObjectUndo(root, "Criar " + name);
        return root;
    }

    public static TextMeshProUGUI CriarTexto(
        string objectName,
        Transform parent,
        TMP_FontAsset font,
        string content,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        FontStyles style,
        Vector2 position,
        Vector2 size)
    {
        GameObject textObject = CriarObjetoUI(
            objectName,
            parent,
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        DefinirRectCentral(rect, position, size);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        return text;
    }

    public static Image CriarImagem(
        string name,
        Transform parent,
        Color color,
        bool stretch,
        Vector2 position,
        Vector2 size)
    {
        GameObject imageObject = CriarObjetoUI(name, parent, typeof(Image));
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        if (stretch)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        else
        {
            DefinirRectCentral(rect, position, size);
        }

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static Button CriarBotao(
        Transform parent,
        string name,
        string label,
        TMP_FontAsset font,
        Color color,
        Color accentColor,
        Vector2 position,
        Vector2 size,
        float fontSize = 24f)
    {
        GameObject buttonObject = CriarObjetoUI(name, parent, typeof(Image), typeof(Button));
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        DefinirRectCentral(buttonRect, position, size);

        Image image = buttonObject.GetComponent<Image>();
        image.color = color;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, accentColor, 0.22f);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = Color.Lerp(color, Color.black, 0.25f);
        colors.disabledColor = new Color(color.r, color.g, color.b, 0.45f);
        colors.colorMultiplier = 1f;
        button.colors = colors;

        TextMeshProUGUI text = CriarTexto(label, buttonObject.transform, font, label, fontSize,
            Color.white, TextAlignmentOptions.Center, FontStyles.Bold, Vector2.zero, Vector2.zero);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(12f, 0f);
        text.rectTransform.offsetMax = new Vector2(-12f, 0f);
        return button;
    }

    public static void DefinirRectCentral(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
