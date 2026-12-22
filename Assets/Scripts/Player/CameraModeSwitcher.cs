using UnityEngine;

namespace LastWorld.Player
{
    public sealed class CameraModeSwitcher : MonoBehaviour
    {
        [SerializeField] private Camera firstPersonCamera;
        [SerializeField] private Camera thirdPersonCamera;
        [SerializeField] private KeyCode switchKey = KeyCode.V;

        public bool IsFirstPerson { get; private set; }

        private void Start()
        {
            SetFirstPerson(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(switchKey))
                SetFirstPerson(!IsFirstPerson);
        }

        public void SetFirstPerson(bool enabled)
        {
            IsFirstPerson = enabled;

            if (firstPersonCamera != null)
                firstPersonCamera.gameObject.SetActive(enabled);

            if (thirdPersonCamera != null)
                thirdPersonCamera.gameObject.SetActive(!enabled);
        }
    }
}
