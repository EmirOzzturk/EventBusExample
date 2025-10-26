using UnityEngine;
using UnityEngine.InputSystem;

public class DraggableObject : MonoBehaviour
{
    // Inspector'dan atama yapmak için (Mouse/Touch pozisyonu için)
    [SerializeField]
    private InputActionReference pointerPositionAction; 
    
    // Inspector'dan atama yapmak için (Sol Tık/Parmak Basma için)
    [SerializeField]
    private InputActionReference clickAction; 

    private Vector3 offset;
    private Camera mainCamera;
    private bool isDragging = false;

    void OnEnable()
    {
        mainCamera = Camera.main;

        // Kontrolün dinlenmeye başlanması (Aktif hale getirme)
        clickAction.action.Enable();
        pointerPositionAction.action.Enable();

        // Basma (Press) ve Bırakma (Release) olaylarına abone olma
        clickAction.action.performed += OnClickDown;
        clickAction.action.canceled += OnClickUp;
    }
    private void OnDisable()
    {
        // Abone olunan olaylardan ayrılmayı unutmayın!
        clickAction.action.performed -= OnClickDown;
        clickAction.action.canceled -= OnClickUp;
    }

    // Tıklama Başladığında (Press)
    private void OnClickDown(InputAction.CallbackContext context)
    {
        // Fare pozisyonunu al
        Vector2 screenPosition = pointerPositionAction.action.ReadValue<Vector2>();
        
        // Ekran pozisyonunu dünya pozisyonuna çevir
        Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        // Tıklama, bu objenin Collider2D'si içinde mi kontrol et
        if (GetComponent<Collider2D>().OverlapPoint(worldPosition))
        {
            isDragging = true;
            // Sürüklemeyi yumuşatmak için offset hesapla
            offset = transform.position - (Vector3)worldPosition;
        }
    }

    // Tıklama Bırakıldığında (Release)
    private void OnClickUp(InputAction.CallbackContext context)
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            // Sürükleme sırasında farenin/parmağın anlık pozisyonunu al
            Vector2 screenPosition = pointerPositionAction.action.ReadValue<Vector2>();
            Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
            
            // Objeyi yeni pozisyona taşı (offset'i ekleyerek)
            transform.position = (Vector3)worldPosition + offset;
        }
    }
}