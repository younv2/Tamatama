using CD.Core;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEngine;

namespace CD.Editor
{
    [CustomEditor(typeof(TextUI), true)]
    [CanEditMultipleObjects]
    public class CDTextUIEditor : TMP_EditorPanelUI
    {
        private SerializedProperty m_LocalizerProp;

        protected override void OnEnable()
        {
            // 부모(TMP)의 초기화 먼저 실행
            base.OnEnable();

            // 우리가 추가한 Localizer 변수 찾기
            m_LocalizerProp = serializedObject.FindProperty("m_Localizer");
        }

        public override void OnInspectorGUI()
        {
            if (GUI.skin == null) return;

            serializedObject.Update();

            EditorGUILayout.LabelField("Localization Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(m_LocalizerProp);

            serializedObject.ApplyModifiedProperties();

            // 2. 구분선 하나 그어주기
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            EditorGUILayout.Space(10);

            // 3. TMP 원래 에디터 화면 그리기 (폰트, 컬러 등)
            base.OnInspectorGUI();
        }
    }
}