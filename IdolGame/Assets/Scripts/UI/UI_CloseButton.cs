using UnityEngine;
using UnityEngine.EventSystems;

public class UI_CloseButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Managers.UI.ClosePopupUI();
    }
}
