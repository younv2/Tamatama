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
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("[Derived Property]", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                hasDrawnDivider = true;
            }

            EditorGUILayout.PropertyField(iterator, true);
        }

        serializedObject.ApplyModifiedProperties();
    }

    // 변수의 '진짜 소속(선언된 클래스)'을 찾아내는 특수 함수
    private Type GetFieldDeclaringType(Type type, string fieldName)
    {
        while (type != null && type != typeof(MonoBehaviour))
        {
            // 현재 타입에 해당 변수가 있는지 검사 (부모/자식 상관없이 직접 쓴 것만)
            FieldInfo field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

            if (field != null) return type; // 찾았다면 그 클래스 타입을 반환

            type = type.BaseType; // 못 찾았다면 부모 클래스로 한 단계 올라가서 다시 탐색
        }
        return null;
    }
}