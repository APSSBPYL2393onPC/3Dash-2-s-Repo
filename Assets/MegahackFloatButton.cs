using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MegahackFloatButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Image icon;
    public RectTransform rect;
    public Canvas canvas;
    public GameObject megahackMenu;
    float hueTime;
    public bool pressed;
    public Vector2 iconDragged;
    public Vector2 lastIconDragged;
    public float dragNotOpenCooldown = 0.2f;

    void Start()
    {
        rect.anchoredPosition = new Vector2(-Screen.width + rect.sizeDelta.x, -40f);
        canvas.sortingOrder = 999;
    }

    void Update()
    {
        icon.color = Color.HSVToRGB(hueTime % 1f, 0.5f, 1f);

        hueTime += Time.unscaledDeltaTime * 0.2f;

        if (pressed)
        {
            dragNotOpenCooldown -= Time.unscaledDeltaTime;

            RectTransform canvasRect = canvas.GetComponent<RectTransform>();

            Vector2 localPoint;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                Input.mousePosition,
                null,
                out localPoint
            );

            rect.anchoredPosition = localPoint;
            iconDragged = localPoint;
        }

        RectTransform parent = rect.parent as RectTransform;

        Rect bounds = parent.rect;

        Vector2 pos = rect.anchoredPosition;

        float halfWidth = rect.rect.width / 2f;
        float halfHeight = rect.rect.height / 2f;

        pos.x = Mathf.Clamp(
            pos.x,
            bounds.xMin + halfWidth,
            bounds.xMax - halfWidth
        );

        pos.y = Mathf.Clamp(
            pos.y,
            bounds.yMin + halfHeight,
            bounds.yMax - halfHeight
        );

        rect.anchoredPosition = pos;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            Input.mousePosition,
            null,
            out localPoint
        );
        
        lastIconDragged = localPoint;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressed = false;
        OpenMegahackMenu();
        dragNotOpenCooldown = 0.2f;
    }

    void OpenMegahackMenu(bool includeNonDrag = true)
    {
        if (includeNonDrag)
        {
            if (dragNotOpenCooldown >= 0f)
            {
                MegahackManager.panelOpen = true;
                megahackMenu.SetActive(true);
            }
        }
        else
        {
            MegahackManager.panelOpen = true;
            megahackMenu.SetActive(true);
        }
    }

    public void CloseMegaHackMenu()
    {
        megahackMenu.SetActive(false);
        MegahackManager.panelOpen = false;
    }
}
