using UnityEngine;
using UnityEngine.InputSystem;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Smooth orbit, zoom és pan kamera-vezérlő New Input System-mel (PLAN 3.3.1).
    /// </summary>
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Vector3 celPont = Vector3.zero;
        [SerializeField] private float tavolsag = 26f;
        [SerializeField] private float yaw = 0f;
        [SerializeField] private float pitch = 39f;

        private const float MinTav = 8f;
        private const float MaxTav = 44f;
        private const float MinPitch = 18f;
        private const float MaxPitch = 72f;

        private void LateUpdate()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            float dt = Time.deltaTime;

            if (kb != null)
            {
                Vector3 fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
                float panSpeed = tavolsag * 0.75f * dt;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) celPont += fwd * panSpeed;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) celPont -= fwd * panSpeed;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) celPont += right * panSpeed;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) celPont -= right * panSpeed;
                if (kb.qKey.isPressed) yaw -= 65f * dt;
                if (kb.eKey.isPressed) yaw += 65f * dt;
            }

            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    tavolsag = Mathf.Clamp(tavolsag - scroll * 0.015f, MinTav, MaxTav);
                }

                if (mouse.rightButton.isPressed)
                {
                    Vector2 delta = mouse.delta.ReadValue();
                    yaw += delta.x * 0.25f;
                    pitch = Mathf.Clamp(pitch - delta.y * 0.20f, MinPitch, MaxPitch);
                }
            }

            celPont.x = Mathf.Clamp(celPont.x, -14f, 14f);
            celPont.z = Mathf.Clamp(celPont.z, -14f, 14f);

            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            transform.position = celPont - (rot * Vector3.forward) * tavolsag;
            transform.LookAt(celPont);
        }
    }
}
