using System.Collections;
using UnityEngine;

public class RotatingDoor : Door
{
    [SerializeField]
    private float _openAngle;

    [SerializeField]
    private float _closedAngle;

    public override void Open()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_openAngle));

        // Do something before door open
        base.Open();

        // Do Something After Door Open
    }

    public override void Close()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_closedAngle));

        // Do something before door close
        base.Close();

        // Do Something After Door Close
    }

    private IEnumerator RotateDoor(float targetAngle)
    {
        _isAnimating = true;

        float startAngle = _doorTransform.localEulerAngles.y;
        float time = 0f;

        while (time < _duration)
        {
            time += Time.deltaTime;

            float angle = Mathf.LerpAngle(startAngle, targetAngle, time / _duration);

            _doorTransform.localRotation = Quaternion.Euler(0f, angle, 0f);

            yield return null;
        }

        _doorTransform.localRotation = Quaternion.Euler(0f, targetAngle, 0f);

        _isAnimating = false;
        _animatingDoorCoroutine = null;
    }
}