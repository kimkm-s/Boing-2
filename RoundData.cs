using UnityEngine;

[CreateAssetMenu(fileName = "RoundData", menuName = "Game/RoundData")]
public class RoundData : ScriptableObject
{
    [Header("적 프리팹 목록")]
    public GameObject[] enemyPrefabs;

    [Header("적 생성 위치")]
    public Vector2[] enemyPositions;

    [Header("장애물 프리팹 목록")]
    public GameObject[] obstaclePrefabs;

    [Header("장애물 위치")]
    public Vector2[] obstaclePositions;

    [Header("벽 프리팹")]
    public GameObject[] wallPrefabs;

    [Header("벽 위치")]
    public Vector2[] wallPositions;
}
