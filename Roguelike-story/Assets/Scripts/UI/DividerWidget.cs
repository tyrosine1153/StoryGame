using UnityEngine;

namespace UI
{
    /// <summary>
    /// 대화 흐름 중 구분선을 표시하는 위젯
    /// </summary>
    public class DividerWidget : MonoBehaviour
    {
        /// <summary>
        /// 구분선 스타일을 설정합니다 (향후 확장).
        /// </summary>
        /// <param name="style">구분선 스타일 (solid/dotted/decorative 등)</param>
        public void SetStyle(string style = "solid")
        {
            // TODO: 구분선 스타일 적용 구현
            Debug.Log($"[DividerWidget] Style set to: {style}");
        }
    }
}
