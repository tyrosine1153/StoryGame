using UnityEngine;
using System.Reflection;

[ExecuteAlways]
public class ColorAdjustmentsController : MonoBehaviour
{
    [Header("Color Adjustments Settings")]
    [Range(-100f, 100f)]
    public float postExposure = 0f;
    
    [Range(-100f, 100f)]
    public float contrast = 0f;
    
    public Color colorFilter = Color.white;
    
    [Range(-180f, 180f)]
    public float hueShift = 0f;
    
    [Range(-100f, 100f)]
    public float saturation = 0f;
    
    private Component volume;
    private object colorAdjustments;
    private FieldInfo postExposureField;
    private FieldInfo contrastField;
    private FieldInfo colorFilterField;
    private FieldInfo hueShiftField;
    private FieldInfo saturationField;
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
            Debug.LogError("ColorAdjustmentsController: Volume type not found.");
            return;
        }
        
        volume = GetComponent(volumeType);
        if (volume == null)
        {
            Debug.LogError("ColorAdjustmentsController: Volume component not found on this GameObject.");
            return;
        }
        
        // Profile 가져오기
        var profileProp = volumeType.GetProperty("profile");
        var profile = profileProp?.GetValue(volume);
        
        if (profile == null)
        {
            Debug.LogError("ColorAdjustmentsController: Volume Profile is null.");
            return;
        }
        
        // ColorAdjustments 타입 찾기
        var colorAdjustmentsType = System.Type.GetType("UnityEngine.Rendering.Universal.ColorAdjustments, Unity.RenderPipelines.Universal.Runtime");
        if (colorAdjustmentsType == null)
        {
            Debug.LogError("ColorAdjustmentsController: ColorAdjustments type not found.");
            return;
        }
        
        // TryGet 메서드 찾기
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
            Debug.LogError("ColorAdjustmentsController: TryGet method not found.");
            return;
        }
        
        var genericTryGet = tryGetMethod.MakeGenericMethod(colorAdjustmentsType);
        var parameters = new object[] { null };
        bool found = (bool)genericTryGet.Invoke(profile, parameters);
        
        if (found)
        {
            colorAdjustments = parameters[0];
            
            // 필드 캐싱
            postExposureField = colorAdjustmentsType.GetField("postExposure");
            contrastField = colorAdjustmentsType.GetField("contrast");
            colorFilterField = colorAdjustmentsType.GetField("colorFilter");
            hueShiftField = colorAdjustmentsType.GetField("hueShift");
            saturationField = colorAdjustmentsType.GetField("saturation");
            
            initialized = true;
            Debug.Log("ColorAdjustmentsController: Initialized successfully!");
        }
        else
        {
            Debug.LogWarning("ColorAdjustmentsController: ColorAdjustments not found in Volume Profile. Add Color Adjustments override.");
        }
    }
    
    void Update()
    {
        if (!initialized)
        {
            return;
        }
        
        if (colorAdjustments == null) return;
        
        SetValue(postExposureField, postExposure);
        SetValue(contrastField, contrast);
        SetValue(colorFilterField, colorFilter);
        SetValue(hueShiftField, hueShift);
        SetValue(saturationField, saturation);
    }
    
    void SetValue<T>(FieldInfo field, T value)
    {
        if (field == null) return;
        
        var param = field.GetValue(colorAdjustments);
        if (param == null) return;
        
        var paramType = param.GetType();
        var overrideStateProp = paramType.GetProperty("overrideState");
        var valueProp = paramType.GetProperty("value");
        
        overrideStateProp?.SetValue(param, true);
        valueProp?.SetValue(param, value);
    }
}