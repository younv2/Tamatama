#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

public class DuplicateAddressablePathWindow : EditorWindow
{
    private Vector2 scrollPosition;
    private List<string> duplicatedPaths;

    public static void ShowWindow(List<string> _dupPaths)
    {
        var window = GetWindow<DuplicateAddressablePathWindow>("중복된 어드레서블 경로");
        window.duplicatedPaths = _dupPaths;
        window.minSize = new Vector2(600, 400);
        window.ShowUtility();
    }

    private void OnGUI()
    {
        if (GUI.skin == null) return;

        if (duplicatedPaths == null || duplicatedPaths.Count == 0)
        {
            EditorGUILayout.HelpBox("중복된 경로가 없습니다.", MessageType.Info);
            return;
        }

        EditorGUILayout.LabelField("중복된 어드레서블 경로", EditorStyles.boldLabel);
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("아래 중복된 경로 문제를 해결한 후 다시 시도해주세요.", MessageType.Warning);
        EditorGUILayout.Space();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        for (int i = 0; i < duplicatedPaths.Count; i++)
        {
            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField($"중복 항목 #{i + 1}", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(duplicatedPaths[i], MessageType.Error);
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        if (GUILayout.Button("확인", GUILayout.Height(30))) Close();
    }
}

public class AddressableEditor
{
    private const string ROOT = "Assets/02.Resources/";
    private const string BUILTIN = "BuiltIn";
    private const string REMOTE = "Remote";


    [MenuItem("CD/Addressables/AutoSetUpOnlyBuiltIn")]
    public static void SetUpAddressableAssets_OnlyBuiltIn()
    {
        var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
        if (settings == null)
        {
            EditorUtility.DisplayDialog("Addressables", "AddressableAssetSettings 를 찾을 수 없습니다.", "확인");
            return;
        }

        bool clearExistingGroups = EditorUtility.DisplayDialog(
            "기존 그룹 초기화",
            "Auto Setup 전에 기존에 그룹핑된 것들을 모두 지우고 새로 그룹핑을 진행하시겠습니까?\n별도로 작업중이시던게 없다면 가급적 Auto Setup에 맡기는걸 권장합니다.",
            "예, 모두 지우고 진행",
            "아니오, 유지하고 진행");


        if (clearExistingGroups)
        {
            var groupsToRemove = new List<AddressableAssetGroup>();
            foreach (var g in settings.groups)
            {
                if (g == null) continue;
                if (g.Name == "Default Local Group" || g.Name == "Built In Data") continue;
                groupsToRemove.Add(g);
            }
            foreach (var g in groupsToRemove) settings.RemoveGroup(g);

            Debug.Log($"{groupsToRemove.Count}개의 기존 어드레서블 그룹이 삭제되었습니다.");
        }


        var guids = AssetDatabase.FindAssets("", new[] { ROOT });
        var paths = new List<string>(guids.Length);
        var folderPaths = new List<string>();
        foreach (var guid in guids)
        {
            var p = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(p)) continue;
            if (AssetDatabase.IsValidFolder(p))
            {
                folderPaths.Add(p);
                continue;
            }
            if (!p.StartsWith(ROOT)) continue;
            paths.Add(p);
        }
        var addressToPathMap = new Dictionary<string, string>(paths.Count, StringComparer.OrdinalIgnoreCase);
        var duplicatedPaths = new List<string>();
        foreach (var path in paths)
        {
            string rel = path.Substring(ROOT.Length);
            string[] seg = rel.Split('/');
            if (seg.Length <= 1) continue;
            if (seg[0] != BUILTIN && seg[0] != REMOTE) continue;

            string normalized = string.Join("/", seg, 1, seg.Length - 1);
            if (addressToPathMap.TryGetValue(normalized, out var exist))
                duplicatedPaths.Add($"경로 중복 발견: '{normalized}'\n- 첫 번째 위치: {exist}\n- 두 번째 위치: {path}");
            else
                addressToPathMap[normalized] = path;
        }

        if (duplicatedPaths.Count > 0)
        {
            EditorUtility.DisplayDialog("중복된 어드레서블 경로 발견",
                $"{duplicatedPaths.Count}개의 중복된 경로가 발견되었습니다. 자세한 내용은 별도 창에서 확인하세요.",
                "확인");
            DuplicateAddressablePathWindow.ShowWindow(duplicatedPaths);
            Debug.LogError($"{duplicatedPaths.Count}개의 중복된 어드레서블 경로가 발견되었습니다. 자세한 내용은 별도 창을 확인하세요.");
            return;
        }


        var groupCache = new Dictionary<string, AddressableAssetGroup>(StringComparer.Ordinal);
        int total = folderPaths.Count, processed = 0;

        try
        {
            AssetDatabase.StartAssetEditing();

            foreach (var path in folderPaths)
            {
                EditorUtility.DisplayProgressBar("Rvd Addressables Auto SetUp", path,
                    total == 0 ? 1f : (float)processed / total);
                processed++;

                string rel = path.Substring(ROOT.Length);

                string[] seg = rel.Split('/');
                if (seg.Length <= 1) continue;
                if (seg[0] != BUILTIN && seg[0] != REMOTE) continue;



                bool isBuiltIn = seg[0] == BUILTIN;
                string typeTag = isBuiltIn ? "BuiltIn" : "Remote";
                string category = seg.Length > 1 ? seg[1] : "";
                string normalized = string.Join("/", seg, 1, seg.Length - 1);

                if (category == "Sounds")
                {
                    if (seg.Length > 3) continue;
                }
                else
                    if (seg.Length > 2) continue;


                string groupName, labelName;
                if (category == "Sounds")
                {
                    if (seg.Length < 3) continue;
                    string sub = seg[2];
                    groupName = $"{category}_{sub}_{typeTag}";
                    labelName = $"{category}_{sub}_{typeTag}";
                }
                else
                {
                    groupName = $"{category}_{typeTag}";
                    labelName = $"{category}_{typeTag}";
                }

                if (!groupCache.TryGetValue(groupName, out var group) || group == null)
                {
                    group = settings.FindGroup(groupName) ?? settings.CreateGroup(groupName, false, false, true, null);

                    var schema = group.GetSchema<BundledAssetGroupSchema>();
                    if (schema == null) schema = group.AddSchema<BundledAssetGroupSchema>();
                    ConfigureSchemaBuildLoad(schema, settings, true); // 강제로 Local
                    schema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
                    schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
                    schema.IncludeInBuild = true;
                    schema.AssetLoadMode = UnityEngine.ResourceManagement.ResourceProviders.AssetLoadMode.RequestedAssetAndDependencies;

                    groupCache[groupName] = group;
                }

                var guid = AssetDatabase.AssetPathToGUID(path);
                var entry = settings.CreateOrMoveEntry(guid, group);
                entry.address = normalized;

                string labelNameLower = labelName.ToLowerInvariant();
                settings.AddLabel(labelNameLower);
                RemoveAllLabels(entry);
                entry.SetLabel(labelNameLower, true);
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            EditorUtility.ClearProgressBar();
        }

        EditorUtility.SetDirty(settings);

        Debug.Log("어드레서블 에셋 설정이 완료되었습니다.");

        AssetDatabase.SaveAssets();

        AssetDatabase.Refresh();

    }


    private static void ConfigureSchemaBuildLoad(BundledAssetGroupSchema schema, AddressableAssetSettings settings, bool isBuiltIn)
    {
        string buildVar = isBuiltIn ? "Local.BuildPath" : "Remote.BuildPath";
        string loadVar = isBuiltIn ? "Local.LoadPath" : "Remote.LoadPath";
        schema.BuildPath.SetVariableByName(settings, buildVar);
        schema.LoadPath.SetVariableByName(settings, loadVar);
    }

    private static void RemoveAllLabels(AddressableAssetEntry entry)
    {
        var labels = new List<string>(entry.labels);
        foreach (var l in labels) entry.SetLabel(l, false);
    }


}
#endif
