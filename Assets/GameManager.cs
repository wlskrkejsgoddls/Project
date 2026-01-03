using System.Collections;
using System.Collections.Generic; // List를 사용하기 위해 추가
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("게임 설정")]
    public GameObject pillarPrefab;
    public float totalGameTime = 60f;
    public float startDelay = 3f;
    public float spawnInterval = 0.7f;

    // 기둥 간 최소 간격 (기둥의 너비보다 약간 크게 설정하세요)
    public float minPillarDistance = 1.0f;

    [Header("UI 설정")]
    public Text timerText;

    private float timer;
    public bool IsGameOver { get; private set; } = false;
    private Camera mainCamera;
    private Vector2 screenBounds;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        Time.timeScale = 1f;
        mainCamera = Camera.main;
    }

    private void Start()
    {
        screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, mainCamera.transform.position.z));
        timer = totalGameTime;

        UpdateTimerUI();
        StartCoroutine(GameRoutine());
    }

    private IEnumerator GameRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (timer > 0 && !IsGameOver)
        {
            SpawnPillars(10);

            float waitTime = 0f;
            while (waitTime < spawnInterval)
            {
                if (IsGameOver) yield break;

                waitTime += Time.deltaTime;
                timer -= Time.deltaTime;
                UpdateTimerUI();

                yield return null;
            }
        }

        if (!IsGameOver && timer <= 0)
        {
            timer = 0;
            UpdateTimerUI();
            EndGame(true);
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = Mathf.Max(0, Mathf.CeilToInt(timer)).ToString();
        }
    }

    // 겹치지 않게 기둥 생성
    private void SpawnPillars(int count)
    {
        // 이번 턴에 생성된 기둥들의 X좌표를 저장할 리스트
        List<float> currentBatchXPositions = new List<float>();

        for (int i = 0; i < count; i++)
        {
            // 적절한 위치를 찾기 위해 최대 10번 시도
            for (int attempt = 0; attempt < 10; attempt++)
            {
                float randomX = Random.Range(-screenBounds.x + 1f, screenBounds.x - 1f);
                bool isTooClose = false;

                // 이미 뽑은 위치들과 거리 비교
                foreach (float existX in currentBatchXPositions)
                {
                    // Y는 5로 고정이므로 X값의 차이만 확인하면 됨
                    if (Mathf.Abs(randomX - existX) < minPillarDistance)
                    {
                        isTooClose = true;
                        break;
                    }
                }

                // 겹치지 않는다면 생성하고 리스트에 추가 후 break (다음 기둥 생성으로)
                if (!isTooClose)
                {
                    currentBatchXPositions.Add(randomX);
                    Instantiate(pillarPrefab, new Vector2(randomX, 5f), Quaternion.identity);
                    break;
                }
            }
        }
    }

    public void EndGame(bool isSuccess)
    {
        IsGameOver = true;
        Time.timeScale = 0f;

        if (isSuccess)
        {
            Debug.Log("성공");
        }
        else
        {
            Debug.Log("실패 (체력 소진)");
        }
    }
}