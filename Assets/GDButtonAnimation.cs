using UnityEngine;
using UnityEngine.EventSystems;

public class GDButtonAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public AnimationCurve buttonAnimationCurve;
    public bool isPressed;
    public float time = 0f;

    void Update()
    {
        if (isPressed)
        {
            time += Time.unscaledDeltaTime;
        }
        else
        {
            time = 0f;
        }

        transform.localScale = Vector3.one + (Vector3.one * buttonAnimationCurve.Evaluate(time));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }
}
