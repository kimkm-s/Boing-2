using UnityEngine;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance;

    [Header("라운드 데이터 리스트")]
    public RoundData[] roundDatas;

    private int currentRound = 0;

    private GameObject roundContainer;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        LoadRound(roundDatas[currentRound]);
    }
    public void LoadRound(RoundData data)
    {
        // 이전 라운드 오브젝트 삭제
        if (roundContainer != null)
            Destroy(roundContainer);

        // 새 라운드 컨테이너 생성
        roundContainer = new GameObject("RoundObjects");

        // 오브젝트 배치
        SpawnObjects(data.enemyPrefabs, data.enemyPositions);
        SpawnObjects(data.obstaclePrefabs, data.obstaclePositions);
        SpawnObjects(data.wallPrefabs, data.wallPositions);

        Playercontroller1 player = FindObjectOfType<Playercontroller1>();
        if (player != null)
        {
            player.ResetPlayer();
        }

    }

    public void LoadNextRound()
    {
        currentRound++;
        if (currentRound < roundDatas.Length)
            LoadRound(roundDatas[currentRound]);
    }

    private void SpawnObjects(GameObject[] prefabs, Vector2[] positions)
    {
        for (int i = 0; i < prefabs.Length && i < positions.Length; i++)
        {
            Instantiate(prefabs[i], positions[i], Quaternion.identity, roundContainer.transform);
        }
    }

    /*public void LoadNextRound()
    {
        currentRound++;
        LoadRound(currentRound);
    }*/
}
