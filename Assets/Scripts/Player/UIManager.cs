using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject mobileControlsPrefab;
    
    [Header("Settings")]
    [SerializeField] private bool autoCreateMobileUI = true;
    
    private GameObject mobileControlsInstance;
    
    void Start()
    {
        #if UNITY_IOS || UNITY_ANDROID
        if (autoCreateMobileUI && mobileControlsPrefab != null)
        {
            CreateMobileControls();
        }
        #endif
    }
    
    private void CreateMobileControls()
    {
        // Создаем Canvas если его нет
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("MobileCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Добавляем CanvasScaler для адаптации под разные экраны
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }
        
        // Создаем контролы
        mobileControlsInstance = Instantiate(mobileControlsPrefab, canvas.transform);
        
        // Настраиваем кнопки
        SetupMobileButtons();
    }
    
    private void SetupMobileButtons()
    {
        // Здесь можно настроить позиции кнопок и их внешний вид
        // Пример: кнопка прыжка в правом нижнем углу
        Button jumpButton = mobileControlsInstance.transform.Find("JumpButton")?.GetComponent<Button>();
        if (jumpButton != null)
        {
            RectTransform rect = jumpButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.85f, 0.1f);
            rect.anchorMax = new Vector2(0.95f, 0.3f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }
    }
    
    // Метод для переключения видимости контролов
    public void ToggleMobileControls(bool show)
    {
        if (mobileControlsInstance != null)
        {
            mobileControlsInstance.SetActive(show);
        }
    }
}