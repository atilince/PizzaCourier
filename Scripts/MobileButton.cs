using UnityEngine;
using UnityEngine.EventSystems;

public class MobileButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType { Accelerate, Brake, Left, Right }
    public ActionType action;
    public PlayerInputState inputState;

    public void OnPointerDown(PointerEventData eventData)
    {
        SetState(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SetState(false);
    }

    
    public void OnPointerExit(PointerEventData eventData)
    {
        SetState(false);
    }

    void SetState(bool value)
    {
        if (inputState == null) return;

        switch (action)
        {
            case ActionType.Accelerate: inputState.accelerate = value; break;
            case ActionType.Brake:      inputState.brake      = value; break;
            case ActionType.Left:       inputState.turnLeft   = value; break;
            case ActionType.Right:      inputState.turnRight  = value; break;
        }
    }
}
