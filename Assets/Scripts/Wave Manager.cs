using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;


public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;
    public bool a = true;

    [Header("Wave variables")]
    [SerializeField] private int timeBeforeNextWaveStart;
    [HideInInspector] public int waveIndex;
    private bool waveEndFlag;

    [Header("Enemy Variables")]
    [SerializeField] private GameObject enemyObject;
    [SerializeField] private AnimationCurve baseEnemyPerWave;
    [HideInInspector] public int baseEnemyCount;
    [SerializeField]private int timeBeforeNextSpawn;
    private Queue<GameObject> enemyQueue = new Queue<GameObject>();

    [Header("UI Elements")]
    [SerializeField] private TMP_Text timeUntilNextWaveText;
    [SerializeField] private GameObject timeUntilNextWaveGameobject;
    [SerializeField] private TMP_Text remaningEnemyInTheWaveText;
    [SerializeField] private GameObject remaningEnemyInTheWaveGameobject;


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance);
        }
    }

    private void Start()
    {
        waveEndFlag = true;
        waveIndex = 1;
        StartWave();
    }


    private void OnEnable()
    {
        
    }

    private IEnumerator SpawnEnemy()
    {
        while (baseEnemyCount < baseEnemyPerWave.Evaluate(waveIndex))
        {
            GameObject enemy = Instantiate(enemyObject, new Vector3(UnityEngine.Random.Range(-23, 26), -1, UnityEngine.Random.Range(-33, 10)), Quaternion.identity);
            enemyQueue.Enqueue(enemy);
            baseEnemyCount++;
            yield return new WaitForSeconds(timeBeforeNextSpawn);
            yield return null;
        }
        
        StopCoroutine(SpawnEnemy());
    }

    private IEnumerator waitBeforeNextWave()
    {

        float timer = timeBeforeNextWaveStart;
        while (timer >= 0)
        {
            timer -= Time.deltaTime;
            timeUntilNextWaveText.text =  Convert.ToInt32(timer).ToString();
            yield return null;
        }
        if(timer < 0)
        {
            timer = 0;
            timeUntilNextWaveText.text = timer.ToString();
        }
        yield return new WaitForSeconds(1);
        waveIndex++;
        StartWave();
    }

    private void StartWave()
    {
        timeUntilNextWaveGameobject.SetActive(false);
        remaningEnemyInTheWaveGameobject.SetActive(true);
        GameObject enemy = Instantiate(enemyObject, new Vector3(UnityEngine.Random.Range(-23, 26), -1, UnityEngine.Random.Range(-33, 10)), Quaternion.identity);
        enemyQueue.Enqueue(enemy);
        baseEnemyCount++;
        waveEndFlag = true;
        StartCoroutine(SpawnEnemy());
    }
    private void EndWave()
    {
        timeUntilNextWaveText.text = timeBeforeNextWaveStart.ToString();
        remaningEnemyInTheWaveGameobject.SetActive(false);
        timeUntilNextWaveGameobject.SetActive(true);
        waveEndFlag = false;
        StartCoroutine(waitBeforeNextWave());
    }

    private void Update()
    {
        if(baseEnemyCount == 0 && waveEndFlag)
        {
            EndWave();
        }
        if(Input.GetKey(KeyCode.F) && a)
        {
            Destroy(enemyQueue.Dequeue());
            a = false;
        }
        remaningEnemyInTheWaveText.text = baseEnemyCount.ToString();
        Debug.Log(waveIndex);
    }







}
