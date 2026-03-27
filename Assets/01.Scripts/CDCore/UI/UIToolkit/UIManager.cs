using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using Cysharp.Threading.Tasks;

namespace CD.Core.UIToolkit
{
    /// <summary>
    /// UI Toolkit 기반의 팝업 및 UI 관리자. 
    /// </summary>
    public class UIManager : Singleton<UIManager>, IInitializable
    {
        private Dictionary<Type, BaseUI> m_FixedUIs = new();
        private Dictionary<Type, BasePopup> m_Popups = new();
        private Dictionary<CanvasType, VisualElement> m_LayerContainers = new();
        private List<BasePopup> m_PopupList = new();
        
        private VisualElement m_RootElement;
        
        private const string ELEMENT_PATH = "Prefabs/UI/Element";
        private const string POPUP_PATH = "Prefabs/UI/Popup";

        public bool IsInit { get; private set; }
        public Action<BasePopup> OnPopupClosed;

        public UniTask InitAsync()
        {
            var uiDoc = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
            if (uiDoc != null)
            {
                m_RootElement = uiDoc.rootVisualElement;
                m_RootElement.Clear();
                InitLayers();
            }

            // Safe Area 변경 이벤트 연결
            if (SafeAreaManager.Instance != null)
            {
                SafeAreaManager.Instance.OnSafeAreaChanged += UpdateAllLayersSafeArea;
            }

            IsInit = true;
            CDLogger.Log("UIManager (UIToolkit) 초기화 완료", CDLogType.System);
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

                // Safe Area 적용
                ApplySafeArea(type, container);
            }
        }

        private void ApplySafeArea(CanvasType _type, VisualElement _container)
        {
            // Fade나 Loading 레이어는 전체 화면
            if (_type == CanvasType.Fade || _type == CanvasType.Loading)
            {
                _container.style.left = 0;
                _container.style.right = 0;
                _container.style.top = 0;
                _container.style.bottom = 0;
                return;
            }

            // GNB는 가로로 꽉 차야 함
            if (_type == CanvasType.GNB)
            {
                _container.style.left = 0;
                _container.style.right = 0;
                _container.style.top = StyleKeyword.Auto;
                _container.style.bottom = 0;
                _container.style.height = 200; 
                _container.style.flexDirection = FlexDirection.Row; // 가로 배치 강제
                _container.style.alignItems = Align.Stretch;
                return;
            }

            if (SafeAreaManager.Instance == null) return;

            var min = SafeAreaManager.Instance.MinAnchor;
            var max = SafeAreaManager.Instance.MaxAnchor;

            _container.style.left = Length.Percent(min.x * 100f);
            _container.style.bottom = Length.Percent(min.y * 100f);
            _container.style.right = Length.Percent((1f - max.x) * 100f);
            _container.style.top = Length.Percent((1f - max.y) * 100f);
        }

        private void UpdateAllLayersSafeArea()
        {
            foreach (var pair in m_LayerContainers)
            {
                ApplySafeArea(pair.Key, pair.Value);
            }
        }

        #region 상주형 UI (Fixed UI) 관련
        
        public T ShowUI<T>(CanvasType _layer = CanvasType.HUD) where T : BaseUI
        {
            if (m_FixedUIs.TryGetValue(typeof(T), out var ui))
            {
                ui.Show();
                return ui as T;
            }
            return null;
        }

        public async UniTask<T> ShowUIAsync<T>(CanvasType _layer = CanvasType.HUD, string _fileName = null) where T : BaseUI
        {
            Type type = typeof(T);

            if (!m_FixedUIs.TryGetValue(type, out var ui))
            {
                string fileName = _fileName ?? type.Name;
                string fullPath = $"{ELEMENT_PATH}/{fileName}.prefab";

                GameObject prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>(fullPath);
                if (prefab == null) return null;

                GameObject instance = UnityEngine.Object.Instantiate(prefab);
                ui = instance.GetComponent<T>();
                m_FixedUIs.Add(type, ui);
            }

            if (ui == null) return null;

            if (m_LayerContainers.TryGetValue(_layer, out var container))
            {
                container.Add(ui.rootVisualElement);
            }

            ui.Show();
            return ui as T;
        }

        public void HideUI<T>() where T : BaseUI
        {
            if (m_FixedUIs.TryGetValue(typeof(T), out var ui))
            {
                ui.Hide();
            }
        }

        public T GetUI<T>() where T : BaseUI
        {
            if (m_FixedUIs.TryGetValue(typeof(T), out var ui)) return ui as T;
            return null;
        }

        #endregion

        #region 팝업 (Popup) 관련

        public T ShowPopup<T>(CanvasType _layer = CanvasType.HUD_Overlay) where T : BasePopup
        {
            if (m_Popups.TryGetValue(typeof(T), out var popup))
            {
                AddToStack(popup, _layer);
                popup.Show();
                return popup as T;
            }
            return null;
        }

        public async UniTask<T> ShowPopupAsync<T>(CanvasType _layer = CanvasType.HUD_Overlay, string _fileName = null) where T : BasePopup
        {
            Type type = typeof(T);

            if (!m_Popups.TryGetValue(type, out var popup))
            {
                string fileName = _fileName ?? type.Name;
                string fullPath = $"{POPUP_PATH}/{fileName}.prefab";

                GameObject prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>(fullPath);
                if (prefab == null) return null;

                GameObject instance = UnityEngine.Object.Instantiate(prefab);
                popup = instance.GetComponent<T>();
                m_Popups.Add(type, popup);
            }

            if (popup == null) return null;

            AddToStack(popup, _layer);
            popup.Show();
            return popup as T;
        }

        private void AddToStack(BasePopup _popup, CanvasType _layer)
        {
            if (m_LayerContainers.TryGetValue(_layer, out var container))
            {
                if (_popup.rootVisualElement.parent != container)
                {
                    container.Add(_popup.rootVisualElement);
                }
                // 시각적으로 최상단으로 보냄 (마지막 자식으로)
                _popup.rootVisualElement.BringToFront();
            }

            if (m_PopupList.Contains(_popup))
            {
                m_PopupList.Remove(_popup);
            }
            m_PopupList.Add(_popup);
        }

        public void ClosePopup<T>() where T : BasePopup
        {
            if (m_Popups.TryGetValue(typeof(T), out var popup))
            {
                ClosePopup(popup);
            }
        }

        public void ClosePopup(BasePopup _popup)
        {
            if (m_PopupList.Contains(_popup))
            {
                m_PopupList.Remove(_popup);
            }

            _popup.Hide();
            _popup.rootVisualElement?.RemoveFromHierarchy();
            
            OnPopupClosed?.Invoke(_popup);
        }

        public void CloseAllPopups()
        {
            var popupsToClose = m_PopupList.ToArray();
            foreach (var popup in popupsToClose)
            {
                ClosePopup(popup);
            }
        }

        public void CloseTopPopup()
        {
            if (m_PopupList.Count == 0) return;

            BasePopup topPopup = m_PopupList[m_PopupList.Count - 1];
            if (topPopup.OnEscape())
            {
                ClosePopup(topPopup);
            }
        }

        public T GetPopup<T>() where T : BasePopup
        {
            if (m_Popups.TryGetValue(typeof(T), out var popup))
            {
                if (m_PopupList.Contains(popup))
                    return popup as T;
            }
            return null;
        }

        #endregion

        #region 시스템 브릿지
        
        public async UniTask ShowFadeIn(float _duration = 1f, CancellationToken _token = default)
        {
            await CD.Core.UGUI.UIManager.Instance.ShowFadeIn(_duration, _token);
        }

        public async UniTask ShowFadeOut(float _duration = 1f, CancellationToken _token = default)
        {
            await CD.Core.UGUI.UIManager.Instance.ShowFadeOut(_duration, _token);
        }

        public void ShowToastMessage(string _str, float _duration = 1f, CancellationToken _token = default)
        {
            CD.Core.UGUI.UIManager.Instance.ShowToastMessage(_str, _duration, _token);
        }

        #endregion
    }
}
