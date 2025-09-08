using UnityEngine;

[RequireComponent(typeof(Renderer))]
[ExecuteInEditMode]
public class DonutShaderController : MonoBehaviour
{
    [SerializeField] private Material mSourceMaterial;

    [Header("Shader Properties")]
    [SerializeField] private float maxDistance = 0.5f;
    [SerializeField] private float pixelThickness = 3f;
    [SerializeField] private Color circleColor = Color.white;
    
    private Renderer objectRenderer;
    private Material materialInstance;
    
    // 쉐이더 프로퍼티 ID
    private static readonly int MaxDistID = Shader.PropertyToID("_MaxDist");
    private static readonly int PixelThicknessID = Shader.PropertyToID("_PixelThickness");
    private static readonly int ColorID = Shader.PropertyToID("_Color");
    
    private void Start()
    {
        InitializeComponents();
    }
    
    private void InitializeComponents()
    {
        if (objectRenderer == null)
        {
            objectRenderer = GetComponent<Renderer>();
        }
        materialInstance = new Material(mSourceMaterial);
        objectRenderer.material = materialInstance;

        if (materialInstance != null)
        {
            UpdateShaderProperties();
        }
    }
    
    private void OnValidate()
    {
        if (materialInstance == null)
        {
            InitializeComponents();
        }
        
        if (materialInstance != null)
        {
            UpdateShaderProperties();
        }
    }
    
    private void UpdateShaderProperties()
    {
        if (materialInstance == null) return;
        
        materialInstance.SetFloat(MaxDistID, maxDistance);
        materialInstance.SetFloat(PixelThicknessID, pixelThickness);
        materialInstance.SetColor(ColorID, circleColor);
    }
    
    public void SetMaxDistance(float value)
    {
        maxDistance = value;
        UpdateShaderProperties();
    }
    
    public void SetPixelThickness(float value)
    {
        pixelThickness = value;
        UpdateShaderProperties();
    }
    
    public void SetCircleColor(Color color)
    {
        circleColor = color;
        UpdateShaderProperties();
    }
    
    private void OnDestroy()
    {
        // Material Instance 정리
        if (materialInstance != null)
        {
            if (Application.isPlaying)
            {
                Destroy(materialInstance);
            }
            else
            {
                DestroyImmediate(materialInstance);
            }
        }
    }
}
