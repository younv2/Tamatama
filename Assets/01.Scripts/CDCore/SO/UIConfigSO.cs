/*
 UIConfigSO v0.1

기능 
    - UI 컨피그 데이터
 Todo
    -
 
 */
using UnityEngine;

namespace CD.Core
{
    [CreateAssetMenu(fileName = "UIConfig", menuName = "Config/UIConfig")]
    public class UIConfigSO : ScriptableObject
    {
        [Header("Canvas Settings")]
        public Vector2 ReferenceResolution = new Vector2(1920, 1080);
        [Range(0f, 1f)] public float MatchWidthOrHeight = 0.5f; // 0=Width, 1=Height
        public string SortingLayerName = "UI";
    }
}