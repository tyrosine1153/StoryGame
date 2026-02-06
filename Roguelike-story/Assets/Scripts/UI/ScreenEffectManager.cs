using UnityEngine;
using System.Collections;

namespace UI
{
    /// <summary>
    /// 화면 연출 효과를 관리하는 매니저
    /// </summary>
    public class ScreenEffectManager : MonoBehaviour
    {
        [Header("Flash Effect")]
        [SerializeField] private CanvasGroup flashOverlay;
        [SerializeField] private float flashDuration = 0.3f;

        [Header("Shake Effect")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float shakeDuration = 0.5f;
        [SerializeField] private float shakeIntensity = 0.5f;

        /// <summary>
        /// 화면 연출 효과를 재생합니다.
        /// </summary>
        /// <param name="effectKey">효과 키 (flash/shake/fade 등)</param>
        public void PlayEffect(string effectKey)
        {
            switch (effectKey.ToLower())
            {
                case "flash":
                    // StartCoroutine(FlashEffect());
                    Debug.Log("  -> Flash effect triggered (not implemented)");
                    break;

                case "shake":
                    // StartCoroutine(ShakeEffect());
                    Debug.Log("  -> Shake effect triggered (not implemented)");
                    break;

                case "fade":
                case "fadein":
                case "fadeout":
                    // StartCoroutine(FadeEffect(effectKey));
                    Debug.Log($"  -> {effectKey} effect triggered (not implemented)");
                    break;

                default:
                    Debug.LogWarning($"  -> Unknown effect: {effectKey}");
                    break;
            }
        }

        /// <summary>
        /// 플래시 효과 코루틴 (향후 구현).
        /// </summary>
        /// <returns>코루틴</returns>
        private IEnumerator FlashEffect()
        {
            // TODO: 화면 플래시 효과 구현
            // - flashOverlay.alpha를 빠르게 1 → 0으로 변경
            // - 흰색 또는 특정 색상으로 화면 전체 덮기

            yield return null; // 임시
        }

        /// <summary>
        /// 화면 흔들림 효과 코루틴 (향후 구현).
        /// </summary>
        /// <returns>코루틴</returns>
        private IEnumerator ShakeEffect()
        {
            // TODO: 카메라 흔들림 효과 구현
            // - cameraTransform.localPosition을 랜덤하게 이동
            // - shakeDuration 동안 shakeIntensity 강도로 흔들기
            // - 원래 위치로 복귀

            yield return null; // 임시
        }

        /// <summary>
        /// 페이드 효과 코루틴 (향후 구현).
        /// </summary>
        /// <param name="effectKey">페이드 타입 (fadein/fadeout)</param>
        /// <returns>코루틴</returns>
        private IEnumerator FadeEffect(string effectKey)
        {
            // TODO: 페이드 인/아웃 효과 구현
            // - CanvasGroup을 사용하여 화면 전체 페이드
            // - fadein: alpha 0 → 1
            // - fadeout: alpha 1 → 0

            yield return null; // 임시
        }
    }
}
