
using System.Collections;
using UnityEngine;

public class HideCloset : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string _name;

    [SerializeField]
    private Transform _hidePosition;

    [SerializeField]
    private Transform _unhidePosition;

    [SerializeField]
    private float _transitionSpeed;

    [SerializeField]
    private float _duration = 1f;

    [SerializeField]
    private Door _door;

    private PlayerCharacter _hidingPlayer;

    private Coroutine _hideCoroutine;

    public string Name => _name;

    public void Interact(PlayerCharacter character)
    {
        if (_hidePosition != null && _unhidePosition != null && _door != null)
        {
            _hidingPlayer = character;

            if (_hideCoroutine != null)
            {
                StopCoroutine(_hideCoroutine);
            }

            _hideCoroutine = StartCoroutine(Hide());
        }
    }

    public IEnumerator Hide()
    {
        _hidingPlayer.Camera.SetCameraInputEnabled(false);
        _hidingPlayer.Camera.ResetCameraRotation();

        _door.Open();

        yield return new WaitWhile(() => _door.IsAnimating);

        float time = 0f;
        Vector3 startPosition = _hidingPlayer.transform.position;
        float startPanAxis = _hidingPlayer.Camera.PanAxis;

        while (time < _duration)
        {
            time += Time.deltaTime * _transitionSpeed;

            float t = Mathf.Clamp01(time / _duration);

            _hidingPlayer.transform.position = Vector3.Lerp(
                startPosition,
                _hidePosition.position,
                t
            );

            float panAxis = Mathf.LerpAngle(
                startPanAxis,
                _hidePosition.eulerAngles.y,
                t
            );

            _hidingPlayer.Camera.SetPanAxisValue(panAxis);

            yield return null;
        }

        _hidingPlayer.transform.position = _hidePosition.position;

        _door.Close();

        yield return new WaitWhile(() => _door.IsAnimating);

        _hideCoroutine = null;
    }

    public IEnumerator UnHide()
    {
        _door.Open();

        yield return new WaitWhile(() => _door.IsAnimating);

        float time = 0f;
        Vector3 startPosition = _hidingPlayer.transform.position;
        float startPanAxis = _hidingPlayer.Camera.PanAxis;

        while (time < _duration)
        {
            time += Time.deltaTime * _transitionSpeed;

            float t = Mathf.Clamp01(time / _duration);

            _hidingPlayer.transform.position = Vector3.Lerp(
                startPosition,
                _unhidePosition.position,
                t
            );

            float panAxis = Mathf.LerpAngle(
                startPanAxis,
                _unhidePosition.eulerAngles.y,
                t
            );

            _hidingPlayer.Camera.SetPanAxisValue(panAxis);

            yield return null;
        }

        _hidingPlayer.transform.position = _unhidePosition.position;

        _hidingPlayer.Camera.SetCameraInputEnabled(true);

        _door.Close();

        yield return new WaitWhile(() => _door.IsAnimating);

        _hideCoroutine = null;
    }
}
