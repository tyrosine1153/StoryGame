using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using UI;
using UnityEngine.EventSystems;

public class StoryUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Refs")]
    [SerializeField] protected Image background;

    [SerializeField] private Transform contentsRoot;
    [SerializeField] private MultipleChoiceLineWidget choiceLinePrefab;

    [SerializeField] protected TextLineWidget narratorTextPrefab;
    [SerializeField] protected TextLineWidget meBubbleTextPrefab;
    [SerializeField] protected TextLineWidget otherBubbleTextPrefab;
    [SerializeField] protected ChapterTitleWidget chapterTitlePrefab;
    [SerializeField] protected DividerWidget dividerPrefab;
    [SerializeField] protected InlineImageWidget inlineImagePrefab;

    [SerializeField] protected Button nextButton; // "다음" 버튼(전체 화면 터치와 동일 동작)

    protected StoryRunner _runner;
    protected GameState _state;
    protected IExpressionEvaluator _evaluator;
    private DialogueNode _currentDialogue;

    private int _lineIndex = -1; // 현재 DialogueNode 내 출력한 마지막 인덱스
    private TextLineWidget _currentTextLine;
    private string _lastSpeaker = null;

    // 리소스 캐싱 (반복 로드 방지)
    protected readonly SpriteCache _sprites = new();

    /// <summary>
    /// StoryUI를 초기화합니다 (외부에서 호출 가능).
    /// </summary>
    public void Initialize(StoryRunner runner, GameState state, IExpressionEvaluator evaluator)
    {
        if (_runner != null)
        {
            _runner.OnNodeEnter -= HandleNode;
            _runner.OnEnd -= HandleEnd;
        }

        _state = state;
        _evaluator = evaluator;

        _runner = runner;
        _runner.OnNodeEnter += HandleNode;
        _runner.OnEnd += HandleEnd;

        if (nextButton) nextButton.onClick.AddListener(OnNextRequested);

        ClearContents();
        if (background) background.gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 전체 화면 탭 → 다음
        OnNextRequested();
    }

    protected void OnNextRequested()
    {
        if (_currentDialogue != null)
        {
            // 대사 한 줄씩 진행
            if (TryAdvanceLine(_currentDialogue)) return;

            // 대사 끝 → 다음 노드
            _currentDialogue = null;
            _runner.Next();
            return;
        }

        // 대사 중이 아니면(선택지/세트/분기 등) Runner에게 Next 위임
        _runner.Next();
    }

    protected void HandleNode(StoryNode node)
    {
        _currentDialogue = null;
        _lineIndex = -1;
        _currentTextLine = null;
        _lastSpeaker = null;

        switch (node)
        {
            case DialogueNode d:
                _currentDialogue = d;
                TryAdvanceLine(d); // 첫 줄 즉시 출력
                break;

            case MultipleChoiceNode m:
                var choiceLine = Instantiate(choiceLinePrefab, contentsRoot);

                var questionText = string.Empty;
                if (!string.IsNullOrEmpty(m.questionText))
                {
                    questionText = _evaluator.Interpolate(m.questionText, _state);
                }

                var choiceLineData = new List<MultipleChoiceLineWidget.MultipleChoiceLineData>();
                for (int i = 0; i < m.choices.Count; i++)
                {
                    var choice = m.choices[i];
                    // 선택지 텍스트에도 변수 치환 적용
                    var interpolatedChoiceText = _evaluator.Interpolate(choice.text, _state);
                    bool isEnabled = IsChoiceEnabled(choice);

                    var i1 = i; // 클로저 캡처 문제 해결용 임시 변수
                    choiceLineData.Add(new MultipleChoiceLineWidget.MultipleChoiceLineData
                    {
                        ChoiceText = interpolatedChoiceText,
                        ChoiceEnabled = isEnabled,
                        ChoiceAction = () =>
                        {
                            _runner.Choose(i1);
                            choiceLine.DisableAllButtons();
                        }
                    });
                }
                
                choiceLine.Set(questionText, choiceLineData);

                break;

            case SetVariableNode:
            case IfNode:
                _runner.Next();
                break;

            case EndNode:
                HandleEnd();
                break;
        }
    }

    protected bool TryAdvanceLine(DialogueNode d)
    {
        if (d.contents == null || d.contents.Count == 0) return false;
        if (_lineIndex + 1 >= d.contents.Count) return false;

        _lineIndex++;
        var line = d.contents[_lineIndex];

        // 다형성 패턴 매칭: 각 DialogueLine 타입별 처리
        switch (line)
        {
            case TextLine textLine:
                var interpolatedText = _evaluator.Interpolate(textLine.text, _state);
                var portraitKey = textLine.portrait;

                // 같은 화자 연속 → 기존 텍스트 라인에 추가
                if (portraitKey == _lastSpeaker && _currentTextLine)
                {
                    _currentTextLine.AddText(interpolatedText); // Todo : 텍스트가 넘치면 새 라인 생성
                    break;
                }

                if (string.IsNullOrEmpty(portraitKey) || portraitKey == "narrator")
                {
                    var lineWidget = Instantiate(narratorTextPrefab, contentsRoot);
                    lineWidget.Set(null, null, interpolatedText);
                    _currentTextLine = lineWidget;
                }
                else if (portraitKey == "player")
                {
                    var lineWidget = Instantiate(meBubbleTextPrefab, contentsRoot);
                    lineWidget.Set(null, null, interpolatedText);
                    _currentTextLine = lineWidget;
                }
                else
                {
                    var portrait = _sprites.LoadPortrait(portraitKey);
                    var lineWidget = Instantiate(otherBubbleTextPrefab, contentsRoot);
                    lineWidget.Set(portrait, portraitKey, interpolatedText);  // Todo : 이름도 치환 필요
                    _currentTextLine = lineWidget;
                }

                _lastSpeaker = portraitKey;
                break;

            case ChapterLine chapterLine:
                var interpolatedTitle = _evaluator.Interpolate(chapterLine.title, _state);
                var titleWidget = Instantiate(chapterTitlePrefab, contentsRoot);
                titleWidget.Set(interpolatedTitle);
                break;

            case BackgroundLine backgroundLine:
                if (background)
                {
                    background.sprite = _sprites.LoadBackground(backgroundLine.imageKey);
                    background.gameObject.SetActive(background.sprite);
                }
                break;

            case ImageLine imageLine:
                var inlineSprite = _sprites.LoadInlineImage(imageLine.imageKey);
                var imageWidget = Instantiate(inlineImagePrefab, contentsRoot);
                imageWidget.Set(inlineSprite);
                break;

            case EffectLine effectLine:
                // TODO: 화면 연출 효과 구현 (스펙 미정)
                // 예: CameraShake, ScreenFlash, FadeIn/Out 등
                // 실제 구현 시:
                // if (screenEffectManager != null)
                // {
                //     screenEffectManager.PlayEffect(effectKey);
                // }
                break;

            case DividerLine dividerLine:
                // TODO: 구분선 위젯 생성 및 표시 구현 (스펙 미정)
                var divider = Instantiate(dividerPrefab, contentsRoot);
                // divider.SetStyle();
                break;

            default:
                Debug.LogWarning($"Unknown DialogueLine type: {line.GetType().Name}");
                break;
        }

        return true;
    }

    /// <summary>
    /// 선택지가 조건을 만족하는지 확인합니다.
    /// </summary>
    /// <param name="choice">확인할 선택지</param>
    /// <returns>조건을 만족하면 true, 아니면 false</returns>
    protected bool IsChoiceEnabled(MultipleChoiceNode.Choice choice)
    {
        if (choice.conditions == null || choice.conditions.Count == 0)
        {
            return true; // 조건이 없으면 항상 활성화
        }

        // 모든 조건이 참이어야 함
        return choice.conditions.All(condition => _evaluator.Evaluate(condition, _runner.State));
    }

    private void ClearContents()
    {
        for (int i = contentsRoot.childCount - 1; i >= 0; i--)
            Destroy(contentsRoot.GetChild(i).gameObject);
    }

    protected void HandleEnd()
    {
        Debug.Log("스토리 종료");
        // 엔딩 화면, 메인으로 등
    }

    /// <summary>
    /// 컴포넌트 파괴 시 이벤트 구독 해제 (메모리 누수 방지)
    /// </summary>
    private void OnDestroy()
    {
        if (_runner != null)
        {
            _runner.OnNodeEnter -= HandleNode;
            _runner.OnEnd -= HandleEnd;
        }

        if (nextButton) nextButton.onClick.RemoveListener(OnNextRequested);
    }
}
