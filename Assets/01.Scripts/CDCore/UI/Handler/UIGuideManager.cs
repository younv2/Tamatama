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
        // 모든 UI 요소(버튼, 슬롯 등)를 수용할 수 있도록 MonoBehaviour로 관리
        private Dictionary<string, List<MonoBehaviour>> m_RegisteredTargets = new(StringComparer.OrdinalIgnoreCase);
        private List<string> m_GuidePath;

        private RectTransform m_FingerInstance;
        private RectTransform m_OriginalRoot; // 원래 보관 장소
        private string m_CurrentShowingKey = string.Empty;
        private bool m_IsDialogueActive = false;
        private bool m_EvaluateScheduled;

        public void Init()
        {
            PrepareFingerInstance().Forget();
            
            // 다이얼로그 상태 감지
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnDialogueStarted += () => SetDialogueState(true);
                DialogueManager.Instance.OnDialogueEnded += () => SetDialogueState(false);
            }
        }

        private async UniTaskVoid PrepareFingerInstance()
        {
            var prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>("Prefabs/UI/Element/PointerFinger.prefab");
            if (prefab != null)
            {
                if (UIManager.Instance.TryGetCanvasRoot(CanvasType.System_Overlay, out var root))
                {
                    m_OriginalRoot = root as RectTransform; // [수정] Transform을 RectTransform으로 캐스팅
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
                if (m_FingerInstance != null) m_FingerInstance.gameObject.SetActive(false);
            }
            else
            {
                RequestEvaluateBestTarget("DialogueEnded", immediate: true);
            }
        }

        public void RegisterTarget(string _key, MonoBehaviour _target)
        {
            if (string.IsNullOrEmpty(_key) || _target == null) return;

            if (!m_RegisteredTargets.ContainsKey(_key))
                m_RegisteredTargets[_key] = new List<MonoBehaviour>();
            
            if (!m_RegisteredTargets[_key].Contains(_target))
            {
                m_RegisteredTargets[_key].Add(_target);
            }

            RequestEvaluateBestTarget("TargetRegistered");
        }

        public void UnregisterTarget(string _key, MonoBehaviour _target)
        {
            if (m_RegisteredTargets.TryGetValue(_key, out var list))
            {
                list.Remove(_target);
                if (list.Count == 0) m_RegisteredTargets.Remove(_key);
                
                RequestEvaluateBestTarget("TargetUnregistered");
            }
        }

        /// <summary>
        /// 가이드가 켜져 있을 때만 평가합니다. Register/Unregister는 프레임당 1회로 묶습니다.
        /// </summary>
        private void RequestEvaluateBestTarget(string _reason, bool immediate = false)
        {
            if (m_GuidePath == null || m_GuidePath.Count == 0)
                return;

            if (immediate)
            {
                m_EvaluateScheduled = false;
                EvaluateBestTarget(_reason);
                return;
            }

            if (m_EvaluateScheduled)
                return;

            m_EvaluateScheduled = true;
            EvaluateBestTargetNextFrame(_reason).Forget();
        }

        private async UniTaskVoid EvaluateBestTargetNextFrame(string _reason)
        {
            await UniTask.NextFrame();
            m_EvaluateScheduled = false;

            if (m_GuidePath == null || m_GuidePath.Count == 0)
                return;

            EvaluateBestTarget(_reason);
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
            RequestEvaluateBestTarget("ShowGuideCalled", immediate: true);
        }

        public void HideGuide()
        {
            CDLogger.Log("[Guide] HideGuide called", CDLogType.UI);
            m_GuidePath = null;
            m_CurrentShowingKey = string.Empty;

            if (m_FingerInstance != null)
            {
                m_FingerInstance.gameObject.SetActive(false);
                m_FingerInstance.SetParent(m_OriginalRoot, false); // 원래 루트로 복귀
            }
        }

        private void EvaluateBestTarget(string _reason = "Manual")
        {
            if (m_GuidePath == null || m_GuidePath.Count == 0) return;
            
            if (m_IsDialogueActive)
            {
                if (m_FingerInstance != null) m_FingerInstance.gameObject.SetActive(false);
                return;
            }

            string bestKey = string.Empty;
            MonoBehaviour bestTarget = null;

            for (int i = m_GuidePath.Count - 1; i >= 0; i--)
            {
                string key = m_GuidePath[i].Trim();
                if (m_RegisteredTargets.TryGetValue(key, out var targets))
                {
                    var activeTarget = targets.FirstOrDefault(t => t != null && t.gameObject.activeInHierarchy);
                    if (activeTarget != null)
                    {
                        bestKey = key;
                        bestTarget = activeTarget;
                        break;
                    }
                }
            }

            if (bestTarget != null)
            {
                bool targetChanged = m_CurrentShowingKey != bestKey;
                if (targetChanged)
                {
                    CDLogger.Log($"[Guide] Target -> {bestKey} ({_reason})", CDLogType.UI);
                    m_CurrentShowingKey = bestKey;
                }

                bool fingerInactive = m_FingerInstance == null || !m_FingerInstance.gameObject.activeSelf;
                if (targetChanged || fingerInactive)
                    ActivateFinger(bestTarget.transform as RectTransform);
            }
            else
            {
                m_CurrentShowingKey = string.Empty;
                if (m_FingerInstance != null)
                {
                    m_FingerInstance.gameObject.SetActive(false);
                    m_FingerInstance.SetParent(m_OriginalRoot, false);
                }
            }
        }

        private void ActivateFinger(RectTransform _target)
        {
            if (m_FingerInstance == null || _target == null) return;
            if (m_IsDialogueActive) return;

            // [수정] 타겟의 자식으로 들어가서 움직임을 자동으로 따라가게 함
            m_FingerInstance.SetParent(_target, false);
            m_FingerInstance.gameObject.SetActive(true);
            
            // 타겟의 피봇을 고려한 중앙 좌표 계산
            Vector2 pivotOffset = new Vector2(
                _target.rect.width * (0.5f - _target.pivot.x),
                _target.rect.height * (0.5f - _target.pivot.y)
            );

            m_FingerInstance.localPosition = pivotOffset;
            m_FingerInstance.localScale = Vector3.one; 
        }
    }
}
