using UnityEngine;
using System.Reflection;

[ExecuteAlways]
public class VignetteController : MonoBehaviour
{
    [Header("Vignette Settings")]
    [Range(0f, 1f)]
    public float intensity = 0f;
    
    [Range(0f, 1f)]
    public float smoothness = 0.5f;
    
    public Color color = Color.black;
    
    public Vector2 center = new Vector2(0.5f, 0.5f);
    
    private Component volume;
    private object vignette;
    private FieldInfo intensityField;
    private FieldInfo smoothnessField;
    private FieldInfo colorField;
    private FieldInfo centerField;
    private bool initialized = false;
    
    void OnEnable()
    {
        Initialize();
    }
    
    void Initialize()
    {
        initialized = false;
        
        // Volume 컴포넌트 찾기
        var volumeType = System.Type.GetType("UnityEngine.Rendering.Volume, Unity.RenderPipelines.Core.Runtime");
        if (volumeType == null)
        {
            Debug.LogError("VignetteController: Volume type not found.");
            return;
        }
        
        volume = GetComponent(volumeType);
        if (volume == null)
        {
            Debug.LogError("VignetteController: Volume component not found on this GameObject.");
            return;
        }
        
        // Profile 가져오기
        var profileProp = volumeType.GetProperty("profile");
        var profile = profileProp?.GetValue(volume);
        
        if (profile == null)
        {
            Debug.LogError("VignetteController: Volume Profile is null.");
            return;
        }
        
        // Vignette 타입 찾기
        var vignetteType = System.Type.GetType("UnityEngine.Rendering.Universal.Vignette, Unity.RenderPipelines.Universal.Runtime");
        if (vignetteType == null)
        {
            Debug.LogError("VignetteController: Vignette type not found.");
            return;
        }
        
        // TryGet 메서드 찾기 (제네릭 메서드 중 파라미터 1개짜리)
        var methods = profile.GetType().GetMethods();
        MethodInfo tryGetMethod = null;
        foreach (var method in methods)
        {
            if (method.Name == "TryGet" && method.IsGenericMethod && method.GetParameters().Length == 1)
            {
                tryGetMethod = method;
                break;
            }
        }
        
        if (tryGetMethod == null)
        {
            Debug.LogError("VignetteController: TryGet method not found.");
            return;
        }
        
        var genericTryGet = tryGetMethod.MakeGenericMethod(vignetteType);
        var parameters = new object[] { null };
        bool found = (bool)genericTryGet.Invoke(profile, parameters);
        
        if (found)
        {
            vignette = parameters[0];
            
            // 필드 캐싱
            intensityField = vignetteType.GetField("intensity");
            smoothnessField = vignetteType.GetField("smoothness");
            colorField = vignetteType.GetField("color");
            centerField = vignetteType.GetField("center");
            
            initialized = true;
            Debug.Log("VignetteController: Initialized successfully!");
        }
        else
        {
            Debug.LogWarning("VignetteController: Vignette not found in Volume Profile. Add Vignette override.");
        }
    }
    
    void Update()
    {
        if (!initialized)
        {
            return;
        }
        
        if (vignette == null) return;
        
        SetValue(intensityField, intensity);
        SetValue(smoothnessField, smoothness);
        SetValue(colorField, color);
        SetValue(centerField, center);
    }
    
    void SetValue<T>(FieldInfo field, T value)
    {
        if (field == null) return;
        
        var param = field.GetValue(vignette);
        if (param == null) return;
        
        var paramType = param.GetType();
        var overrideStateProp = paramType.GetProperty("overrideState");
        var valueProp = paramType.GetProperty("value");
        
        overrideStateProp?.SetValue(param, true);
        valueProp?.SetValue(param, value);
    }
}