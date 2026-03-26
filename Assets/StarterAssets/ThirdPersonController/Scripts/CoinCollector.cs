using UnityEngine;
using TMPro; // TextMeshPro(UI 글자)를 코드로 조종하기 위해 꼭 써야 하는 주문입니다.

public class CoinCollector : MonoBehaviour
{
    public int coinCount = 0; // 현재 획득한 코인 개수

    // UI의 CoinText를 끌어다 넣을 빈칸을 만듭니다.
    public TextMeshProUGUI coinTextUI;

    void Start()
    {
        // 게임이 시작될 때 UI 글자를 "Coins: 0"으로 한 번 맞춰줍니다.
        UpdateCoinUI();
    }

    // Is Trigger가 체크된 물체(코인)에 내 몸이 닿았을 때 자동으로 실행되는 함수입니다.
    void OnTriggerEnter(Collider other)
    {
        // 만약 내 몸에 닿은 물체의 태그(이름표)가 "Coin"이라면?
        if (other.CompareTag("Coin"))
        {
            coinCount++;           // 1. 코인 개수를 1개 늘린다.
            UpdateCoinUI();        // 2. UI 글자를 바뀐 개수에 맞게 새로고침한다.
            Destroy(other.gameObject); // 3. 닿은 코인 오브젝트를 화면에서 아예 파괴(삭제)한다.
        }
    }

    // UI 글자를 새로고침하는 기능만 따로 빼둔 함수입니다.
    void UpdateCoinUI()
    {
        if (coinTextUI != null)
        {
            // 글자 내용을 "Coins: 1", "Coins: 2" 이런 식으로 바꿔줍니다.
            coinTextUI.text = "Coins: " + coinCount;
        }
    }
}