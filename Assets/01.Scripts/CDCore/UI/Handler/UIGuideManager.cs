using System;
using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using System.Linq;

namespace CD.Core
{
    public class UIGuideManager : MonoSingleton<UIGuideManager>
    {
        // 동일한 키를 가진 버튼이 여러 개 있을 수 있으므로 List로 관리
        private Dictionary<string, List<CDButton>> m_RegisteredButtons = new(StringComparer.OrdinalIgnoreCase);
        private List<string> m_GuidePath;

        private RectTransform m_FingerInstance;
        private string m_CurrentShowingKey = string.Empty;
        private bool m_IsDialogueActive = false;

        public void Init()
        {
            PrepareFingerInstance().Forget();
            
            // 다이얼로그 상태 감지
            DialogueManager.Instance.OnDialogueStarted += () => SetDialogueState(true);
            DialogueManager.Instance.OnDialogueEnded += () => SetDialogueState(false);
        }

        private async UniTaskVoid PrepareFingerInstance()
        {
            var prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>("Prefabs/UI/Element/PointerFinger.prefab");
            if (prefab != null)
            {
                if (UIManager.Instance.TryGetCanvasRoot(CanvasType.System_Overlay, out var root))
                {
                    var go = Instantiate(prefab, root);
                    m_FingerInstance = go.GetComponent<RectTransform>();
                    m_FingerInstance.gameObject.SetActive(false);
                }
            }
        }

        private void SetDialogueState(bool _isActive)
        {
            m_IsDialogueActive = _isActive;
            CDLogger.Log($"[Guide] Dialogue State Changed: {_isActive}", CDLogType.UI);

            if (_isActive)
            {
                // 다이얼로그 중에는 손가락 숨김
                if (m_FingerInstance != null) m_FingerInstance.gameObject.SetActive(false);
            }
            else
            {
                // 다이얼로그 끝나면 다시 타겟 찾기
                EvaluateBestTarget("DialogueEnded");
            }
        }

        public void RegisterButton(string _key, CDButton _button)
        {
            if (string.IsNullOrEmpty(_key)) return;

            if (!m_RegisteredButtons.ContainsKey(_key))
                m_RegisteredButtons[_key] = new List<CDButton>();
            
            if (!m_RegisteredButtons[_key].Contains(_button))
            {
                m_RegisteredButtons[_key].Add(_button);
                CDLogger.Log($"[Guide] RegisterButton Success: {_key} (Total Buttons with this key: {m_RegisteredButtons[_key].Count})", CDLogType.UI);
            }

            EvaluateBestTargetDelayed().Forget();
        }

        private async UniTaskVoid EvaluateBestTargetDelayed()
        {
            await UniTask.NextFrame();
            EvaluateBestTarget("ButtonRegistered");
        }

        public void UnregisterButton(string _key, CDButton _button)
        {
            if (m_RegisteredButtons.TryGetValue(_key, out var list))
            {
                list.Remove(_button);
                if (list.Count == 0) m_RegisteredButtons.Remove(_key);
                
                EvaluateBestTarget("ButtonUnregistered");
            }
        }

        public void ShowGuide(List<string> _path)
        {
            string pathStr = _path != null ? string.Join("|", _path) : "NULL";
            CDLogger.Log($"[Guide] ShowGuide called. Path: {pathStr}", CDLogType.UI);

            if (_path == null || _path.Count == 0)
            {
                HideGuide();
                return;
            }

            m_GuidePath = _path;
            EvaluateBestTarget("ShowGuideCalled");
        }

        public void HideGuide()
        {
            CDLogger.Log("[Guide] HideGuide called", CDLogType.UI);
            m_GuidePath = null;
            m_CurrentShowingKey = string.Empty;

            if (m_FingerInstance != null) m_FingerInstance.gameObject.SetActive(false);
        }

        private void EvaluateBestTarget(string _reason = "Manual")
        {
            if (m_GuidePath == null || m_GuidePath.Count == 0) return;
            if (m_IsDialogueActive) return; // 다이얼로그 중에는 타겟 계산 중단

            string bestKey = string.Empty;
            CDButton bestButton = null;
            int bestIndex = -1;

            // 경로의 역순(뒤에서부터)으로 확인
            for (int i = m_GuidePath.Count - 1; i >= 0; i--)
            {
                string key = m_GuidePath[i].Trim();
                if (m_RegisteredButtons.TryGetValue(key, out var buttons))
                {
                    var activeBtn = buttons.FirstOrDefault(b => b != null && b.gameObject.activeInHierarchy);
                    if (activeBtn != null)
                    {
                        bestKey = key;
                        bestButton = activeBtn;
                        bestIndex = i;
                        break;
                    }
                }
            }

            if (bestButton != null)
            {
                if (m_CurrentShowingKey != bestKey)
                {
                    CDLogger.Log($"[Guide] >>> Target CHANGED to: {bestKey} (Index: {bestIndex})", CDLogType.UI);
                    m_CurrentShowingKey = bestKey;
                }
                
                ActivateFinger(bestButton.transform as RectTransform);
            }
            else
            {
                m_CurrentShowingKey = string.Empty;
                if (m_FingerInstance != null) m_FingerInstance.gameObject.SetActive(false);
            }
        }

        private void ActivateFinger(RectTransform _target)
        {
            if (m_FingerInstance == null || _target == null) return;
            if (m_IsDialogueActive) return; // 안전장치

            if (!m_FingerInstance.gameObject.activeSelf)
                m_FingerInstance.gameObject.SetActive(true);
            
            Vector3 targetWorldPos = _target.TransformPoint(_target.rect.center);     
            m_FingerInstance.position = targetWorldPos;
        }
    }
}
