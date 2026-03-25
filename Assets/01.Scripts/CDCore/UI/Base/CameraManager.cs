/*
 CameraManager v0.1

기능
    - UI 카메라 생성 
    - 메인 카메라 및 UI카메라 관리
 Todo
    -
 
 */
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using CD.Core;

namespace CD.Core.UGUI
{
    public class CameraManager : Singleton<CameraManager>, IInitializable
    {
        private Camera m_MainCam;
        private Camera m_UICam;

        public Camera MainCamera => m_MainCam;
        public Camera UICamera => m_UICam;

        public bool IsInit { get; private set; }

        public UniTask InitAsync()
        {
            m_MainCam = Camera.main;

            CreateUICamera();
            ConnectCameraStack();

            IsInit = true;

            return UniTask.CompletedTask;
        }

        private void CreateUICamera()
        {
            // 이미 있으면 패스
            if (m_UICam != null) 
                return;

            GameObject uiCamObj = new GameObject("UI_Camera");
            GameObject.DontDestroyOnLoad(uiCamObj);

            m_UICam = uiCamObj.AddComponent<Camera>();

            // [UI 카메라 표준 세팅]
            
            m_UICam.clearFlags = CameraClearFlags.Depth; // 배경 투명하게
            m_UICam.cullingMask = 1 << LayerMask.NameToLayer("UI"); // UI만 찍어라
            m_UICam.depth = 100; // 메인 카메라(보통 -1 or 0)보다 나중에 그려라
            m_UICam.orthographic = true; // 원근감 제거 (2D)
            var cameraData = m_UICam.GetUniversalAdditionalCameraData();
            cameraData.renderType = CameraRenderType.Overlay;
        }

        private void ConnectCameraStack()
        {
            if (m_MainCam == null || m_UICam == null) 
                return;

            var cameraData = m_MainCam.GetUniversalAdditionalCameraData();

            bool hasUiCam = false;
            foreach (var cam in cameraData.cameraStack)
            {
                if (cam == m_UICam) 
                { 
                    hasUiCam = true; 
                    break; 
                }
            }

            if (!hasUiCam)
            {
                cameraData.cameraStack.Add(m_UICam);
            }
        }

        public void OnSceneLoaded()
        {
            m_MainCam = Camera.main;
            ConnectCameraStack();
        }

        
    }
}
