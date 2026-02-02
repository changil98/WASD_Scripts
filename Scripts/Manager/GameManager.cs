using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public DataManager DataManager { get; private set; }
    public StateManager StateManager { get; private set; }
    public UIManager UIManager { get; private set; }
    public ObjectiveManager ObjectiveManager { get; private set; }
    public SoundManager SoundManager {get; private set; }

    private bool initialized;

    protected override void Awake()
    {
        base.Awake();
        if (initialized) return;
        initialized = true;
        Init();
    }

    private void Init()
    {
        DataManager = EnsureManager<DataManager>();
        StateManager = EnsureManager<StateManager>();
        UIManager = EnsureManager<UIManager>();
        ObjectiveManager = EnsureManager<ObjectiveManager>();
        SoundManager = EnsureManager<SoundManager>();

        DataManager.Initialize();
        StateManager.Initialize();
        UIManager.Initialize();
        ObjectiveManager.Initialize();
        SoundManager.Initialize();
    }

    private T EnsureManager<T>() where T : MonoBehaviour
    {
        var manager = GetComponentInChildren<T>(true);
        if (manager != null)
        {
            manager.transform.SetParent(transform, true);
            return manager;
        }

        var go = new GameObject(typeof(T).Name);
        go.transform.SetParent(transform);
        return go.AddComponent<T>();
    }
}