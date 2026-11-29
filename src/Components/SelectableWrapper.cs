using MGSC;
using UnityEngine;
using UnityEngine.UI;

namespace ModConfigMenu.Components
{
    public class SelectableWrapper : Navigable
    {
        [SerializeField]
        private Selectable _selectable;

        [SerializeField]
        private Image _border;

        public override bool IsInteractable => _selectable != null && _selectable.IsInteractable() && _selectable.isActiveAndEnabled;

        public void Configure(Selectable selectable, Image border)
        {
            _selectable = selectable;
            _border = border;
        }

        public override void Select()
        {
            if (_border != null)
                _border.gameObject.SetActive(true);
        }

        public override void Diselect()
        {
            if (_border != null)
                _border.gameObject.SetActive(false);
        }

        public override void EvaluateConfirm()
        {
            if (!IsInteractable) return;
            if (_selectable is Button button)
                button.onClick.Invoke();
            else if (_selectable is Toggle toggle)
                toggle.isOn = toggle.group != null || !toggle.isOn;
        }
    }
}
