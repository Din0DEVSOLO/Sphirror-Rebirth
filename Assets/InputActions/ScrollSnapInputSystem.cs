using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ScrollSnapInputSystem : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float snapSpeed = 10f;

    private Controls controls;
    private float[] positions;
    private int currentPage;

    void Awake()
    {
        controls = new Controls();
    }

    void Start()
    {
        int pageCount = scrollRect.content.childCount;
        positions = new float[pageCount];
        float step = 1f / (pageCount - 1);

        for (int i = 0; i < pageCount; i++)
            positions[i] = step * i;
    }

    void OnEnable()
    {
        controls.UI.Enable();
        controls.UI.Scroll.performed += OnScroll;
    }

    void OnDisable()
    {
        controls.UI.Scroll.performed -= OnScroll;
        controls.UI.Disable();
    }

    private void OnScroll(InputAction.CallbackContext ctx)
    {
        Vector2 scrollValue = ctx.ReadValue<Vector2>();
        scrollRect.horizontalNormalizedPosition += scrollValue.y * 0.01f;
    }

    void Update()
    {
        if (!Mouse.current.leftButton.isPressed)
        {
            float nearest = float.MaxValue;
            for (int i = 0; i < positions.Length; i++)
            {
                float dist = Mathf.Abs(scrollRect.horizontalNormalizedPosition - positions[i]);
                if (dist < nearest)
                {
                    nearest = dist;
                    currentPage = i;
                }
            }
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(
                scrollRect.horizontalNormalizedPosition,
                positions[currentPage],
                Time.deltaTime * snapSpeed
            );
        }
    }
}