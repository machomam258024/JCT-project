using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshPro 패키지 사용
using UnityEngine.SceneManagement; // 씬 관리를 위해 추가 필수!

// 선택지 하나당 가질 데이터 구조
[System.Serializable]
public class Choice
{
    public string description; // 화면에 보일 문구
    public int scoreP;
    public int scoreG;
    public int scoreF;
}

public class OptionManager : MonoBehaviour
{
    [Header("UI 요소")]
    public GameObject selectionPanel;
    public TextMeshProUGUI leftOptionText;
    public TextMeshProUGUI rightOptionText;
    
    [Header("점수 표시 UI")]
    public TextMeshProUGUI textP;
    public TextMeshProUGUI textG;
    public TextMeshProUGUI textF;

    [Header("게임 종료 UI")]
    public GameObject gameOverPanel;      // 게임 종료 시 나타날 판넬
    public TextMeshProUGUI gameOverText;  // "게임 오버" 또는 결과 문구

    [Header("전체 선택지 데이터 (10개를 채워주세요)")]
    public List<Choice> allChoices = new List<Choice>();

    // 현재 누적 점수
    private int currentP = 5, currentG = 5, currentF = 5;

    // 현재 화면에 표시 중인 두 선택지의 데이터 저장
    private Choice currentLeft;
    private Choice currentRight;

    private bool isWaitingInput = false;
    private bool isGameOver = false; // 게임 종료 상태 체크

    void Start()
    {
        UpdateScoreUI();
        ShowNewOptions();
    }

    void Update()
    {
        // 1. 언제든지 R키를 누르면 게임 리셋
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }

        // 게임 오버 상태가 아니고 입력 대기 중일 때만 작동
        if (!isGameOver && isWaitingInput)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                ApplyChoice(currentLeft);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                ApplyChoice(currentRight);
            }
        }
    }

    void ShowNewOptions()
    {
        if (isGameOver) return; // 게임 오버면 선택지를 띄우지 않음

        if (allChoices.Count < 2) return;

        List<int> indices = GetRandomIndices(2, allChoices.Count);
        currentLeft = allChoices[indices[0]];
        currentRight = allChoices[indices[1]];

        leftOptionText.text = currentLeft.description;
        rightOptionText.text = currentRight.description;

        selectionPanel.SetActive(true);
        isWaitingInput = true;
    }

    // 게임을 처음부터 다시 시작하는 함수
    void ResetGame()
    {
        // 현재 활성화된 씬의 이름을 가져와서 다시 로드합니다.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ApplyChoice(Choice selected)
    {
        currentP += selected.scoreP;
        currentG += selected.scoreG;
        currentF += selected.scoreF;

        UpdateScoreUI();
        selectionPanel.SetActive(false);
        isWaitingInput = false;

        // 점수 체크: 하나라도 0 이하가 되었는가?
        if (currentP <= 0 || currentG <= 0 || currentF <= 0)
        {
            TriggerGameOver();
        }
        else
        {
            // 아직 게임 중이라면 30초 대기 코루틴 시작
            StartCoroutine(WaitAndShowNextOptions());
        }
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        selectionPanel.SetActive(false); // 혹시 켜져 있을지 모를 선택지 창 끄기
        gameOverPanel.SetActive(true);   // 종료 화면 켜기
        
        // 종료 메시지 설정
        gameOverText.text = "Game Over";
    }

    void UpdateScoreUI()
    {
        textP.text = "P: " + currentP;
        textG.text = "G: " + currentG;
        textF.text = "I: " + currentF;
    }

    IEnumerator WaitAndShowNextOptions()
    {
        // 1. 선택 직후 첫 번째 15초 대기
        yield return new WaitForSeconds(15f);

        // 2. 점수 자동 감소 실행
        // 모든 점수 1씩 감소
        currentP -= 1;
        currentG -= 1;
        currentF -= 1;

        // 세 가지 중 하나를 랜덤하게 골라 추가로 1 더 감소 (총 2 감소)
        int extraDropIndex = Random.Range(0, 3); // 0, 1, 2 중 하나 발생
        switch (extraDropIndex)
        {
            case 0: currentP -= 1; break;
            case 1: currentG -= 1; break;
            case 2: currentF -= 1; break;
        }

        // 3. UI 업데이트 및 게임 오버 체크
        UpdateScoreUI();

        if (currentP <= 0 || currentG <= 0 || currentF <= 0)
        {
            TriggerGameOver();
            yield break; // 점수가 0이 되면 코루틴을 여기서 종료 (다음 선택지 안 나옴)
        }

        // 4. 나머지 두 번째 15초 대기 (합쳐서 총 30초)
        yield return new WaitForSeconds(15f);

        // 5. 게임이 끝나지 않았다면 새 선택지 등장
        if (!isGameOver)
        {
            ShowNewOptions();
        }
    }

    List<int> GetRandomIndices(int count, int max)
    {
        List<int> indices = new List<int>();
        while (indices.Count < count)
        {
            int rnd = Random.Range(0, max);
            if (!indices.Contains(rnd)) indices.Add(rnd);
        }
        return indices;
    }
}
