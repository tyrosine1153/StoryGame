using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// 대화 흐름 중 인라인 이미지를 표시하는 위젯
    /// </summary>
    public class InlineImageWidget : MonoBehaviour
    {
        [SerializeField] private Image image;

        /// <summary>
        /// 인라인 이미지를 설정하고 표시합니다.
        /// </summary>
        /// <param name="sprite">표시할 스프라이트</param>
        public void Set(Sprite sprite)
        {
            if (image)
            {
                image.sprite = sprite;
                image.enabled = sprite;
            }
        }
    }
}
