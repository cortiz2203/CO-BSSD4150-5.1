using UnityEngine;
using System.Collections;

public class GameController : MonoBehaviour
{
    [SerializeField]
    private Transform timer;
    [SerializeField]
    private Transform timerTarget;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject circlePrefab;

    private CyclingObjects[] circles;
    private int gameTime = 10;
    private int countDown;
    private float distance;

    private void OnEnable()
    {
        countDown = gameTime;
        distance = timer.position.x - timerTarget.position.x;
        circles = FindObjectsOfType<CyclingObjects>(true);
        foreach (CyclingObjects cyc in circles)
        {
            if (cyc.gameObject.tag != "Player")
            {
                cyc.m_waitTime = Random.Range(0.5f, 1.0f);
            }
        }
    }

    private void Start()
    {
        SpawnObjects();
        StartCoroutine(CountDown());
    }

    private void SpawnObjects()
    {
        Instantiate(playerPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        for (int i = 0; i < 5; i++)
        {
            Vector3 spawnPos = new Vector3(i * 2f - 4f, 0, 0);
            Instantiate(circlePrefab, spawnPos, Quaternion.identity);
        }
    }

    private IEnumerator CountDown()
    {
        while (countDown > 0)
        {
            float progress = (float)countDown / gameTime;
            timer.position = new Vector3(timerTarget.position.x + distance * progress, timer.position.y, timer.position.z);
            yield return new WaitForSecondsRealtime(1.0f);
            countDown--;
        }
        timer.position = timerTarget.position;
        Debug.Log("You Lose");
        Time.timeScale = 0f;
    }

    public void StopCountdown()
    {
        StopAllCoroutines();
        timer.position = timerTarget.position;
    }
}
