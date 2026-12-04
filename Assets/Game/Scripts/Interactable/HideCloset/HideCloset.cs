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
    private Coroutine _unhideCoroutine;
    private InputManager _input;

    public string Name => _name;

    public void Interact(PlayerCharacter character)
    {
        if (_hidePosition != null && _unhidePosition != null && _door != null)
        {
            _hidingPlayer = character;
            _input = character.Input;

            if (_hideCoroutine != null)
            {
                StopCoroutine(_hideCoroutine);
            }

            _hideCoroutine = StartCoroutine(Hide());
        }
    }

    public IEnumerator Hide()
    {
        _hidingPlayer.SetIsHiding(true);
        _hidingPlayer.Camera.SetCameraInputEnabled(false);
        _hidingPlayer.Movement.SetEnabled(false);
        _hidingPlayer.interactDetector.SetEnabled(false);
        _hidingPlayer.Camera.ResetCameraRotation();

        _door.Open();

        yield return new WaitWhile(() => _door.IsAnimating);

        float time = 0f;
        Vector3 startPosition = _hidingPlayer.transform.position;
        float startRotation = _hidingPlayer.Camera.PanAxis;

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
                startRotation,
                _hidePosition.eulerAngles.y,
                t
            );

            _hidingPlayer.Camera.SetPanAxisValue(panAxis);

            yield return null;
        }

        _hidingPlayer.transform.position = _hidePosition.position;

        _door.Close();

        yield return new WaitWhile(() => _door.IsAnimating);

        _input.OnInteractInput.AddListener(StopHiding);
        _hideCoroutine = null;
    }

    public void StopHiding()
    {
        if (_unhideCoroutine != null)
        {
            StopCoroutine(_unhideCoroutine);
        }

        _unhideCoroutine = StartCoroutine(UnHide());
    }

    public IEnumerator UnHide()
    {
        _input.OnInteractInput.RemoveListener(StopHiding);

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

        _door.Close();
        _hidingPlayer.Camera.SetCameraInputEnabled(true);
        _hidingPlayer.Movement.SetEnabled(true);
        _hidingPlayer.interactDetector.SetEnabled(true);
        _hidingPlayer.SetIsHiding(false);
        _hidingPlayer = null;

        yield return new WaitWhile(() => _door.IsAnimating);

        _unhideCoroutine = null;
    }
}