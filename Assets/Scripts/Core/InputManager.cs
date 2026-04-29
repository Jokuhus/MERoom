using System;
using System.Collections.Generic;
using MERoom.Interactions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MERoom.Core
{
    public class InputManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float maxDistance = 10f;
        [SerializeField] private List<LayerMask> interactableLayers;

        public static bool isBlocked = false;

        private LayerMask _interactableLayer; // Interactable Object Layer
        private Camera _mainCam;
        private bool _isClickRequested; // 클릭 신호를 저장하는 플래그

        private static event Action<int> changeLayer;

        public static void SetBlock(bool isBlock)
        {
            isBlocked = isBlock;
        }

        private void Awake()
        {
            _mainCam = Camera.main;

            if (_mainCam == null)
            {
                Debug.LogError("Main Camera is missing in the scene.");
            }

            changeLayer += ChangeLayerMask;
            _interactableLayer = interactableLayers[0];
        }

        private void OnDestroy()
        {
            changeLayer -= ChangeLayerMask;
        }

        private void Update()
        {
            // 이번 프레임에 클릭 신호가 왔는지 확인
            if (_isClickRequested)
            {
                _isClickRequested = false; // 중복 실행 방지

                // 1. UI 클릭 여부 확인
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    return;
                }

                // 2. 월드 레이캐스트 실행
                PerformRaycast();
            }
        }

        private void ChangeLayerMask(int layer)
        {
            _interactableLayer = interactableLayers[layer];
        }

        public static void ChangeLayer(int layer)
        {
            changeLayer.Invoke(layer);
        }

        // Input Action의 'Performed' 이벤트에 연결
        public void OnClick(InputAction.CallbackContext context)
        {
            // 버튼이 눌린 '순간'에만 플래그를 true로 설정
            if (context.performed)
            {
                _isClickRequested = true;
            }
        }
        private void PerformRaycast()
        {
            // 막히거나 Mouse.current가 null일 경우
            if (isBlocked || Mouse.current == null) return;

            // 마우스 위치로부터 레이 생성
            Ray ray = _mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, _interactableLayer))
            {
                if (hit.collider.TryGetComponent(out InteractableObject interactableObject))
                {
                    interactableObject.OnInteract();
                }
            }
        }
    }
}
