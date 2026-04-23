using CD.Core;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEngine;

namespace CD.Editor
{
    [CustomEditor(typeof(TextWorld), true)]
    [CanEditMultipleObjects]
    public class CDTextWorldEditor : TMP_EditorPanel
    {
        private SerializedProperty m_LocalizerProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            m_LocalizerProp = serializedObject.FindProperty("m_Localizer");
        }

        public override void OnInspectorGUI()
        {
            if (GUI.skin == null) return;

            serializedObject.Update();

            EditorGUILayout.LabelField("Localization Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(m_LocalizerProp);

            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            EditorGUILayout.Space(10);

            base.OnInspectorGUI();
        }
    }
}