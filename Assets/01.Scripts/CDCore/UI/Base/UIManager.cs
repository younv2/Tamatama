/*
 UIManager v0.3

기능
    - UI 관리 
    - 캔버스 생성
    - 팝업 스택 관리 및 활성화/비활성화
    - 일반 UI (HUD, 고정 패널) 관리
    - 토스트 메시지 관리
    - Fade 관리
 Todo
    -
 
 */
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace CD.Core
{
    public class UIManager : Singleton<UIManager>, IInitializable
    {
        private Dictionary<Type, BasePopup> m_Popups = new();
        private Dictionary<CanvasType, Transform> m_CanvasRoots = new();
        private List<BasePopup> m_PopupList = new();

        private FadeHandler m_FadeHandler = new();
        private ToastHandler m_ToastHandler = new();
        private TooltipHandler m_TooltipHandler = new();
        private const string prefabPath = "Prefabs/UI";

        public bool IsInit { get; private set; }

        public Action<BasePopup> OnPopupClosed;

        public async Task<UniTask> InitAsync()
        {
            await CameraManager.Instance.InitAsync();
            await SafeAreaManager.Instance.InitAsync();

            var canvasTypes = Enum.GetValues(typeof(CanvasType));
            foreach (CanvasType type in canvasTypes)
            {
                CreateCanvas(type);
            }

            m_FadeHandler.InitFade();
            m_ToastHandler.Init();
            m_TooltipHandler.Init();

            IsInit = true;

            return UniTask.CompletedTask;
        }
        #region Canvas 관련
        public void CreateCanvas(CanvasType _canvasType, bool _isDontDestroy = true)
        {
            GameObject canvasObject = new GameObject($"Canvas_{_canvasType.ToString()}");
            UnityEngine.Object.DontDestroyOnLoad(canvasObject);
            Canvas canvas = canvasObject.AddComponent<Canvas>();

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = CameraManager.Instance.UICamera;
            canvas.sortingOrder = (int)_canvasType;
            canvas.gameObject.layer = LayerMask.NameToLayer("UI");
            canvas.planeDistance = 100;
            canvasObject.AddComponent<GraphicRaycaster>();
            CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

            canvasScaler.referenceResolution = new Vector2(1920, 1080);
            canvasScaler.matchWidthOrHeight = 0.5f;

            GameObject container = new GameObject($"Container", typeof(RectTransform));
            container.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = container.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.localScale = Vector3.one;
            if (_canvasType != CanvasType.Fade)
                container.AddComponent<UISafeArea>();
            m_CanvasRoots.Add(_canvasType, container.transform);
        }

        public bool TryGetCanvasRoot(CanvasType _canvasType, out Transform _root)
        {
            _root = null;
            if (m_CanvasRoots.TryGetValue(_canvasType,out var transform))
            {
                _root = transform;
                return true;
            }
            return false;
        }
        #endregion

        #region 팝업 관련
        public void RegisterPopup<T>(T _popup) where T : BasePopup
        {
            if (!m_Popups.ContainsKey(typeof(T)))
            {
                m_Popups.Add(typeof(T), _popup);
                _popup.gameObject.SetActive(false);
            }
        }
        public UniTask RegisterPopupAsync<T>(string _path) where T : BasePopup
        {
            var utcs = new UniTaskCompletionSource();
            
            ResourcesSystem.Instance.LoadResourceAsync<GameObject>(_path).ForgetWithFinishCallback((prefab) =>
            {
                if (prefab != null)
                {
                    GameObject instance = GameObject.Instantiate(prefab);
                    T popup = instance.GetComponent<T>();

                    RegisterPopup(popup);
                }
                else
                {
                    CDLogger.LogError($"[UIManager] 팝업 로드 실패: {_path}");
                }

                utcs.TrySetResult();
            });

            return utcs.Task;
        }
        public T RegisterPopup<T>(string _path) where T : BasePopup
        {
            var prefab = ResourcesSystem.Instance.LoadResource<GameObject>(_path);

            GameObject instance = GameObject.Instantiate(prefab);
            T popup = instance.GetComponent<T>();

            RegisterPopup(popup);

            return popup;
        }
        public T ShowPopup<T>(CanvasType _canvasType) where T : BasePopup
        {
            return ShowPopup(typeof(T), _canvasType) as T;
        }

        public BasePopup ShowPopup(Type _popupType, CanvasType _canvasType)
        {
            if (!m_CanvasRoots.TryGetValue(_canvasType, out var container))
                return null;

            if (!m_Popups.TryGetValue(_popupType, out var basePopup))
                basePopup = RegisterPopup(_popupType, $"{prefabPath}/Popup/{_popupType.Name}.prefab");

            if (basePopup == null) return null;

            basePopup.transform.SetParent(container, false);
            basePopup.transform.SetAsLastSibling();

            if (m_PopupList.Contains(basePopup))
            {
                m_PopupList.Remove(basePopup);
            }
            m_PopupList.Add(basePopup);

            basePopup.Show();
            return basePopup;
        }

        public BasePopup RegisterPopup(Type _type, string _path)
        {
            var prefab = ResourcesSystem.Instance.LoadResource<GameObject>(_path);
            if (prefab == null) return null;

            GameObject instance = GameObject.Instantiate(prefab);
            BasePopup popup = instance.GetComponent(_type) as BasePopup;

            if (popup != null && !m_Popups.ContainsKey(_type))
            {
                m_Popups.Add(_type, popup);
                popup.gameObject.SetActive(false);
            }

            return popup;
        }

        public T GetPopup<T>() where T : BasePopup
        {
            if (m_Popups.TryGetValue(typeof(T), out var popup))
            {
                if (m_PopupList.Contains(popup))
                {
                    return popup as T;
                }
            }
            return null;
        }
        public void CloseAllPopups()
        {
            var popupsToClose = m_PopupList.ToArray();

            foreach (var popup in popupsToClose)
            {
                if (popup.gameObject.activeSelf)
                {
                    ClosePopup(popup);
                }
            }
            m_PopupList.Clear();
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

        public void ClosePopup(BasePopup _popup)
        {
            if (m_PopupList.Contains(_popup))
            {
                m_PopupList.Remove(_popup);
            }

            _popup.Hide();
            _popup.transform.SetParent(null,false);
            OnPopupClosed?.Invoke(_popup);
        }

        public void ClosePopup<T>() where T : BasePopup
        {
            if (m_Popups.TryGetValue(typeof(T), out var popup))
            {
                if (m_PopupList.Contains(popup))
                {
                    ClosePopup(popup);
                }
            }
        }

        public void ClosePopup(Type _type)
        {
            if (m_Popups.TryGetValue(_type, out var popup))
            {
                if (m_PopupList.Contains(popup))
                {
                    ClosePopup(popup);
                }
            }
        }
        #endregion

        #region 일반 UI (HUD, 고정 패널) 관련

        // 팝업이 아닌 일반 UI들을 보관할 딕셔너리 (스택으로 관리하지 않음)
        private Dictionary<Type, BaseUI> m_FixedUIs = new();

        public void RegisterUI<T>(T _ui) where T : BaseUI
        {
            if (!m_FixedUIs.ContainsKey(typeof(T)))
            {
                m_FixedUIs.Add(typeof(T), _ui);
                _ui.gameObject.SetActive(false);
            }
        }

        public T RegisterUI<T>(string _path) where T : BaseUI
        {
            // 이미 등록되어 있다면 그걸 반환
            if (m_FixedUIs.TryGetValue(typeof(T), out var existingUI))
                return existingUI as T;

            var prefab = ResourcesSystem.Instance.LoadResource<GameObject>(_path);
            if (prefab == null)
            {
                CDLogger.LogError($"[UIManager] UI 로드 실패: {_path}");
                return null;
            }

            GameObject instance = GameObject.Instantiate(prefab);
            T ui = instance.GetComponent<T>();

            RegisterUI(ui);
            return ui;
        }

        public T ShowUI<T>(CanvasType _canvasType) where T : BaseUI
        {
            if (!m_CanvasRoots.TryGetValue(_canvasType, out var container))
            {
                CDLogger.LogError($"[UIManager] {_canvasType} 캔버스를 찾을 수 없습니다.");
                return null;
            }

            if (!m_FixedUIs.TryGetValue(typeof(T), out var baseUI))
            {
                baseUI = RegisterUI<T>($"{prefabPath}/Element/{typeof(T).Name}.prefab");
            }

            T ui = baseUI as T;
            if (ui == null) return null;

            ui.transform.SetParent(container, false);

            ui.transform.SetAsLastSibling();
            ui.Show();

            return ui;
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
            if (m_FixedUIs.TryGetValue(typeof(T), out var ui))
                return ui as T;
            return null;
        }

        #endregion

        #region 페이드 관련
        public async UniTask ShowFadeIn(float _duration = 1f,CancellationToken _token = default)
        {
            await m_FadeHandler.ShowFadeIn(_duration,_token);
        }

        public async UniTask ShowFadeOut(float _duration = 1f, CancellationToken _token = default)
        {
            await m_FadeHandler.ShowFadeOut(_duration,_token);
        }
        public async UniTask ShowFadeInOut(float _inDuration = 1f,float _outDuration = 1f,float _delay = 0f, CancellationToken _token = default)
        {
            await m_FadeHandler.ShowFadeInOut(_inDuration,_outDuration, _delay, _token);
        }
        #endregion

        #region 토스트 메시지 관련
        public void ShowToastMessage(string _str, float _duration = 1f, CancellationToken _token = default)
        {
            m_ToastHandler.ShowToastMsg(_str,_duration,_token);
        }

        UniTask IInitializable.InitAsync()
        {
            throw new NotImplementedException();
        }
        #endregion


    }

}
