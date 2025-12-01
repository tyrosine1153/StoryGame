using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

[ExecuteAlways]
public class FloatingTextController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform containerRect;
    
    [Header("Default Settings")]
    [SerializeField] private TMP_FontAsset defaultFont;
    [SerializeField] private Sprite defaultBackground;
    
    [Header("Position Offsets")]
    [SerializeField] private float topY = 0.8f;
    [SerializeField] private float centerY = 0.5f;
    [SerializeField] private float bottomY = 0.2f;
    
    [Header("Background Padding")]
    [SerializeField] private Vector2 backgroundPadding = new Vector2(95f, 40f);

    private string currentText;
    private string displayedText;
    private float typingProgress = 1f;
    private RectTransform parentRect;
    private float specifiedWidth = 1018f; // 지정된 배경 너비
    private float specifiedHeight = 0f; // 지정된 배경 높이 (0이면 자동)
    private bool isWaitingForClick;
    private System.Action onClickCallback;
    
    private void Awake()
    {
        if (containerRect != null && containerRect.parent != null)
        {
            parentRect = containerRect.parent as RectTransform;
        }
    }
    
    public void SetText(string text)
    {
        currentText = text;
        UpdateDisplayedText();
    }
    
    public void SetTypingProgress(float progress)
    {
        typingProgress = Mathf.Clamp01(progress);
        UpdateDisplayedText();
    }
    
    private void UpdateDisplayedText()
    {
        if (textComponent == null || string.IsNullOrEmpty(currentText)) return;
        
        if (typingProgress >= 1f)
        {
            displayedText = currentText;
        }
        else
        {
            // 리치 텍스트 태그를 고려한 타이핑
            int visibleCount = Mathf.FloorToInt(GetPlainTextLength(currentText) * typingProgress);
            displayedText = GetPartialRichText(currentText, visibleCount);
        }
        
        textComponent.text = displayedText;
        
        // 배경 크기 조정
        UpdateBackgroundSize();
    }
    
    private int GetPlainTextLength(string richText)
    {
        // 간단한 태그 제거 (TMP 태그 형식)
        string plain = System.Text.RegularExpressions.Regex.Replace(richText, "<[^>]+>", "");
        return plain.Length;
    }
    
    private string GetPartialRichText(string richText, int visibleCount)
    {
        if (visibleCount <= 0) return "";
        
        System.Text.StringBuilder result = new System.Text.StringBuilder();
        int plainIndex = 0;
        int i = 0;
        
        while (i < richText.Length && plainIndex < visibleCount)
        {
            if (richText[i] == '<')
            {
                // 태그 찾기
                int endTag = richText.IndexOf('>', i);
                if (endTag != -1)
                {
                    result.Append(richText.Substring(i, endTag - i + 1));
                    i = endTag + 1;
                    continue;
                }
            }
            
            result.Append(richText[i]);
            plainIndex++;
            i++;
        }
        
        // 열린 태그 닫기 (간단한 처리)
        return result.ToString();
    }
    
    public void SetPosition(FloatingTextPosition preset, Vector2 customPos, Vector2 animOffset)
    {
        if (containerRect == null) return;

        // parentRect가 없으면 다시 찾기
        if (parentRect == null && containerRect.parent != null)
        {
            parentRect = containerRect.parent as RectTransform;
        }

        Vector2 anchorPos;

        switch (preset)
        {
            case FloatingTextPosition.Top:
                anchorPos = new Vector2(0.5f, topY);
                break;
            case FloatingTextPosition.Center:
                anchorPos = new Vector2(0.5f, centerY);
                break;
            case FloatingTextPosition.Bottom:
                anchorPos = new Vector2(0.5f, bottomY);
                break;
            case FloatingTextPosition.Custom:
                anchorPos = customPos;
                break;
            default:
                anchorPos = new Vector2(0.5f, centerY);
                break;
        }

        containerRect.anchorMin = anchorPos;
        containerRect.anchorMax = anchorPos;
        containerRect.anchoredPosition = animOffset;
    }
    
    public void SetAlignment(TextAnchor alignment)
    {
        if (textComponent == null) return;
        
        switch (alignment)
        {
            case TextAnchor.UpperLeft:
            case TextAnchor.MiddleLeft:
            case TextAnchor.LowerLeft:
                textComponent.alignment = TextAlignmentOptions.Left;
                break;
            case TextAnchor.UpperCenter:
            case TextAnchor.MiddleCenter:
            case TextAnchor.LowerCenter:
                textComponent.alignment = TextAlignmentOptions.Center;
                break;
            case TextAnchor.UpperRight:
            case TextAnchor.MiddleRight:
            case TextAnchor.LowerRight:
                textComponent.alignment = TextAlignmentOptions.Right;
                break;
        }
    }
    
    public void SetFont(TMP_FontAsset font)
    {
        if (textComponent == null) return;
        textComponent.font = font != null ? font : defaultFont;
    }
    
    public void SetBackground(Sprite sprite, float width, float height)
    {
        if (backgroundImage == null) return;

        backgroundImage.sprite = sprite != null ? sprite : defaultBackground;
        specifiedWidth = width > 0f ? width : 1018f; // 기본값 1018
        specifiedHeight = height; // 0이면 자동
    }

    private void UpdateBackgroundSize()
    {
        if (containerRect == null || textComponent == null) return;

        // 텍스트 메시 강제 업데이트 (레이아웃 계산 전에 필요)
        textComponent.ForceMeshUpdate();

        // 캔버스 크기 (화면 바깥으로 나가지 않도록)
        float maxWidth = parentRect != null ? parentRect.rect.width : 1920f;
        float maxHeight = parentRect != null ? parentRect.rect.height : 1080f;

        // 텍스트 영역 너비로 높이 계산 (패딩 제외한 텍스트 영역)
        float textAreaWidth = specifiedWidth - backgroundPadding.x * 2f;
        Vector2 preferredSize = textComponent.GetPreferredValues(displayedText, textAreaWidth, 0f);

        var sizeDelta = containerRect.sizeDelta;

        // 너비: 지정값 또는 텍스트 필요 크기 중 큰 값 (최대 캔버스 너비)
        float neededWidth = preferredSize.x + backgroundPadding.x * 2f;
        sizeDelta.x = Mathf.Min(Mathf.Max(specifiedWidth, neededWidth), maxWidth);

        // 너비가 변경되었으면 새 너비로 높이 재계산
        if (sizeDelta.x != specifiedWidth)
        {
            textAreaWidth = sizeDelta.x - backgroundPadding.x * 2f;
            preferredSize = textComponent.GetPreferredValues(displayedText, textAreaWidth, 0f);
        }

        // 높이: 지정값 또는 텍스트 필요 크기 중 큰 값 (최대 캔버스 높이)
        float neededHeight = preferredSize.y + backgroundPadding.y * 2f;
        if (specifiedHeight > 0f)
        {
            sizeDelta.y = Mathf.Min(Mathf.Max(specifiedHeight, neededHeight), maxHeight);
        }
        else
        {
            sizeDelta.y = Mathf.Min(neededHeight, maxHeight);
        }

        containerRect.sizeDelta = sizeDelta;
    }
    
    public void SetAlpha(float alpha)
    {
        if (canvasGroup == null) return;
        canvasGroup.alpha = alpha;
    }
    
    public void SetVisible(bool visible)
    {
        if (canvasGroup == null) return;

        canvasGroup.alpha = visible ? canvasGroup.alpha : 0f;
        canvasGroup.blocksRaycasts = visible;
        canvasGroup.interactable = visible;
    }

    public void SetWaitingForClick(bool waiting, System.Action callback)
    {
        isWaitingForClick = waiting;
        onClickCallback = callback;
    }

    private void Update()
    {
        if (!isWaitingForClick) return;

        // 클릭 또는 터치 감지 (Input System)
        bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool enterPressed = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
        bool touched = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;

        if (clicked || spacePressed || enterPressed || touched)
        {
            isWaitingForClick = false;
            onClickCallback?.Invoke();
            onClickCallback = null;
        }
    }
}