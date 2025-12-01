using UnityEngine;
using UnityEngine.Playables;

public class FloatingTextMixerBehaviour : PlayableBehaviour
{
    private FloatingTextController controller;
    private bool wasActive;
    private bool isWaitingForClick;
    private PlayableDirector director;
    private double clipEndTime;
    
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        controller = playerData as FloatingTextController;
        if (controller == null) return;
        
        int inputCount = playable.GetInputCount();
        
        float totalWeight = 0f;
        FloatingTextBehaviour currentBehaviour = null;
        float currentWeight = 0f;
        float currentTime = 0f;
        float currentDuration = 0f;
        
        // 가장 가중치가 높은 클립 찾기
        for (int i = 0; i < inputCount; i++)
        {
            float inputWeight = playable.GetInputWeight(i);
            if (inputWeight > 0f)
            {
                totalWeight += inputWeight;
                
                var inputPlayable = (ScriptPlayable<FloatingTextBehaviour>)playable.GetInput(i);
                var behaviour = inputPlayable.GetBehaviour();
                
                if (inputWeight > currentWeight)
                {
                    currentWeight = inputWeight;
                    currentBehaviour = behaviour;
                    currentTime = (float)inputPlayable.GetTime();
                    currentDuration = (float)inputPlayable.GetDuration();
                }
            }
        }
        
        // 활성화된 클립이 있으면 표시
        if (totalWeight > 0f && currentBehaviour != null)
        {
            wasActive = true;
            
            // 페이드 계산
            float fadeIn = currentBehaviour.fadeInDuration;
            float fadeOut = currentBehaviour.fadeOutDuration;
            float alpha = 1f;
            
            // 페이드 인
            if (currentTime < fadeIn && fadeIn > 0f)
            {
                alpha = currentTime / fadeIn;
            }
            // 페이드 아웃
            else if (currentTime > currentDuration - fadeOut && fadeOut > 0f)
            {
                alpha = (currentDuration - currentTime) / fadeOut;
            }
            
            alpha = Mathf.Clamp01(alpha) * currentWeight;
            
            // 애니메이션 위치 계산
            Vector2 animOffset = CalculateAnimationOffset(
                currentBehaviour.animationType, 
                currentTime, 
                currentDuration,
                fadeIn,
                fadeOut
            );
            
            // 컨트롤러에 적용 (배경 설정을 텍스트보다 먼저 해야 크기 계산이 정확함)
            controller.SetBackground(currentBehaviour.backgroundImage, currentBehaviour.backgroundWidth, currentBehaviour.backgroundHeight);
            controller.SetText(currentBehaviour.text);
            controller.SetPosition(currentBehaviour.positionPreset, currentBehaviour.customPosition, animOffset);
            controller.SetAlignment(currentBehaviour.textAlignment);
            controller.SetFont(currentBehaviour.font);
            controller.SetAlpha(alpha);
            controller.SetVisible(true);
            
            // 타이핑 애니메이션
            if (currentBehaviour.animationType == FloatingTextAnimation.Typing)
            {
                float typingProgress = fadeIn > 0f ? Mathf.Clamp01(currentTime / fadeIn) : 1f;
                controller.SetTypingProgress(typingProgress);
            }
            else
            {
                controller.SetTypingProgress(1f);
            }

            // 클릭 대기 모드 처리
            if (currentBehaviour.advanceMode == FloatingTextAdvanceMode.WaitForClick)
            {
                // 페이드인 완료 후 ~ 페이드아웃 시작 전까지만 클릭 대기
                float fadeOutStart = currentDuration - fadeOut;
                bool shouldWait = currentTime >= fadeIn && currentTime < fadeOutStart && !isWaitingForClick;

                if (shouldWait && director != null)
                {
                    isWaitingForClick = true;
                    // 페이드 아웃 시작 시점 저장
                    clipEndTime = director.time + (fadeOutStart - currentTime);
                    // 타임라인 일시정지
                    director.Pause();
                    controller.SetWaitingForClick(true, OnClickAdvance);
                }
            }
        }
        else if (wasActive)
        {
            wasActive = false;
            isWaitingForClick = false;
            controller.SetVisible(false);
            controller.SetWaitingForClick(false, null);
        }
    }

    private void OnClickAdvance()
    {
        isWaitingForClick = false;
        if (director != null)
        {
            // fadeOut 시작 지점으로 이동 후 재생
            director.time = clipEndTime;
            director.Resume();
        }
    }

    public void SetDirector(PlayableDirector dir)
    {
        director = dir;
    }
    
    private Vector2 CalculateAnimationOffset(FloatingTextAnimation animType, float time, float duration, float fadeIn, float fadeOut)
    {
        float slideDistance = 100f;
        Vector2 offset = Vector2.zero;
        
        switch (animType)
        {
            case FloatingTextAnimation.SlideUp:
                if (time < fadeIn && fadeIn > 0f)
                    offset.y = -slideDistance * (1f - time / fadeIn);
                else if (time > duration - fadeOut && fadeOut > 0f)
                    offset.y = slideDistance * (1f - (duration - time) / fadeOut);
                break;
                
            case FloatingTextAnimation.SlideDown:
                if (time < fadeIn && fadeIn > 0f)
                    offset.y = slideDistance * (1f - time / fadeIn);
                else if (time > duration - fadeOut && fadeOut > 0f)
                    offset.y = -slideDistance * (1f - (duration - time) / fadeOut);
                break;
                
            case FloatingTextAnimation.SlideLeft:
                if (time < fadeIn && fadeIn > 0f)
                    offset.x = slideDistance * (1f - time / fadeIn);
                else if (time > duration - fadeOut && fadeOut > 0f)
                    offset.x = -slideDistance * (1f - (duration - time) / fadeOut);
                break;
                
            case FloatingTextAnimation.SlideRight:
                if (time < fadeIn && fadeIn > 0f)
                    offset.x = -slideDistance * (1f - time / fadeIn);
                else if (time > duration - fadeOut && fadeOut > 0f)
                    offset.x = slideDistance * (1f - (duration - time) / fadeOut);
                break;
        }
        
        return offset;
    }
    
    public override void OnPlayableDestroy(Playable playable)
    {
        if (controller != null)
        {
            controller.SetVisible(false);
        }
    }
}