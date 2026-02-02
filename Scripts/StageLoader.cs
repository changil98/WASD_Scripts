using Photon.Pun;
using UnityEngine;
using UnityEngine.Tilemaps;

public class StageLoader : MonoBehaviour
{
    [SerializeField] private GameObject[] stages;
    [SerializeField] private CollectionCount collectionCount;

    private GameManager gameManager;

    private GameObject character;
    private GameObject currentStage;

    private int stageNum;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        character = GameObject.FindGameObjectWithTag("Player");
        foreach (var stage in stages)
        {
            stage.SetActive(false);
        }
    }

    private void Start()
    {
        if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("Stage", out var stage))
            stageNum = (int)stage;
        else
            stageNum = 0;

        Load(stageNum);
    }

    private void OnEnable()
    {
        gameManager.StateManager.OnStageClear += ClearStage;
    }

    private void OnDisable()
    {
        gameManager.StateManager.OnStageClear -= ClearStage;
    }

    private void Load(int num)
    {
        if (currentStage != null) currentStage.SetActive(false);

        currentStage = stages[num];
        currentStage.SetActive(true);

        if (PhotonNetwork.IsMasterClient)
            gameManager.DataManager.saveData.stage = num;

        var tilemapCollider2D = currentStage.transform.Find("SpawnPoint").GetComponent<TilemapCollider2D>();
        character.GetComponent<CharacterMove>().Spawn(tilemapCollider2D.bounds.center);

        var collections = currentStage.transform.Find("Collections");
        collectionCount.InitCollectionCount(collections.childCount);

        gameManager.StateManager.CurrentState = GameState.Playing;
    }

    private void ClearStage()
    {
        stageNum++;

        if (stageNum >= stages.Length)
            gameManager.StateManager.CurrentState = GameState.GameClear;
        else
            Load(stageNum);
    }
}