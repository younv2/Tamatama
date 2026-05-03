using UnityEditor;
using UnityEngine;
using CD.Core;

[CustomEditor(typeof(CDToggleButton))]
[CanEditMultipleObjects]
public class CDToggleButtonEditor : Editor
{
    private SerializedProperty m_OnObject;
    private SerializedProperty m_OffObject;
    private SerializedProperty m_AutoToggle;
    private SerializedProperty m_Text;
    private SerializedProperty m_CooldownTime;
    private SerializedProperty m_Interactable;
    
    // Base Button Properties
    private SerializedProperty m_Transition;
    private SerializedProperty m_Navigation;
    private SerializedProperty m_OnClickEvent;

    private bool m_ShowBaseSettings = false;

    private void OnEnable()
    {
        m_OnObject = serializedObject.FindProperty("m_OnObject");
        m_OffObject = serializedObject.FindProperty("m_OffObject");
        m_AutoToggle = serializedObject.FindProperty("m_AutoToggle");
        
        // From CDButton
        m_Text = serializedObject.FindProperty("m_Text");
        m_CooldownTime = serializedObject.FindProperty("cooldownTime");
        
        // From UnityEngine.UI.Selectable / Button
        m_Interactable = serializedObject.FindProperty("m_Interactable");
        m_Transition = serializedObject.FindProperty("m_Transition");
        m_Navigation = serializedObject.FindProperty("m_Navigation");
        m_OnClickEvent = serializedObject.FindProperty("m_OnClick");
    }

    public override void OnInspectorGUI()
    {
        if (GUI.skin == null) return;

        serializedObject.Update();

        // Script field
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
        }

        EditorGUILayout.Space(5);

        // 1. Visuals
        EditorGUILayout.LabelField("[ Visuals ]", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("helpBox");
        {
            EditorGUILayout.PropertyField(m_OnObject);
            EditorGUILayout.PropertyField(m_OffObject);
            EditorGUILayout.PropertyField(m_Text);
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(5);

        // 2. Settings
        EditorGUILayout.LabelField("[ Settings ]", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("helpBox");
        {
            EditorGUILayout.PropertyField(m_AutoToggle);
            EditorGUILayout.PropertyField(m_CooldownTime);
            EditorGUILayout.PropertyField(m_Interactable);
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(5);

        // 3. Base Button Settings (Foldout)
        m_ShowBaseSettings = EditorGUILayout.Foldout(m_ShowBaseSettings, "Base Button Properties", true);
        if (m_ShowBaseSettings)
        {
            EditorGUILayout.BeginVertical("helpBox");
            {
                EditorGUILayout.PropertyField(m_Transition);
                EditorGUILayout.PropertyField(m_Navigation);
                EditorGUILayout.Space(5);
                EditorGUILayout.PropertyField(m_OnClickEvent);
            }
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(10);

        // Play Mode Helper
        if (Application.isPlaying)
        {
            CDToggleButton toggle = (CDToggleButton)target;
            EditorGUILayout.LabelField("[ Runtime State ]", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal("helpBox");
            {
                EditorGUILayout.LabelField("Is On: ", GUILayout.Width(60));
                
                Color originalColor = GUI.color;
                GUI.color = toggle.IsOn ? Color.green : Color.gray;
                EditorGUILayout.LabelField(toggle.IsOn ? "ON" : "OFF", EditorStyles.whiteBoldLabel);
                GUI.color = originalColor;
                
                if (GUILayout.Button("Toggle", GUILayout.Width(60)))
                {
                    toggle.SetIsOn(!toggle.IsOn);
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        serializedObject.ApplyModifiedProperties();
    }
}
