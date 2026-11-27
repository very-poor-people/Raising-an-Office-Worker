using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace OfficeWorker.Runtime
{
    public class TapAreaInput : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private RectTransform tapZoneRect;
        [SerializeField] private Canvas rootCanvas;

        public void Configure(GameManager manager, RectTransform zone, Canvas canvas)
        {
            gameManager = manager;
            tapZoneRect = zone;
            rootCanvas = canvas;
        }

        private void OnEnable()
        {
            if (!EnhancedTouchSupport.enabled)
            {
                EnhancedTouchSupport.Enable();
            }
        }

        private void Update()
        {
            if (gameManager == null || tapZoneRect == null || gameManager.HasPendingOfflineReward)
            {
                return;
            }

            Camera uiCamera = rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? rootCanvas.worldCamera
                : null;

            bool handledTouch = false;
            var activeTouches = Touch.activeTouches;
            for (int i = 0; i < activeTouches.Count; i++)
            {
                var touch = activeTouches[i];
                if (touch.phase == TouchPhase.Began)
                {
                    handledTouch = true;
                    Vector2 pos = touch.screenPosition;
                    if (RectTransformUtility.RectangleContainsScreenPoint(tapZoneRect, pos, uiCamera))
                    {
                        gameManager.HandleTap(pos);
                    }
                }
            }

            // 에디터/데스크톱 마우스 클릭 폴백
            if (!handledTouch && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mousePos = Mouse.current.position.ReadValue();
                if (RectTransformUtility.RectangleContainsScreenPoint(tapZoneRect, mousePos, uiCamera))
                {
                    gameManager.HandleTap(mousePos);
                }
            }
        }
    }
}
