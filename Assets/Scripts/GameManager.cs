using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public PlayerController PlayerController;

    public EnemyAi EnemyAi;

    public int FruitPoint;

    public GameObject playerPrefab;

    public GameObject EnemyPrefab;

    public Transform respawnPoint;

    public Transform EnemySpawnPoint;

    [Header("Camera")]
    public CinemachineCamera virtualCamera;

    private bool isRespawning = false;

    private bool enemyRespawning = false;

    [Header("Abilities")]
    public bool attackUnlocked = false;
    public bool sprintUnlocked = false;


    public BearChase bear;





    void Start()
    {
        if (PlayerController != null)
        {
            virtualCamera.Follow = PlayerController.transform;
        }
    }

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

   public void AddFruit()
    {
        FruitPoint++;
    }


    public void RespawnPlayer()
    {
        if (isRespawning) return;

        StartCoroutine(RespawnRoutine());
    }


    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        yield return new WaitForSeconds(0.1f);

        GameObject newPlayer = Instantiate(playerPrefab, respawnPoint.position, Quaternion.identity);
        PlayerController = newPlayer.GetComponent<PlayerController>();

        PlayerController.attackUnlocked = attackUnlocked;
        PlayerController.sprintUnlocked = sprintUnlocked;

        virtualCamera.Follow = newPlayer.transform;

        // reset orso
        if (bear != null)
        {
            bear.ResetBear();
        }

        isRespawning = false;
    }


    public void RespawnEnemy()
    {
        if (enemyRespawning) return;

        StartCoroutine(EnemySpawnRoutine());
    }


    private IEnumerator EnemySpawnRoutine()
    {
        enemyRespawning = true;

        yield return new WaitForSeconds(0.1f);

        GameObject newEnemy = Instantiate(EnemyPrefab, EnemySpawnPoint.position, Quaternion.identity);
        EnemyAi = newEnemy.GetComponent<EnemyAi>();

        enemyRespawning = false;
    }


}
