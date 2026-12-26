
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class SlotMachineManager : MonoBehaviour
{
    public Button spinButton;

    public ReelController reel_1;
    public ReelController reel_2;
    public ReelController reel_3;

    public GameObject win;
    public GameObject lose;
    public GameObject noBalance;

    public TextMeshProUGUI balanceText;
    public TextMeshProUGUI betText;

    [SerializeField] private int balance = 100;
    [SerializeField] private int bet = 10;

    public Button add;
    public Button dec;

    void Start()
    {
        win.SetActive(false);
        lose.SetActive(false);
        noBalance.SetActive(false);

        UpdateBalanceUI();
        UpdateBetUI();
    }

    public void SpinClicked()
    {
        win.SetActive(false);
        lose.SetActive(false);
        noBalance.SetActive(false);

        if (balance < bet)
        {
            noBalance.SetActive(true);
            return;
        }

        balance -= bet;
        UpdateBalanceUI();

        spinButton.interactable = false;
        add.interactable = false;
        dec.interactable = false;

        StartCoroutine(SpinAllReel());
    }

    IEnumerator SpinAllReel()
    {
        reel_1.StartSpin();
        reel_2.StartSpin();
        reel_3.StartSpin();

        yield return new WaitWhile(() =>
            reel_1.IsSpinning() ||
            reel_2.IsSpinning() ||
            reel_3.IsSpinning()
        );

        Sprite symbol1 = reel_1.GetCenterSymbol();
        Sprite symbol2 = reel_2.GetCenterSymbol();
        Sprite symbol3 = reel_3.GetCenterSymbol();

        if (symbol1 == symbol2 && symbol1 == symbol3)
        {
            win.SetActive(true);
            Debug.Log("WIN!");

            int reward = 0;

            if (bet >= 80)
            {
                reward = 120;
            }
            else if (bet >= 50)
            {
                reward = 70;
            }
            else if (bet >= 20)
            {
                reward = 40;
            }
            else
            {
                reward = 20;
            }

            balance += reward;
            UpdateBalanceUI();
        }
        else
        {
            lose.SetActive(true);
            Debug.Log("LOSE");
        }

        Debug.Log("All reels stopped!");

        spinButton.interactable = true;
        add.interactable = true;
        dec.interactable = true;
    }

    private void UpdateBalanceUI()
    {
        balanceText.text = balance.ToString();
    }

    private void UpdateBetUI()
    {
        betText.text = bet.ToString();
    }

    public void Add()
    {
        if (bet < 100)
        {
            bet = Mathf.Min(bet + 10, 100);
            Debug.Log("Add bet by 10");
            UpdateBetUI();
        }
    }

    public void Dec()
    {
        if (bet > 10)
        {
            bet = Mathf.Max(bet - 10, 10);
            Debug.Log("Bet decreased by 10");
            UpdateBetUI();
        }
    }
}
