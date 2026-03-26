using UnityEngine;
using BackEnd; // 뒤끝 SDK
using System.Collections.Generic;
using TMPro;

public class BackendManager : MonoBehaviour
{
    public static BackendManager Instance;

    public string rankingUUID = "019d298f-7453-7f58-a29d-e21dfca25fc7";
    public int currentScore = 0;

    public TextMeshProUGUI scoreTextUI;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // 1. 뒤끝 초기화
        var bro = Backend.Initialize();
        if (bro.IsSuccess())
        {
            Debug.Log("초기화 성공! 게스트 로그인을 시도합니다.");
            CustomLogin();
        }
    }

    public void UpdateScoreUI()
    {
        if (scoreTextUI != null)
        {
            scoreTextUI.text = "점수: " + currentScore;
        }
    }

    // 2. 게스트 로그인 (가장 간편한 방식)
    public void CustomLogin()
    {
        Backend.BMember.GuestLogin("게스트로그인", bro =>
        {
            if (bro.IsSuccess()) Debug.Log("로그인 성공!");
            else Debug.LogError("로그인 실패: " + bro.GetMessage());
        });
    }

    // 3. 점수 서버에 저장하기
    public void SaveScoreToBackend()
    {
        Param param = new Param();
        param.Add("score", currentScore);

        Backend.GameData.Insert("ScoreTable", param, bro =>
        {
            if (bro.IsSuccess()) Debug.Log("서버에 점수 저장 완료!");
        });
    }

    // 4. 랭킹 불러오기 (콘솔창 출력용)
    public void GetRanking()
    {
        Backend.URank.User.GetRankList(rankingUUID, 10, bro =>
        {
            if (bro.IsSuccess())
            {
                var json = bro.FlattenRows();
                Debug.Log("=== 실시간 랭킹 TOP 10 ===");
                for (int i = 0; i < json.Count; i++)
                {
                    string nick = json[i].ContainsKey("nickname") ? json[i]["nickname"].ToString() : "무명";
                    string score = json[i]["score"].ToString();
                    Debug.Log($"{i + 1}등: {nick} ({score}점)");
                }
            }
        });
    }

    private void OnApplicationQuit()
    {
        // 점수가 0점보다 클 때만 저장하도록 조건을 걸어주는 것이 좋습니다.
        if (currentScore > 0)
        {
            Debug.Log("게임 종료를 감지했습니다. 점수를 서버에 저장합니다...");

            // 동기(Sync) 방식으로 저장하면 종료 직전 확실하게 데이터를 보낼 수 있습니다.
            SaveScoreToBackendSync();
        }
    }

    // 종료 시에는 비동기보다 '동기' 방식이 더 안전할 수 있습니다.
    public void SaveScoreToBackendSync()
    {
        Param param = new Param();
        param.Add("score", currentScore);

        // Backend.GameData.Insert 뒤에 'Sync'를 붙이면 응답이 올 때까지 기다립니다.
        var bro = Backend.GameData.Insert("ScoreTable", param);

        if (bro.IsSuccess())
        {
            Debug.Log("종료 전 서버 저장 성공!");
        }
        else
        {
            Debug.LogError("저장 실패: " + bro.GetMessage());
        }
    }

}