using System.Collections;
using UnityEngine;

namespace Code.Maps
{
    public class DoorController : MonoBehaviour
    {
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;
        [SerializeField, Range(-180f, 180f)] private float openAngle = 90f;
        [SerializeField, Min(0f)] private float openDuration = 2f;
        [SerializeField, Min(0f)] private float openDelay = 1f;

        private bool _isOpening;
        private bool _isOpen;

        public void HandleOpenDoor()
        {
            if (_isOpening || _isOpen || !isActiveAndEnabled) return;
            if (leftDoor == null || rightDoor == null) return;

            StartCoroutine(OpenDoorCoroutine());
        }

        private IEnumerator OpenDoorCoroutine()
        {
            _isOpening = true;

            if (openDelay > 0f)
                yield return new WaitForSeconds(openDelay);

            Quaternion leftStart = leftDoor.localRotation;
            Quaternion rightStart = rightDoor.localRotation;
            Quaternion leftTarget = leftStart * Quaternion.Euler(0f, openAngle, 0f);
            Quaternion rightTarget = rightStart * Quaternion.Euler(0f, -openAngle, 0f);
            float elapsed = 0f;

            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.SmoothStep(0f, 1f, elapsed / openDuration);
                leftDoor.localRotation = Quaternion.Slerp(leftStart, leftTarget, progress);
                rightDoor.localRotation = Quaternion.Slerp(rightStart, rightTarget, progress);
                yield return null;
            }

            leftDoor.localRotation = leftTarget;
            rightDoor.localRotation = rightTarget;
            _isOpening = false;
            _isOpen = true;
        }
    }
}
