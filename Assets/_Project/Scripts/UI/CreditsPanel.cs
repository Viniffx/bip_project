using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CreditsPanel : MonoBehaviour
{
    [Header("Dados")]
    public CreditsData creditsData;
    public MainMenuController menuController;

    [Header("Interface")]
    public TMP_Text creditsText;
    public ScrollRect scrollRect;

    [Header("Rolagem")]
    [Tooltip("Velocidade da rolagem em pixels por segundo.")]
    [Min(0f)] public float scrollSpeed = 24f;

    private Coroutine scrollingRoutine;

    private void OnEnable()
    {
        MontarTexto();

        if (scrollRect == null)
            return;

        scrollRect.velocity = Vector2.zero;
        scrollRect.verticalNormalizedPosition = 1f;
        scrollingRoutine = StartCoroutine(RolarCreditos());
    }

    private void OnDisable()
    {
        if (scrollingRoutine == null)
            return;

        StopCoroutine(scrollingRoutine);
        scrollingRoutine = null;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame &&
            menuController != null)
        {
            menuController.CloseCredits();
        }
    }

    private void MontarTexto()
    {
        if (creditsText == null)
            return;

        StringBuilder text = new StringBuilder();
        if (creditsData != null && creditsData.sections != null)
        {
            foreach (CreditsData.Section section in creditsData.sections)
            {
                if (section == null)
                    continue;

                if (!string.IsNullOrWhiteSpace(section.title))
                {
                    text.Append("<b><color=#37D3E8>")
                        .Append(EscaparRichText(section.title))
                        .AppendLine("</color></b>");
                }

                if (section.lines == null)
                    continue;

                foreach (string line in section.lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        text.AppendLine(EscaparRichText(line));
                }

                text.AppendLine();
            }
        }

        creditsText.text = text.ToString().TrimEnd();

        if (scrollRect != null && scrollRect.content != null)
        {
            Canvas.ForceUpdateCanvases();
            if (scrollRect.viewport != null)
            {
                Vector4 textMargin = creditsText.margin;
                textMargin.y = scrollRect.viewport.rect.height * 0.5f;
                creditsText.margin = textMargin;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            Canvas.ForceUpdateCanvases();
        }
    }

    private IEnumerator RolarCreditos()
    {
        yield return null;

        if (scrollRect == null || scrollRect.content == null || scrollRect.viewport == null)
        {
            scrollingRoutine = null;
            yield break;
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        Canvas.ForceUpdateCanvases();

        float scrollRange = scrollRect.content.rect.height - scrollRect.viewport.rect.height;
        if (scrollRange <= 0f || scrollSpeed <= 0f)
        {
            scrollRect.verticalNormalizedPosition = 1f;
            scrollingRoutine = null;
            yield break;
        }

        while (scrollRect.verticalNormalizedPosition > 0f)
        {
            float distance = scrollSpeed * Time.unscaledDeltaTime / scrollRange;
            scrollRect.verticalNormalizedPosition = Mathf.MoveTowards(
                scrollRect.verticalNormalizedPosition,
                0f,
                distance);

            yield return null;
        }

        scrollingRoutine = null;
    }

    private static string EscaparRichText(string value)
    {
        return value.Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }
}
