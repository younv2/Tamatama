using System;
using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;

namespace CD.Core.UIToolkit
{
    /// <summary>
    /// UI Toolkit 기반의 팝업 관리자. ResourcesSystem을 통해 프리팹을 로드합니다.
    /// </summary>
    public class UIManager_UIT : Singleton<UIManager_UIT>, IInitializable
    {
        // 팝업이 아닌 상주형 UI들을 보관할 딕셔너리
        private Dictionary<Type, BaseUI_UIT> m_FixedUIs = new();
        // 팝업들을 보관할 딕셔너리 및 스택 리스트
        private Dictionary<Type, BasePopup_UIT> m_Popups = new();
        private List<BasePopup_UIT> m_PopupList = new();
        
        private Dictionary<CanvasType, VisualElement> m_LayerContainers = new();
        private VisualElement m_RootElement;
        private const string PREFAB_PATH = "Prefabs/UI/UIToolkit";

        public bool IsInit { get; private set; }
        public Action<BasePopup_UIT> OnPopupClosed;

        public UniTask InitAsync()
        {
            var uiDoc = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
            if (uiDoc != null)
            {
                m_RootElement = uiDoc.rootVisualElement;
                m_RootElement.Clear();
                InitLayers();
            }

            IsInit = true;
            CDLogger.Log("UIManager_UIT 초기화 완료 (상주형/팝업 분리)", CDLogType.System);
            return UniTask.CompletedTask;
        }

        private void InitLayers()
        {
            var canvasTypes = (CanvasType[])Enum.GetValues(typeof(CanvasType));
            Array.Sort(canvasTypes);

            foreach (var type in canvasTypes)
            {
                var container = new VisualElement { name = $"layer-{type.ToString().ToLower()}" };
                container.style.position = Position.Absolute;
                container.style.width = Length.Percent(100);
                container.style.height = Length.Percent(100);
                container.pickingMode = PickingMode.Ignore;

                m_RootElement.Add(container);
                m_LayerContainers.Add(type, container);
            }
        }

        #region 상주형 UI (Fixed UI) 관련
        public async UniTask<T> ShowUIAsync<T>(CanvasType _layer = CanvasType.HUD, string _fileName = null) where T : BaseUI_UIT
        {
            Type type = typeof(T);

            if (!m_FixedUIs.TryGetValue(type, out var ui))
            {
                string fileName = _fileName ?? type.Name;
                string fullPath = $"{PREFAB_PATH}/{fileName}.prefab";

                GameObject prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>(fullPath);
                if (prefab == null) return null;

                GameObject instance = UnityEngine.Object.Instantiate(prefab);
                ui = instance.GetComponent<T>();
                m_FixedUIs.Add(type, ui);
            }

            if (ui == null) return null;

            if (m_LayerContainers.TryGetValue(_layer, out var container))
            {
                var uiDoc = ui.GetComponent<UIDocument>();
                if (uiDoc != null && uiDoc.rootVisualElement != null)
                {
                    container.Add(uiDoc.rootVisualElement);
                }
            }

            ui.Show();
            return ui as T;
        }

        public void HideUI<T>() where T : BaseUI_UIT
        {
            if (m_FixedUIs.TryGetValue(typeof(T), out var ui))
            {
                ui.Hide();
            }
        }
        #endregion

        #region 팝업 (Popup) 관련
        public async UniTask<T> ShowPopupAsync<T>(CanvasType _layer = CanvasType.HUD_Overlay, string _fileName = null) where T : BasePopup_UIT
        {
            Type type = typeof(T);

            if (!m_Popups.TryGetValue(type, out var popup))
            {
                string fileName = _fileName ?? type.Name;
                string fullPath = $"{PREFAB_PATH}/{fileName}.prefab";

                GameObject prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>(fullPath);
                if (prefab == null) return null;

                GameObject instance = UnityEngine.Object.Instantiate(prefab);
                popup = instance.GetComponent<T>();
                m_Popups.Add(type, popup);
            }

            if (popup == null) return null;

            if (m_LayerContainers.TryGetValue(_layer, out var container))
            {
                var uiDoc = popup.GetComponent<UIDocument>();
                if (uiDoc != null && uiDoc.rootVisualElement != null)
                {
                    container.Add(uiDoc.rootVisualElement);
                }
            }

            if (m_PopupList.Contains(popup))
            {
                m_PopupList.Remove(popup);
            }
            m_PopupList.Add(popup);

            popup.Show();
            return popup as T;
        }

        public void ClosePopup<T>() where T : BasePopup_UIT
        {
            if (m_Popups.TryGetValue(typeof(T), out var popup))
            {
                ClosePopup(popup);
            }
        }

        public void ClosePopup(BasePopup_UIT _popup)
        {
            if (m_PopupList.Contains(_popup))
            {
                m_PopupList.Remove(_popup);
            }

            _popup.Hide();
            _popup.rootVisualElement?.RemoveFromHierarchy();
            
            OnPopupClosed?.Invoke(_popup);
        }

        public void CloseTopPopup()
        {
            if (m_PopupList.Count == 0) return;

            BasePopup_UIT topPopup = m_PopupList[m_PopupList.Count - 1];
            if (topPopup.OnEscape())
            {
                ClosePopup(topPopup);
            }
        }
        #endregion

        public T GetUI<T>() where T : BaseUI_UIT
        {
            if (m_FixedUIs.TryGetValue(typeof(T), out var ui)) return ui as T;
            if (m_Popups.TryGetValue(typeof(T), out var popup)) return popup as T;
            return null;
        }
    }
}
