using UnityEngine;
using UnityEngine.Events;

public abstract class GameEventBase : MonoBehaviour
{
    [SerializeField]
    private string _id;

    [SerializeField]
    private bool _isOneTime;

    public UnityEvent OnEventTriggered;
    public UnityEvent OnEventFinished;

    public string ID => _id;

    public void Start()
    {
        GameEventManager.instance.Register(this);
    }

    public virtual void Trigger()
    {
        OnEventTriggered?.Invoke();
    }

    public virtual void Finish()
    {
        OnEventFinished?.Invoke();

        if (_isOneTime == true)
        {
            GameEventManager.instance.Unregister(this);
            Destroy(gameObject);
        }
    }
}