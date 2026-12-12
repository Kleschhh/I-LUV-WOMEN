using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    // Keep keyboard focus independent of the gold pointer highlight.
    public sealed class MenuButton : Button
    {
        bool hovered;

        public override void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            base.OnPointerEnter(eventData);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            base.OnPointerExit(eventData);
        }

        protected override void OnDisable()
        {
            hovered = false;
            base.OnDisable();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (state != SelectionState.Disabled)
                state = hovered ? SelectionState.Highlighted : SelectionState.Normal;

            base.DoStateTransition(state, instant);
        }
    }
}
