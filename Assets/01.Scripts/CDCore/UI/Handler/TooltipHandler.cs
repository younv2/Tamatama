using System.Collections.Generic;
using UnityEngine;
using CD.Core;

namespace CD.Core.UGUI
{
    public enum TooltipType
    {
        Base,
    }

    public class TooltipHandler
    {
        private Dictionary<TooltipType, SimpleObjectPool<BaseTooltip>> m_TooltipPools = new();

        private BaseTooltip m_CurrentTooltip;
        private TooltipType m_CurrentType;

        public void Init()
        {
            LoadAndCreatePool(TooltipType.Base, "Prefabs/UI/Tooltip/BaseTooltip.prefab");
        }

        private void LoadAndCreatePool(TooltipType _type, string _path)
        {
            ResourcesSystem.Instance.LoadResourceAsync<GameObject>(_path).ForgetWithFinishCallback((prefab) =>
            {
                if (UIManager.Instance.TryGetCanvasRoot(CanvasType.System_Overlay, out var root))
                {
                    var pool = new SimpleObjectPool<BaseTooltip>();
                    pool.Init(prefab.GetComponent<BaseTooltip>(), root);
                    m_TooltipPools.Add(_type, pool);
                }
            });
        }

        public void ShowTooltip(TooltipType _type, object _data, Vector2 _screenPosition)
        {
            HideTooltip();

            if (m_TooltipPools.TryGetValue(_type, out var pool))
            {
                m_CurrentTooltip = pool.Get();
                m_CurrentType = _type;

                m_CurrentTooltip.SetInfo(_data);
                m_CurrentTooltip.SetPosition(_screenPosition);
            }
        }

        public void HideTooltip()
        {
            if (m_CurrentTooltip != null)
            {
                m_TooltipPools[m_CurrentType].Release(m_CurrentTooltip);
                m_CurrentTooltip = null;
            }
        }
    }
}