using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class StoryUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Refs")]
    [SerializeField] private TMP_Text chapterTitle;  // 원하면 repo에서 Title 꺼내 뿌려도 됨
    [SerializeField] private Image background;
    [SerializeField] private Transform dialogueRoot;
    [SerializeField] private DialogueLineWidget linePrefab;
    [SerializeField] private Transform choicesRoot;
    [SerializeField] private Button choiceButtonPrefab;
    [SerializeField] private Button nextButton; // "다음" 버튼(전체 화면 터치와 동일 동작)

    private StoryRunner _runner;
    private DialogueNode _currentDialogue;
    private int _lineIndex = -1; // 현재 DialogueNode 내 출력한 마지막 인덱스

    void Start()
    {
        var state = new GameState();
        var repo = new JsonStoryRepository();        // 아래 예시 제공
        var eval = new SimpleExpressionEvaluator();  // 아래 예시 제공

        _runner = new StoryRunner(state, repo, eval);
        _runner.OnNodeEnter += HandleNode;
        _runner.OnEnd += HandleEnd;

        if (nextButton) nextButton.onClick.AddListener(OnNextRequested);

        _runner.StartChapter("CH1");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 전체 화면 탭 → 다음
        OnNextRequested();
    }

    private void OnNextRequested()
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

    private void HandleNode(StoryNode node)
    {
        // 리셋
        foreach (Transform c in dialogueRoot) Destroy(c.gameObject);
        foreach (Transform c in choicesRoot) Destroy(c.gameObject);
        _currentDialogue = null;
        _lineIndex = -1;

        switch (node)
        {
            case DialogueNode d:
                ApplyBackground(d.backgroundImage);
                _currentDialogue = d;
                TryAdvanceLine(d); // 첫 줄 즉시 출력
                break;

            case MultipleChoiceNode m:
                // 질문문도 하나의 말풍선처럼
                if (!string.IsNullOrEmpty(m.questionText))
                {
                    var q = Instantiate(linePrefab, dialogueRoot);
                    q.Set(null, m.questionText);
                }

                for (int i = 0; i < m.choices.Count; i++)
                {
                    var choice = m.choices[i];
                    var btn = Instantiate(choiceButtonPrefab, choicesRoot);
                    btn.GetComponentInChildren<TMP_Text>().text = choice.text;

                    int index = i;
                    btn.onClick.AddListener(() => _runner.Choose(index));
                }
                break;

            case SetVariableNode:
            case IfNode:
                // 이 노드들은 UI 표시할 게 없으므로, OnNextRequested에서 runner.Next()가 처리
                // 혹은 여기서 바로 _runner.Next() 호출해도 됨(자동 진행).
                break;

            case EndNode:
                HandleEnd();
                break;
        }
    }

    private bool TryAdvanceLine(DialogueNode d)
    {
        if (d.texts == null || d.texts.Count == 0) return false;
        if (_lineIndex + 1 >= d.texts.Count) return false;

        _lineIndex++;
        var t = d.texts[_lineIndex];

        var w = Instantiate(linePrefab, dialogueRoot);
        w.Set(t.portrait, t.text);
        return true;
    }

    private void ApplyBackground(string key)
    {
        if (string.IsNullOrEmpty(key)) return;
        var sprite = Resources.Load<Sprite>($"Backgrounds/{key}");
        if (sprite != null) background.sprite = sprite;
    }

    private void HandleEnd()
    {
        Debug.Log("스토리 종료");
        // 엔딩 화면, 메인으로 등
    }
}
