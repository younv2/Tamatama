#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using System.IO;
using System;
using System.Linq;
using System.Reflection;

namespace CD.Core
{
    public static class EditorBuildMenu
    {
        private const string BUILD_MENU_FORMAT = "CD/Build/";
        private const string DEFINE_SEPARATOR = ";";

        private static string _currentBuildStatus = "";
        private static GUIStyle _statusStyle;

        #region DefineSymbols
        private static readonly string[] sDefineSymbol_MANUAL = { "MANUAL","ENABLE_LOG" };
        private static readonly string[] sDefineSymbol_Alpha = { "ALPHA", "ENABLE_LOG" };
        private static readonly string[] sDefineSymbol_Beta = { "BETA", "ENABLE_LOG" };
        #endregion

        #region GUI Status Display
        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            EditorApplication.delayCall += UpdateBuildStatus;
        }

        private static void OnSceneGUI(SceneView sceneView)
        {
            if (Event.current == null || GUI.skin == null) return;

            if (_statusStyle == null)
            {
                _statusStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 10,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = Color.white, background = MakeTex(100, 1, new Color(0.2f, 0.2f, 0.2f, 0.8f)) },
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(10, 10, 5, 5)
                };
            }

            Handles.BeginGUI();

            Vector2 size = new Vector2(100, 50);
            Vector2 position = new Vector2(sceneView.position.width - size.x - 10, 10);

            GUI.Box(new Rect(position, size), $"CurrentSymbol: {_currentBuildStatus}", _statusStyle);

            Handles.EndGUI();
        }
        #endregion

        #region Apply Settings
        [MenuItem(BUILD_MENU_FORMAT + "Manual / 0.Apply")]
        public static void Apply_Manual()
        {
            if (ShowApplyConfirmDialog("Manual"))
                ApplySettings(GetDefineSymbolsString(sDefineSymbol_MANUAL), "None", true);
        }
        [MenuItem(BUILD_MENU_FORMAT + "Alpha / 0.Apply")]
        public static void Apply_Alpha()
        {
            if (ShowApplyConfirmDialog("Alpha"))
                ApplySettings(GetDefineSymbolsString(sDefineSymbol_Alpha), "None", true);
        }
        [MenuItem(BUILD_MENU_FORMAT + "Beta / 0.Apply")]
        public static void Apply_Beta()
        {
            if (ShowApplyConfirmDialog("Beta"))
                ApplySettings(GetDefineSymbolsString(sDefineSymbol_Beta), "None", true);
        }

        #endregion

        #region Build Actions
        [MenuItem(BUILD_MENU_FORMAT + "Manual / 1.Build")]
        public static void Build_Manual()
        {
            if (ShowBuildConfirmDialog("Manual"))
                BuildWithDelay(false, "Manual", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "Alpha / 1.Build(IL2CPP)")]
        public static void Build_Alpha()
        {
            if (ShowBuildConfirmDialog("Alpha"))
                BuildWithDelay(false, "Alpha", BuildOptions.CleanBuildCache, true);
        }
        [MenuItem(BUILD_MENU_FORMAT + "Beta / 1.Build(IL2CPP)")]
        public static void Build_Beta()
        {
            if (ShowBuildConfirmDialog("Beta"))
                BuildWithDelay(false, "Beta", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_PLAYSTORE / 1.Build(IL2CPP)")]
        public static void Build_Develop_PlayStore()
        {
            if (ShowBuildConfirmDialog("Dev PlayStore APK"))
                BuildWithDelay(false, "Dev", BuildOptions.CleanBuildCache, true);
        }
        [MenuItem(BUILD_MENU_FORMAT + "Alpha / 1.Build(Mono)")]
        public static void Build_Alpha_Mono()
        {
            if (ShowBuildConfirmDialog("Alpha"))
                BuildWithDelay(false, "Alpha", BuildOptions.CleanBuildCache, true,true);
        }
        [MenuItem(BUILD_MENU_FORMAT + "Beta / 1.Build(Mono)")]
        public static void Build_Beta_Mono()
        {
            if (ShowBuildConfirmDialog("Beta"))
                BuildWithDelay(false, "Beta", BuildOptions.CleanBuildCache, true, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_PLAYSTORE / 1.Build(Mono)")]
        public static void Build_Develop_PlayStore_Mono()
        {
            if (ShowBuildConfirmDialog("Dev PlayStore APK"))
                BuildWithDelay(false, "Dev", BuildOptions.CleanBuildCache, true, true);
        }
        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_PLAYSTORE / 1.Build", true)]
        public static bool Validate_Build_Develop_PlayStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;
        }
        /*
        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_PLAYSTORE / 2.Build+Addressable")]
        public static void Build_Develop_PlayStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("Dev PlayStore APK + Addressable"))
                BuildWithAddressables(false, "Dev", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_PLAYSTORE / 2.Build+Addressable", true)]
        public static bool Validate_Build_Develop_PlayStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android && IsAddressablesAvailable();
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_APPLESTORE / 1.Build")]
        public static void Build_Develop_AppleStore()
        {
            if (ShowBuildConfirmDialog("Dev AppleStore"))
                BuildWithDelay(false, "Dev", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_APPLESTORE / 1.Build", true)]
        public static bool Validate_Build_Develop_AppleStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS;
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_APPLESTORE / 2.Build+Addressable")]
        public static void Build_Develop_AppleStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("Dev AppleStore + Addressable"))
                BuildWithAddressables(false, "Dev", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "0.Dev_APPLESTORE / 2.Build+Addressable", true)]
        public static bool Validate_Build_Develop_AppleStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS && IsAddressablesAvailable();
        }


        [MenuItem(BUILD_MENU_FORMAT + "1.QA_PLAYSTORE / 1.Build")]
        public static void Build_QA_PlayStore()
        {
            if (ShowBuildConfirmDialog("QA PlayStore APK"))
                BuildWithDelay(false, "QA", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_PLAYSTORE / 1.Build", true)]
        public static bool Validate_Build_QA_PlayStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_PLAYSTORE / 2.Build+Addressable")]
        public static void Build_QA_PlayStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("QA PlayStore APK + Addressable"))
                BuildWithAddressables(false, "QA", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_PLAYSTORE / 2.Build+Addressable", true)]
        public static bool Validate_Build_QA_PlayStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android && IsAddressablesAvailable();
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_APPLESTORE / 1.Build")]
        public static void Build_QA_AppleStore()
        {
            if (ShowBuildConfirmDialog("QA AppleStore"))
                BuildWithDelay(false, "QA", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_APPLESTORE / 1.Build", true)]
        public static bool Validate_Build_QA_AppleStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS;
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_APPLESTORE / 2.Build+Addressable")]
        public static void Build_QA_AppleStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("QA AppleStore + Addressable"))
                BuildWithAddressables(false, "QA", BuildOptions.CleanBuildCache, true);
        }

        [MenuItem(BUILD_MENU_FORMAT + "1.QA_APPLESTORE / 2.Build+Addressable", true)]
        public static bool Validate_Build_QA_AppleStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS && IsAddressablesAvailable();
        }



        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 1.ApkBuild")]
        public static void Build_Live_PlayStore()
        {
            if (ShowBuildConfirmDialog("Live PlayStore APK"))
                BuildWithDelay(false, "Live", BuildOptions.CleanBuildCache, false);
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 1.ApkBuild", true)]
        public static bool Validate_Build_Live_PlayStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 3.AabBuild[PAD]")]
        public static void Build_LiveAab_PlayStore()
        {
            if (ShowBuildConfirmDialog("Live PlayStore AAB (프로덕션)"))
                BuildWithDelay(true, "Live", BuildOptions.CleanBuildCache, false);
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 3.AabBuild[PAD]", true)]
        public static bool Validate_Build_LiveAab_PlayStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 2.ApkBuild+Addressable")]
        public static void Build_Live_PlayStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("Live PlayStore APK + Addressable"))
                BuildWithAddressables(false, "Live", BuildOptions.CleanBuildCache, false);
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 2.ApkBuild+Addressable", true)]
        public static bool Validate_Build_Live_PlayStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android && IsAddressablesAvailable();
        }
        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 4.AabBuild[PAD]+Addressable")]
        public static void Build_LiveAab_PlayStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("Live PlayStore AAB + Addressable"))
                BuildWithAddressables(true, "Live", BuildOptions.CleanBuildCache, false);
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_PLAYSTORE / 4.AabBuild[PAD]+Addressable", true)]
        public static bool Validate_Build_LiveAab_PlayStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android && IsAddressablesAvailable();
        }
        [MenuItem(BUILD_MENU_FORMAT + "2.Live_APPLESTORE / 1.Build")]
        public static void Build_Live_AppleStore()
        {
            if (ShowBuildConfirmDialog("Live AppleStore"))
                BuildWithDelay(false, "Live", BuildOptions.CleanBuildCache, false);
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_APPLESTORE / 1.Build", true)]
        public static bool Validate_Build_Live_AppleStore()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS;
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_APPLESTORE / 2.Build+Addressable")]
        public static void Build_Live_AppleStore_WithAddressable()
        {
            if (ShowBuildWithAddressableConfirmDialog("Live AppleStore + Addressable"))
                BuildWithAddressables(false, "Live", BuildOptions.CleanBuildCache, false);
        }

        [MenuItem(BUILD_MENU_FORMAT + "2.Live_APPLESTORE / 2.Build+Addressable", true)]
        public static bool Validate_Build_Live_AppleStore_WithAddressable()
        {
            return EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS && IsAddressablesAvailable();
        }
        */

        #endregion

        #region Addressables Functions
        [MenuItem(BUILD_MENU_FORMAT + "Addressables/Build")]
        public static void BuildAddressables()
        {
            if (!IsAddressablesAvailable())
            {
                EditorUtility.DisplayDialog("Addressables 없음",
                    "Addressables 패키지가 설치되지 않았습니다.", "확인");
                return;
            }

            if (EditorUtility.DisplayDialog("Addressables 빌드",
                "다음 작업을 순차적으로 진행합니다:\n\n" +
                "1. Addressables 빌드 캐시 클린\n" +
                "2. SetUp Addressables Only BuiltIn 실행\n" +
                "3. Addressables Content Build 실행\n\n" +
                "계속 진행하시겠습니까?",
                "진행", "취소"))
            {
                try
                {
                    EditorUtility.DisplayProgressBar("Addressables 빌드", "1/2: 캐시 클린 중...", 0.3f);

                    string projectPath = Application.dataPath.Replace("/Assets", "");
                    int deletedCount = 0;

                    string serverDataPath = Path.Combine(projectPath, "ServerData");
                    if (Directory.Exists(serverDataPath))
                    {
                        Directory.Delete(serverDataPath, true);
                        deletedCount++;
                        UnityEngine.Debug.Log("[ADDRESSABLES] ServerData 폴더 삭제됨");
                    }

                    string addressableDataPath = Path.Combine(projectPath, "Assets", "AddressableAssetsData");
                    if (Directory.Exists(addressableDataPath))
                    {
                        var binFiles = Directory.GetFiles(addressableDataPath, "addressables_content_state.bin", SearchOption.AllDirectories);
                        foreach (var binFile in binFiles)
                        {
                            File.Delete(binFile);
                            deletedCount++;
                            UnityEngine.Debug.Log($"[ADDRESSABLES] {binFile} 삭제됨");
                        }
                    }

                    string libraryCachePath = Path.Combine(projectPath, "Library", "com.unity.addressables");
                    if (Directory.Exists(libraryCachePath))
                    {
                        Directory.Delete(libraryCachePath, true);
                        deletedCount++;
                        UnityEngine.Debug.Log("[ADDRESSABLES] Library 캐시 삭제됨");
                    }

                    AssetDatabase.Refresh();
                    UnityEngine.Debug.Log($"[ADDRESSABLES] 캐시 클린 완료: {deletedCount}개 항목 삭제");

                    EditorUtility.DisplayProgressBar("Addressables 빌드", "2/2: SetUp 실행 중...", 0.7f);

                    UnityEngine.Debug.Log("[ADDRESSABLES] RvdAddressableEditor 타입 검색 시작...");

                    var possibleTypes = new string[]
                    {
                        "Assets.Scripts.RVD.Editor.RvdAddressableEditor",
                        "Assets.Scripts.RVD.Editor.RvdAddressableEditor,Assembly-CSharp-Editor",
                        "Assets.Scripts.RVD.Editor.RvdAddressableEditor,Assembly-CSharp",
                        "RvdAddressableEditor"
                    };

                    System.Type type = null;
                    foreach (var typeName in possibleTypes)
                    {
                        type = System.Type.GetType(typeName);
                        UnityEngine.Debug.Log($"[ADDRESSABLES] 타입 검색: '{typeName}' -> {(type != null ? "발견" : "없음")}");
                        if (type != null) break;
                    }

                    if (type == null)
                    {
                        UnityEngine.Debug.LogError("[ADDRESSABLES] RvdAddressableEditor 타입을 찾을 수 없습니다!");
                    }
                    else
                    {
                        UnityEngine.Debug.Log($"[ADDRESSABLES] 타입 발견: {type.FullName}");

                        var method = type.GetMethod("SetUpAddressableAssets_OnlyBuiltIn",
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                        if (method == null)
                        {
                            UnityEngine.Debug.LogError("[ADDRESSABLES] SetUpAddressableAssets_OnlyBuiltIn 메서드를 찾을 수 없습니다!");

                            var methods = type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                            UnityEngine.Debug.Log($"[ADDRESSABLES] 사용 가능한 정적 메서드들: {string.Join(", ", methods.Select(m => m.Name))}");
                        }
                        else
                        {
                            UnityEngine.Debug.Log("[ADDRESSABLES] 메서드 발견, 실행 중...");
                            method.Invoke(null, null);
                            UnityEngine.Debug.Log("[ADDRESSABLES] SetUpAddressableAssets_OnlyBuiltIn 실행 완료!");

                            EditorUtility.DisplayProgressBar("Addressables 빌드", "3/3: Addressables Content Build 실행 중...", 0.9f);
                            RunAddressablesBuild();
                        }
                    }

                    EditorUtility.DisplayProgressBar("Addressables 빌드", "완료!", 1.0f);
                    System.Threading.Thread.Sleep(500);
                }
                catch (System.Exception ex)
                {
                    UnityEngine.Debug.LogError($"[ADDRESSABLES] 오류: {ex.Message}\n스택 트레이스: {ex.StackTrace}");
                }
                finally
                {
                    EditorUtility.ClearProgressBar();
                }

                EditorUtility.DisplayDialog("완료", "Addressables 빌드가 완료되었습니다!", "확인");
            }
        }
        #endregion

        #region Debug Menu
        [MenuItem(BUILD_MENU_FORMAT + "Debug/Check Google PAD")]
        public static void DebugGooglePAD()
        {
            var type = FindGoogleBundletoolType();
            if (type == null)
            {
                EditorUtility.DisplayDialog("Google Play Plugins 없음",
                    "Google Play Plugins for Unity가 설치되지 않았습니다.\n설치: Window > Package Manager", "확인");
                return;
            }

            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name.Contains("Build"))
                .Select(m => $"{m.Name}({string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name))})")
                .ToList();

            string msg = $"발견: {type.FullName}\nBuild 메서드:\n{string.Join("\n", methods)}";
            EditorUtility.DisplayDialog("PAD 디버그", msg, "확인");
        }

        [MenuItem(BUILD_MENU_FORMAT + "Debug/Show Build Settings")]
        public static void ShowBuildSettings()
        {
            var group = GetBuildTargetGroup();
            var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);

            string msg = $"=== 현재 빌드 설정 ===\n" +
                         $"Build Target: {EditorUserBuildSettings.activeBuildTarget}\n" +
                         $"Development Build: {EditorUserBuildSettings.development}\n" +
                         $"Scripting Backend: {PlayerSettings.GetScriptingBackend(NamedBuildTarget.FromBuildTargetGroup(group))}\n" +
                         $"Target Architecture: {PlayerSettings.Android.targetArchitectures}\n" +
                         $"Split Application Binary: {PlayerSettings.Android.splitApplicationBinary}\n" +
                         $"Build App Bundle: {EditorUserBuildSettings.buildAppBundle}\n" +
                         $"Define Symbols: {defines}";

            EditorUtility.DisplayDialog("빌드 설정", msg, "확인");
        }
        #endregion

        #region Helper

        #region Core Build Logic
        private static void BuildWithAddressables(bool appBundle, string saveFilePrefix, BuildOptions buildOptions, bool isDevelopmentBuild)
        {
            UnityEngine.Debug.Log($"[BUILD+ADDRESSABLES] 통합 빌드 시작: {saveFilePrefix}");

            try
            {
                EditorUtility.DisplayProgressBar("Build + Addressables", "0/5: Apply Settings 중...", 0.05f);
                string defineSymbols = GetDefineSymbolsForEnvironment(saveFilePrefix);
                UnityEngine.Debug.Log($"[BUILD+ADDRESSABLES] Apply Settings 시작: {saveFilePrefix}");

                EditorUtility.DisplayProgressBar("Build + Addressables", "1/5: Addressables 캐시 클린 중...", 0.2f);

                string projectPath = Application.dataPath.Replace("/Assets", "");
                int deletedCount = 0;

                string serverDataPath = Path.Combine(projectPath, "ServerData");
                if (Directory.Exists(serverDataPath))
                {
                    Directory.Delete(serverDataPath, true);
                    deletedCount++;
                    UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] ServerData 폴더 삭제됨");
                }

                string addressableDataPath = Path.Combine(projectPath, "Assets", "AddressableAssetsData");
                if (Directory.Exists(addressableDataPath))
                {
                    var binFiles = Directory.GetFiles(addressableDataPath, "addressables_content_state.bin", SearchOption.AllDirectories);
                    foreach (var binFile in binFiles)
                    {
                        File.Delete(binFile);
                        deletedCount++;
                    }
                }

                string libraryCachePath = Path.Combine(projectPath, "Library", "com.unity.addressables");
                if (Directory.Exists(libraryCachePath))
                {
                    Directory.Delete(libraryCachePath, true);
                    deletedCount++;
                    UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] Library 캐시 삭제됨");
                }

                AssetDatabase.Refresh();
                UnityEngine.Debug.Log($"[BUILD+ADDRESSABLES] 캐시 클린 완료: {deletedCount}개 항목 삭제");

                EditorUtility.DisplayProgressBar("Build + Addressables", "2/5: Addressables SetUp 실행 중...", 0.4f);

                var type = System.Type.GetType("Assets.Scripts.RVD.Editor.RvdAddressableEditor,Assembly-CSharp-Editor");
                if (type != null)
                {
                    var method = type.GetMethod("SetUpAddressableAssets_OnlyBuiltIn",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (method != null)
                    {
                        UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] SetUpAddressableAssets_OnlyBuiltIn 실행 중...");
                        method.Invoke(null, null);
                        UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] SetUp 완료!");
                    }
                }

                EditorUtility.DisplayProgressBar("Build + Addressables", "3/5: Addressables Content Build 중...", 0.6f);

                var settingsType = System.Type.GetType("UnityEditor.AddressableAssets.Settings.AddressableAssetSettings,Unity.Addressables.Editor");
                if (settingsType != null)
                {
                    var buildMethod = settingsType.GetMethod("BuildPlayerContent",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
                        null, System.Type.EmptyTypes, null);
                    if (buildMethod != null)
                    {
                        UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] Addressables Content Build 시작...");
                        buildMethod.Invoke(null, null);
                        UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] Addressables 빌드 완료!");
                    }
                }

                EditorUtility.DisplayProgressBar("Build + Addressables", "4/5: Unity 앱 빌드 중...", 0.8f);
                UnityEngine.Debug.Log("[BUILD+ADDRESSABLES] Unity 앱 빌드 시작...");

                BuildWithDelay(appBundle, saveFilePrefix, buildOptions, isDevelopmentBuild);
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"[BUILD+ADDRESSABLES] 오류 발생: {ex.Message}");
                EditorUtility.DisplayDialog("빌드 실패", $"Build + Addressables 실패:\n{ex.Message}", "확인");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static string GetDefineSymbolsForEnvironment(string environment)
        {
            return environment.ToUpper() switch
            {
                "ALPHA" => GetDefineSymbolsString(sDefineSymbol_Alpha),
                "BETA" => GetDefineSymbolsString(sDefineSymbol_Beta),
                _ => GetDefineSymbolsString(sDefineSymbol_MANUAL)
            };
        }

        private static void BuildWithDelay(bool appBundle, string saveFilePrefix, BuildOptions buildOptions, bool isDevelopmentBuild, bool isMono = false)
        {
            bool isLive = saveFilePrefix.Equals("Live", StringComparison.OrdinalIgnoreCase);
            bool isLiveAAB = isLive && appBundle;

            UnityEngine.Debug.Log($"[BUILDMENU] 빌드 시작: {saveFilePrefix} (AAB: {appBundle}, Live AAB: {isLiveAAB})");

            string defineSymbols = GetDefineSymbolsForEnvironment(saveFilePrefix);
            UnityEngine.Debug.Log($"[BUILDMENU] Apply Settings 시작: {saveFilePrefix}");
            ApplySettings(defineSymbols, saveFilePrefix, isDevelopmentBuild);

            // 플랫폼별 설정
            ConfigurePlatformSettings(GetBuildTarget(), isLiveAAB, isMono);

            if (EditorUserBuildSettings.development && !isLiveAAB)
            {
                buildOptions |= BuildOptions.Development;
                buildOptions |= BuildOptions.AllowDebugging;
                UnityEngine.Debug.Log("[BUILDMENU] BuildOptions에 Development Build 추가");
            }
            else
            {
                buildOptions &= ~BuildOptions.Development;
                buildOptions &= ~BuildOptions.AllowDebugging;
                UnityEngine.Debug.Log("[BUILDMENU] BuildOptions에서 Development Build 제거");
            }

            UnityEngine.Debug.Log($"[BUILDMENU] 최종 BuildOptions: {buildOptions}");
            BuildInstallFile(appBundle, saveFilePrefix, buildOptions);
        }

        private static void ApplySettings(string defineSymbols, string addressableProfileName, bool isDevelopmentBuild)
        {
            UnityEngine.Debug.Log($"[APPLY] {addressableProfileName} 설정 적용 시작");

            var group = GetBuildTargetGroup();
            bool isLive = addressableProfileName.Equals("Live", StringComparison.OrdinalIgnoreCase);

            EditorUserBuildSettings.development = isDevelopmentBuild && !isLive;
            EditorUserBuildSettings.allowDebugging = isDevelopmentBuild && !isLive;

            PlayerSettings.SetScriptingDefineSymbolsForGroup(group, defineSymbols);
            AssetDatabase.SaveAssets();

            // Apply에서도 플랫폼 설정 전체 적용
            ConfigurePlatformSettings(GetBuildTarget(), isLive); // Live Apply시에는 AAB 설정

            UpdateBuildStatus();

            UnityEngine.Debug.Log($"[APPLY] Define Symbols 적용됨: {defineSymbols}");
            UnityEngine.Debug.Log($"[APPLY] Development Build: {EditorUserBuildSettings.development}");
        }

        public static BuildReport BuildInstallFile(bool appBundle, string saveFilePrefix, BuildOptions buildOptions)
        {
            BuildTarget buildTarget = GetBuildTarget();
            bool isLive = saveFilePrefix.Equals("Live", StringComparison.OrdinalIgnoreCase);
            bool isLiveAAB = isLive && appBundle;

            EditorUserBuildSettings.buildAppBundle = appBundle;

            string buildPath = PrepareBuildPath(saveFilePrefix, buildTarget, appBundle, out string savePath);
            string[] scenePaths = GetBuildScenes();
            ValidateScenes(scenePaths);

            BuildReport report = null;

            if (isLiveAAB && buildTarget == BuildTarget.Android)
            {
                report = BuildWithGooglePAD(scenePaths, buildPath, buildOptions);
            }
            else
            {
                BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
                {
                    scenes = scenePaths,
                    locationPathName = buildPath,
                    target = buildTarget,
                    options = buildOptions
                };
                report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            }

            HandleBuildResult(report, buildPath, savePath, appBundle, buildTarget);
            return report;
        }
        #endregion

        #region Helper Methods - GUI
        private static Texture2D MakeTex(int width, int height, Color col)
        {
            Color[] pix = new Color[width * height];
            for (int i = 0; i < pix.Length; i++)
                pix[i] = col;

            Texture2D result = new Texture2D(width, height);
            result.SetPixels(pix);
            result.Apply();
            return result;
        }

        private static void UpdateBuildStatus()
        {
            var group = GetBuildTargetGroup();
            var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);

            if (defines.Contains("MANUAL"))
                _currentBuildStatus = "MANUAL";
            else if (defines.Contains("KD"))
                _currentBuildStatus = "KD";
            else if (defines.Contains("DEV"))
                _currentBuildStatus = "DEV";
            else if (defines.Contains("LOCAL"))
                _currentBuildStatus = "LOCAL";
            else if (defines.Contains("QA"))
                _currentBuildStatus = "QA";
            else if (defines.Contains("LIVE"))
                _currentBuildStatus = "LIVE";
            else if (defines.Contains("ALPHA"))
                _currentBuildStatus = "ALPHA";
            else if (defines.Contains("BETA"))
                _currentBuildStatus = "BETA";
            else
                _currentBuildStatus = "UNKNOWN";
        }
        #endregion

        #region Helper Methods - Build Settings
        private static string GetDefineSymbolsString(params string[] symbols) => string.Join(DEFINE_SEPARATOR, symbols);
        #endregion

        #region Helper Methods - Platform Configuration
        private static void ConfigurePlatformSettings(BuildTarget buildTarget, bool isLiveAAB = false, bool isMono = false)
        {
            var namedTarget = NamedBuildTarget.FromBuildTargetGroup(GetBuildTargetGroup());
            
            if (buildTarget == BuildTarget.Android)
            {
                if (isLiveAAB)
                {
                    // Live AAB 빌드: IL2CPP + ARMv7 + ARM64 + Split 설정
                    UnityEngine.Debug.Log("[CONFIG] Live AAB 설정 적용: IL2CPP + ARMv7 + ARM64 + Split");
                    if (isMono)
                    {
                        PlayerSettings.SetScriptingBackend(namedTarget, ScriptingImplementation.Mono2x);
                    }
                    else
                    {
                        PlayerSettings.SetScriptingBackend(namedTarget, ScriptingImplementation.IL2CPP);
                        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;  // 여기를 둘 다로 변경
                    }
                    PlayerSettings.Android.splitApplicationBinary = true;
                    EditorUserBuildSettings.buildAppBundle = true;
                    EditorUserBuildSettings.allowDebugging = false;
                    EditorUserBuildSettings.connectProfiler = false;
                    EditorUserBuildSettings.androidCreateSymbolsZip = false;
                }
                else
                {
                    // 모든 APK 빌드: IL2CPP + ARMv7 + ARM64
                    UnityEngine.Debug.Log("[CONFIG] APK 설정 적용: IL2CPP + ARMv7 + ARM64 + Split 해제");
                    if(isMono)
                    {
                        PlayerSettings.SetScriptingBackend(namedTarget, ScriptingImplementation.Mono2x);
                    }
                    else
                    {
                        PlayerSettings.SetScriptingBackend(namedTarget, ScriptingImplementation.IL2CPP);
                        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;  // 여기를 둘 다로 변경
                    }
                    PlayerSettings.Android.splitApplicationBinary = false;
                    EditorUserBuildSettings.buildAppBundle = false;
                }
            }   
            else if (buildTarget == BuildTarget.iOS)
            {
                UnityEngine.Debug.Log("ios면 아무것도 하지않음");
            }
            else
            {
                PlayerSettings.SetScriptingBackend(namedTarget, ScriptingImplementation.IL2CPP);
            }

            // 설정 적용 후 로그
            UnityEngine.Debug.Log($"[CONFIG] Scripting Backend: {PlayerSettings.GetScriptingBackend(namedTarget)}");
            if (buildTarget == BuildTarget.Android)
            {
                UnityEngine.Debug.Log($"[CONFIG] Target Architectures: {PlayerSettings.Android.targetArchitectures}");
                UnityEngine.Debug.Log($"[CONFIG] Split Application Binary: {PlayerSettings.Android.splitApplicationBinary}");
                UnityEngine.Debug.Log($"[CONFIG] Build App Bundle: {EditorUserBuildSettings.buildAppBundle}");
            }
        }

        private static BuildTarget GetBuildTarget()
        {
#if UNITY_STANDALONE_WIN
            return BuildTarget.StandaloneWindows64;
#elif UNITY_STANDALONE_LINUX
            return BuildTarget.StandaloneLinux64;
#elif UNITY_IOS
            return BuildTarget.iOS;
#elif UNITY_ANDROID
            return BuildTarget.Android;
#else
            throw new PlatformNotSupportedException("지원하지 않는 플랫폼입니다!");
#endif
        }

        private static BuildTargetGroup GetBuildTargetGroup()
        {
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX
            return BuildTargetGroup.Standalone;
#elif UNITY_IOS
            return BuildTargetGroup.iOS;
#elif UNITY_ANDROID
            return BuildTargetGroup.Android;
#else
            throw new PlatformNotSupportedException("지원하지 않는 플랫폼입니다!");
#endif
        }

        private static string GetBuildExtension(BuildTarget buildTarget, bool appBundle)
        {
            return buildTarget switch
            {
                BuildTarget.Android => appBundle ? "aab" : "apk",
                BuildTarget.StandaloneWindows => "exe",
                BuildTarget.StandaloneWindows64 => "exe",
                BuildTarget.StandaloneLinux64 => "x86_64",
                BuildTarget.iOS => "",
                _ => "build"
            };
        }
        #endregion

        #region Helper Methods - File & Path Management
        private static string PrepareBuildPath(string saveFilePrefix, BuildTarget buildTarget, bool appBundle, out string savePath)
        {
            string projectPath = Application.dataPath.Replace("/Assets", "");
            string buildVersion = Application.version;
            savePath = Path.Combine(projectPath, "Builds", $"{saveFilePrefix}{buildVersion}");

            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

            string extension = GetBuildExtension(buildTarget, appBundle);
            string buildPath = Path.Combine(savePath, $"{saveFilePrefix}_v{buildVersion}.{extension}");

            return buildTarget == BuildTarget.iOS ? savePath : buildPath;
        }

        private static void ValidateScenes(string[] scenePaths)
        {
            if (scenePaths.Length == 0)
            {
                string msg = "빌드할 씬이 없습니다! File > Build Settings에서 씬을 추가하세요.";
                if (!Application.isBatchMode) EditorUtility.DisplayDialog("빌드 실패", msg, "확인");
                throw new InvalidOperationException(msg);
            }
        }

        private static string[] GetBuildScenes()
        {
            int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
            string[] scenePaths = new string[sceneCount];
            for (int i = 0; i < sceneCount; i++)
            {
                scenePaths[i] = UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i);
            }
            return scenePaths;
        }

        private static void OpenFolder(string path)
        {
            path = Path.GetFullPath(path);
#if UNITY_EDITOR_WIN
            System.Diagnostics.Process.Start("explorer.exe", path.Replace("/", "\\"));
#elif UNITY_EDITOR_OSX
            System.Diagnostics.Process.Start("open", path);
#elif UNITY_EDITOR_LINUX
            System.Diagnostics.Process.Start("xdg-open", path);
#endif
        }

        private static string FormatBytes(ulong bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
        #endregion

        #region Helper Methods - Build Results
        private static void HandleBuildResult(BuildReport report, string buildPath, string savePath, bool appBundle, BuildTarget buildTarget)
        {
            if (report == null) return;

            string buildType = appBundle ? "AAB" : GetBuildExtension(buildTarget, appBundle).ToUpper();

            if (report.summary.result == BuildResult.Succeeded)
            {
                UnityEngine.Debug.Log($"{buildType} 빌드 성공! 경로: {buildPath}");
                UnityEngine.Debug.Log($"크기: {FormatBytes((ulong)report.summary.totalSize)}, 시간: {report.summary.totalTime.TotalSeconds:F1}초");
                OpenFolder(savePath);
            }
            else
            {
                UnityEngine.Debug.LogError($"{buildType} 빌드 실패: {report.summary.result}");
            }
        }
        #endregion

        #region Helper Methods - Google PAD
        private static BuildReport BuildWithGooglePAD(string[] scenePaths, string buildPath, BuildOptions buildOptions)
        {
            try
            {
                // 1. 타입들 찾기
                var bundletoolType = FindType("Google.Android.AppBundle.Editor.Bundletool");
                var assetPackConfigType = FindType("Google.Android.AppBundle.Editor.AssetPackConfig");
                var serializerType = FindType("Google.Android.AppBundle.Editor.AssetPackConfigSerializer");

                if (bundletoolType == null || assetPackConfigType == null || serializerType == null)
                {
                    UnityEngine.Debug.LogWarning("[PAD] Google Android App Bundle plugin 타입을 찾지 못했습니다. 기본 빌드로 폴백합니다.");
                    goto FallbackBuild;
                }

                // 2. AssetPackConfig 로드 (Google > Asset Delivery Settings 에서 저장된 설정)
                var loadConfigMethod = serializerType.GetMethod(
                    "LoadConfig",
                    BindingFlags.Public | BindingFlags.Static
                );

                object assetPackConfig = loadConfigMethod?.Invoke(null, null);
                if (assetPackConfig == null)
                {
                    // 설정이 없다면 빈 config 하나 만들어도 됨
                    assetPackConfig = Activator.CreateInstance(assetPackConfigType);
                }

                // 3. BuildPlayerOptions 구성
                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = scenePaths,
                    locationPathName = buildPath,
                    target = BuildTarget.Android,
                    options = buildOptions
                };

                // 4. Bundletool.BuildBundle(BuildPlayerOptions, AssetPackConfig, bool useCustomKeystore) 호출
                var buildBundleMethod = bundletoolType.GetMethod(
                    "BuildBundle",
                    BindingFlags.Public | BindingFlags.Static,
                    null,
                    new Type[] { typeof(BuildPlayerOptions), assetPackConfigType, typeof(bool) },
                    null
                );

                if (buildBundleMethod == null)
                {
                    UnityEngine.Debug.LogWarning("[PAD] Bundletool.BuildBundle 메서드를 찾지 못했습니다. 기본 빌드로 폴백합니다.");
                    goto FallbackBuild;
                }

                UnityEngine.Debug.Log("[PAD] Google.Bundletool.BuildBundle 호출");

                // useCustomKeystore 플래그는 프로젝트에 맞게 조정
                buildBundleMethod.Invoke(null, new object[] { options, assetPackConfig, false });

                // BuildBundle 은 기본적으로 BuildReport를 안 돌려줘서
                // 여기서는 null 을 리턴하거나, 필요한 경우 별도로 로그/파일로 성공 여부 체크
                return null;
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError($"[PAD] 예외: {e.Message}\n{e.StackTrace}");
            }

        FallbackBuild:
            // 기존 폴백 빌드 유지
            return BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenePaths,
                locationPathName = buildPath,
                target = BuildTarget.Android,
                options = buildOptions
            });
        }
        private static Type FindType(string fullTypeName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var type = assembly.GetType(fullTypeName);
                    if (type != null) return type;
                }
                catch { }
            }
            return null;
        }

        private static Type FindGoogleBundletoolType()
        {
            var priorityTypes = new[] { "Google.Android.AppBundle.Editor.AppBundleBuilder", "Google.Play.AppBundle.Editor.AppBundleBuilder" };
            foreach (var typeName in priorityTypes)
            {
                var type = FindType(typeName);
                if (type != null) return type;
            }
            return null;
        }
        #endregion

        #region Helper Methods - Addressables
        private static bool IsAddressablesAvailable()
        {
            return System.Type.GetType("UnityEngine.AddressableAssets.Addressables,Unity.Addressables") != null;
        }

        private static void RunAddressablesBuild()
        {
            try
            {
                UnityEngine.Debug.Log("[ADDRESSABLES] Content Build 시작...");

                var settingsType = System.Type.GetType("UnityEditor.AddressableAssets.Settings.AddressableAssetSettings,Unity.Addressables.Editor");
                if (settingsType == null)
                {
                    UnityEngine.Debug.LogError("[ADDRESSABLES] AddressableAssetSettings 타입을 찾을 수 없습니다!");
                    return;
                }

                var buildMethod = settingsType.GetMethod("BuildPlayerContent",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
                    null,
                    System.Type.EmptyTypes,
                    null);

                if (buildMethod == null)
                {
                    UnityEngine.Debug.LogError("[ADDRESSABLES] BuildPlayerContent() 메서드를 찾을 수 없습니다!");

                    var allMethods = settingsType.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
                        .Where(m => m.Name == "BuildPlayerContent")
                        .Select(m => $"{m.Name}({string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name))})")
                        .ToArray();

                    UnityEngine.Debug.Log($"[ADDRESSABLES] 사용 가능한 BuildPlayerContent 메서드들: {string.Join(", ", allMethods)}");
                    return;
                }

                UnityEngine.Debug.Log("[ADDRESSABLES] BuildPlayerContent() 실행 중...");
                var result = buildMethod.Invoke(null, null);
                UnityEngine.Debug.Log($"[ADDRESSABLES] Content Build 완료! 결과: {result}");
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"[ADDRESSABLES] Content Build 실패: {ex.Message}\n스택 트레이스: {ex.StackTrace}");
            }
        }
        #endregion

        #region Helper Methods - UI Dialogs
        private static bool ShowApplyConfirmDialog(string buildType)
        {
            string msg = $"{buildType} 설정을 적용하시겠습니까?\n\n" +
                        "이 작업은 다음을 변경합니다:\n" +
                        "- Scripting Define Symbols\n" +
                        "- Development Build 설정\n" +
                        "- Scripting Backend & Architecture 설정\n" +
                        "- Split Application Binary 설정";
            return EditorUtility.DisplayDialog($"Apply {buildType} Settings", msg, "적용", "취소");
        }

        private static bool ShowBuildWithAddressableConfirmDialog(string buildType)
        {
            string msg = $"{buildType} 빌드를 시작하시겠습니까?\n\n" +
                        "빌드 과정:\n" +
                        "0. Apply Settings (심벌 + 플랫폼 설정)\n" +
                        "1. Addressables 캐시 클린\n" +
                        "2. SetUp Addressables Only BuiltIn\n" +
                        "3. Addressables Content Build\n" +
                        "4. Unity 앱 빌드\n\n" +
                        "전체 과정은 수 분이 소요될 수 있습니다.";
            return EditorUtility.DisplayDialog($"Build + Addressables - {buildType}", msg, "빌드 시작", "취소");
        }

        private static bool ShowBuildConfirmDialog(string buildType)
        {
            string msg = $"{buildType} 빌드를 시작하시겠습니까?\n\n" +
                        "빌드 과정:\n" +
                        "0. Apply Settings (심벌 + 플랫폼 설정)\n" +
                        "1. Unity 앱 빌드 시작";
            return EditorUtility.DisplayDialog($"Build {buildType}", msg, "빌드 시작", "취소");
        }
        #endregion

        #endregion
    }
}
#endif