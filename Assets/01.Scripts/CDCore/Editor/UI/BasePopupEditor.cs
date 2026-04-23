// [2026-03-15] AI로 작성됨
using CD.Core;
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BasePopup), true)]
public class BasePopupEditor : Editor
{
    public override void OnInspectorGUI()
    {
        if (GUI.skin == null || EditorStyles.boldLabel == null) return;

        serializedObject.Update();

        SerializedProperty iterator = serializedObject.GetIterator();
        bool enterChildren = true;
        bool hasDrawnDivider = false;

        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (iterator.propertyPath == "m_Script")
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.PropertyField(iterator);
                }
                continue;
            }

            // 1. 이 변수가 실제로 어느 클래스에서 작성된 건지 역추적해서 찾습니다.
            Type declaringType = GetFieldDeclaringType(target.GetType(), iterator.propertyPath);

            // 2. 찾은 클래스가 BasePopup을 상속받은 자식 클래스일 때만 선을 긋습니다.
            if (declaringType != null && declaringType.IsSubclassOf(typeof(BasePopup)) && !hasDrawnDivider)
            {
                EditorGUILayout.Space(15);
                if (GUILayout.Button("Base팝업 컴포넌트 세팅", GUILayout.Height(30)))
                {
                    AssignBaseProperties();
                }
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("[Derived Property]", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                hasDrawnDivider = true;
            }

            EditorGUILayout.PropertyField(iterator, true);
        }

        

        serializedObject.ApplyModifiedProperties();
    }

    private void AssignBaseProperties()
    {
        BasePopup popup = (BasePopup)target;
        Undo.RecordObject(popup, "Base팝업 컴포넌트 세팅");

        AssignField(serializedObject, "m_TitleTxt", typeof(TextUI));
        AssignField(serializedObject, "m_CloseBtn", typeof(CDButton));
        AssignField(serializedObject, "m_CloseCensor", typeof(CDButton));

        serializedObject.ApplyModifiedProperties();
        Debug.Log($"[BasePopupEditor] {popup.name}의 기본 속성 자동 할당 완료.");
    }

    private void AssignField(SerializedObject so, string fieldName, Type type)
    {
        SerializedProperty property = so.FindProperty(fieldName);
        if (property == null || property.objectReferenceValue != null) return;

        BasePopup popup = (BasePopup)target;
        string targetName = fieldName.Replace("m_", "");
        
        if (fieldName == "m_TitleTxt") targetName = "Title";
        
        Transform[] children = popup.GetComponentsInChildren<Transform>(true);
        foreach (var child in children)
        {
            if (child.name.Equals(targetName, StringComparison.OrdinalIgnoreCase))
            {
                Component comp = child.GetComponent(type);
                if (comp != null)
                {
                    property.objectReferenceValue = comp;
                    return;
                }
            }
        }
    }

    private Type GetFieldDeclaringType(Type type, string fieldName)
    {
        while (type != null && type != typeof(MonoBehaviour))
        {
            FieldInfo field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

            if (field != null) return type; 

            type = type.BaseType; 
        }
        return null;
    }
}