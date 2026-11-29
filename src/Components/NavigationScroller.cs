using MGSC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ModConfigMenu.Components
{
    public class NavigationScroller : MonoBehaviour
    {
        private Navigable _lastSelected;
        private GenericHoverTooltip _shownTooltip;

        private void LateUpdate()
        {
            var selected = SingletonMonoBehaviour<InputController>.Instance.Mode == InputController.InputMode.Controller ? UI.Navigation.Selected : null;
            if (selected != null && !selected.transform.IsChildOf(transform))
                selected = null;
            if (selected == _lastSelected) return;
            _lastSelected = selected;

            HideTooltip();
            if (selected == null) return;
            var scrollRect = selected.GetComponentInParent<ScrollRect>();
            if (scrollRect == null) return;
            ScrollTo(scrollRect, (RectTransform)selected.transform);
            ShowTooltip(RowOf(scrollRect, selected.transform));
        }

        private void OnDisable()
        {
            HideTooltip();
            _lastSelected = null;
        }

        private static void ScrollTo(ScrollRect scrollRect, RectTransform target)
        {
            if (scrollRect.content == null || scrollRect.viewport == null) return;
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(scrollRect.viewport, target);
            var viewport = scrollRect.viewport.rect;
            float shift = 0f;
            if (bounds.max.y > viewport.yMax)
                shift = bounds.max.y - viewport.yMax;
            else if (bounds.min.y < viewport.yMin)
                shift = bounds.min.y - viewport.yMin;
            if (shift != 0f)
                scrollRect.content.anchoredPosition -= new Vector2(0f, shift);
        }

        private static Transform RowOf(ScrollRect scrollRect, Transform element)
        {
            var row = element;
            while (row.parent != null && row.parent != scrollRect.content)
                row = row.parent;
            return row.parent == scrollRect.content ? row : null;
        }

        private void ShowTooltip(Transform row)
        {
            if (row == null) return;
            _shownTooltip = row.GetComponentInChildren<GenericHoverTooltip>();
            if (_shownTooltip != null)
                _shownTooltip.OnPointerEnter(new PointerEventData(EventSystem.current));
        }

        private void HideTooltip()
        {
            if (_shownTooltip != null)
                _shownTooltip.OnPointerExit(new PointerEventData(EventSystem.current));
            _shownTooltip = null;
        }
    }
}
