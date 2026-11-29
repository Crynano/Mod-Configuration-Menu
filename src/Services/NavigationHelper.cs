using MGSC;
using ModConfigMenu.Components;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModConfigMenu.Services
{
    internal static class NavigationHelper
    {
        private const float BORDER_WIDTH = 1f;

        // Older game versions have no navigation scopes.
        private static readonly MethodInfo AddScopeMethod = typeof(MGSC.Navigation).GetMethod("AddScope", new[] { typeof(Transform) });
        private static readonly MethodInfo RemoveScopeMethod = typeof(MGSC.Navigation).GetMethod("RemoveScope", new[] { typeof(Transform) });

        public static void AddScope(Transform root)
        {
            AddScopeMethod?.Invoke(UI.Navigation, new object[] { root });
        }

        public static void RemoveScope(Transform root)
        {
            RemoveScopeMethod?.Invoke(UI.Navigation, new object[] { root });
        }

        // Up and down follow the rows, the controls sit at different heights and widths.
        public static void LinkVertically(Transform root)
        {
            var navigables = root.GetComponentsInChildren<Navigable>(true)
                .Where(n => n is ToggleWrapper || n is SliderWrapper || n is DropdownWrapper || n is SelectableWrapper)
                .ToList();
            foreach (var navigable in navigables)
                navigable.ClearCustomTransitions();
            for (int i = 1; i < navigables.Count; i++)
            {
                navigables[i].AddCustomTransition(Direction.Up, navigables[i - 1]);
                navigables[i - 1].AddCustomTransition(Direction.Down, navigables[i]);
            }
        }

        public static void AddWrappers(GameObject root)
        {
            foreach (var selectable in root.GetComponentsInChildren<Selectable>(true))
            {
                if (selectable is Scrollbar || selectable is TMP_InputField) continue;
                // The dropdown list items are handled by the DropdownWrapper.
                var parent = selectable.transform.parent;
                if (parent != null && parent.GetComponentInParent<TMP_Dropdown>(true) != null) continue;

                switch (selectable)
                {
                    case Toggle toggle:
                        AddToggleWrapper(toggle);
                        break;
                    case Slider slider:
                        var sliderWrapper = slider.GetComponent<SliderWrapper>();
                        if (sliderWrapper != null && sliderWrapper._border == null)
                            sliderWrapper._border = CreateBorder(slider.transform);
                        break;
                    case TMP_Dropdown dropdown:
                        AddDropdownWrapper(dropdown);
                        break;
                    default:
                        AddSelectableWrapper(selectable);
                        break;
                }
            }
        }

        private static void AddToggleWrapper(Toggle toggle)
        {
            var toggleWrapper = toggle.GetComponent<ToggleWrapper>();
            if (toggleWrapper == null)
            {
                AddSelectableWrapper(toggle);
                return;
            }
            if (toggleWrapper._toggle != null) return;
            toggleWrapper._toggle = toggle;
            toggleWrapper._border = CreateBorder(toggle.transform);
        }

        private static void AddDropdownWrapper(TMP_Dropdown dropdown)
        {
            if (dropdown.GetComponent<DropdownWrapper>() != null) return;
            // DropdownWrapper uses its fields on Awake, set them first.
            bool wasActive = dropdown.gameObject.activeSelf;
            dropdown.gameObject.SetActive(false);
            var dropdownWrapper = dropdown.gameObject.AddComponent<DropdownWrapper>();
            dropdownWrapper._dropdown = dropdown;
            dropdownWrapper._border = CreateBorder(dropdown.transform);
            dropdownWrapper._runtimeDropdownChildIndex = dropdown.transform.childCount;
            dropdown.gameObject.SetActive(wasActive);
        }

        private static void AddSelectableWrapper(Selectable selectable)
        {
            if (selectable.GetComponent<Navigable>() != null) return;
            selectable.gameObject.AddComponent<SelectableWrapper>().Configure(selectable, CreateBorder(selectable.transform));
        }

        private static Image CreateBorder(Transform target)
        {
            var border = new GameObject("NavigationBorder", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            var rect = (RectTransform)border.transform;
            rect.SetParent(target, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            border.GetComponent<LayoutElement>().ignoreLayout = true;
            var image = border.GetComponent<Image>();
            image.color = Color.clear;
            image.raycastTarget = false;
            CreateEdge(rect, new Vector2(0f, 1f), new Vector2(1f, 1f));
            CreateEdge(rect, new Vector2(0f, 0f), new Vector2(1f, 0f));
            CreateEdge(rect, new Vector2(0f, 0f), new Vector2(0f, 1f));
            CreateEdge(rect, new Vector2(1f, 0f), new Vector2(1f, 1f));
            border.SetActive(false);
            return image;
        }

        private static void CreateEdge(RectTransform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var edge = new GameObject("Edge", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)edge.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = anchorMin.y == anchorMax.y ? new Vector2(0f, BORDER_WIDTH) : new Vector2(BORDER_WIDTH, 0f);
            rect.anchoredPosition = Vector2.zero;
            var image = edge.GetComponent<Image>();
            image.color = Colors.Yellow;
            image.raycastTarget = false;
        }
    }
}
