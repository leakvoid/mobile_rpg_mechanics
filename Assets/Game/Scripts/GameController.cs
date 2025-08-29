using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GameController : MonoBehaviour
{
    // Prefabs
    [SerializeField] Player player;

    [SerializeField] GameObject enemyArcherPrefab;
    [SerializeField] GameObject enemyMeleePrefab;

    [SerializeField] Transform[] spawnPositions;

    [SerializeField] GameObject LevelUpPanel;
    [SerializeField] GameObject GameOverPanel;

    // Instances
    [HideInInspector] public BaseEnemy[] enemies;
    GameMode gameMode;
    int enemiesArrived;

    public static GameController Instance;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        enemies = new BaseEnemy[Globals.NumberOfEnemies];

        StartTravelMode();
    }

    public void StartTravelMode()
    {
        print("Starting travel mode");

        SpawnEnemies();
        gameMode = GameMode.Travel;
        enemiesArrived = 0;

        print("player start moving");
        Player.Instance.animator.SetTrigger("MoveTrigger");
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < Globals.NumberOfEnemies; i++)
        {
            enemies[i] = Instantiate(
                (UnityEngine.Random.Range(0, 2) == 0) ? enemyArcherPrefab : enemyMeleePrefab,
                spawnPositions[i].position,
                Quaternion.identity).GetComponent<BaseEnemy>();

            print("enemy start moving");
            enemies[i].animator.SetTrigger("MoveTrigger");
        }
    }

    public void WaveCleared()
    {
        print("Level up mode");
        gameMode = GameMode.Leveling;
        LevelUpPanel.SetActive(true);
    }

    public void GameOver()
    {
        print("Game over");
        gameMode = GameMode.GameOver;
        GameOverPanel.SetActive(true);
    }

    void Update()
    {
        if (gameMode == GameMode.Travel)
        {
            EndlessBackground.Instance.MoveBackground();
            foreach (var enemy in enemies)
            {
                if (enemy.MoveToCombat())
                {
                    enemiesArrived++;
                }
            }

            if (enemiesArrived == Globals.NumberOfEnemies)
            {
                print("Starting combat mode");
                gameMode = GameMode.Combat;
                Player.Instance.StartCombat();
            }
        }
        else if (gameMode == GameMode.Combat)
        {
            player.ProgressAttack();

            foreach (var enemy in enemies)
            {
                if (enemy.isDead)
                    continue;

                enemy.MoveOrAttack();
            }
        }
    }

    enum GameMode
    {
        Travel,
        Combat,
        Leveling,
        GameOver
    }
}
