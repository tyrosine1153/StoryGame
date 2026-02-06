using UnityEngine;
using TMPro;

namespace UI
{
    /// <summary>
    /// 챕터 제목을 오버레이로 표시하는 패널
    /// </summary>
    public class ChapterTitleWidget : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;

        /// <summary>
        /// 챕터 제목을 표시합니다
        /// </summary>
        /// <param name="title">표시할 챕터 제목. 변수 보간, 로컬화된 문자열.</param>
        public void Set(string title)
        {
            if (titleText)
            {
                titleText.text = title;
            }
        }
    }
}
