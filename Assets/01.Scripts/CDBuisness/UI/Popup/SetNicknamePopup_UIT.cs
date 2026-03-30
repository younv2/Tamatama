using UnityEngine;
using UnityEngine.UIElements;
using System;
using CD.Core;
using CD.Core.UIToolkit;

namespace CD.Buisness.UI.Popup
{
    public class SetNicknamePopup_UIT : BasePopup_UIT
    {
        private TextField m_InputField;
        private Button m_ConfirmBtn;
        private Action<string> m_OnConfirmCallback;

        protected override void Awake()
        {
            base.Awake();
            m_InputField = m_Root.Q<TextField>("input-nickname");
            m_ConfirmBtn = m_Root.Q<Button>("btn-confirm");

            m_ConfirmBtn.clicked += OnClickConfirm;
        }

        public void SetCallback(Action<string> _callback)
        {
            m_OnConfirmCallback = _callback;
        }

        private void OnClickConfirm()
        {
            string nick = m_InputField.value;
            if (string.IsNullOrEmpty(nick)) return;

            m_OnConfirmCallback?.Invoke(nick);
            Hide();
        }

        protected override void OnShow()
        {
            m_InputField.value = "";
            m_InputField.Focus();
        }

        protected override void OnHide() { }
    }
}
