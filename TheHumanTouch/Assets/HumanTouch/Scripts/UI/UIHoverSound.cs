using UnityEngine;
using UnityEngine.EventSystems;

namespace HumanTouch
{
    /// <summary>Plays a soft tick when the pointer enters a button.</summary>
    public class UIHoverSound : MonoBehaviour, IPointerEnterHandler
    {
        public void OnPointerEnter(PointerEventData eventData) => AudioManager.Instance?.UI(ProceduralAudio.UIHover, 0.6f);
    }
}
