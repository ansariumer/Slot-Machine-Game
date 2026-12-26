using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotMachineManager : MonoBehaviour
{
    public Button spinButton; //Spin Button
    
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
    // [SerializeField] private int reward = 50;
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
        
        // Debug.Log("SPINNNNNNN !!!!!");
        if (balance < bet) // Balance checking
        {
            noBalance.SetActive(true);
            return;
        }
        else
        {
            balance -= bet;
            UpdateBalanceUI();
        }

        reel_1.SymbolSelection();
        reel_2.SymbolSelection();
        reel_3.SymbolSelection();

        Sprite symbol1 = reel_1.ChosenSymbol();  // saves the current symbol
        Sprite symbol2 = reel_2.ChosenSymbol();
        Sprite symbol3 = reel_3.ChosenSymbol();

        if (symbol1 == symbol2 && symbol1 == symbol3) // if all the reel display same symbol
        {
            lose.SetActive(false);
            win.SetActive(true);
            Debug.Log("WINNNNN");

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
            win.SetActive(false);
            lose.SetActive(true);   
            Debug.Log("LOSE");
        }
    }

    private void UpdateBalanceUI() //Updates the balance UI
    {
        balanceText.text = balance.ToString();
    }
    
    private void UpdateBetUI() //Updates the balance UI
    {
        betText.text = bet.ToString();
    }

    public void Add() //This function add the bet value by 10
    {
        if (bet < 100) // maximum bet can be 100
        {
            bet = Mathf.Min(bet + 10, 100); //returns the smaller value
            Debug.Log("Add bet by 10");
            UpdateBetUI();    
        }
        else
        {
            return;
        }
    }

    public void Dec()
    {
        if (bet > 10) // minimum bet can be 10
        {
            bet = Mathf.Max(bet - 10, 10);
            Debug.Log("Bet decreased by 10");
            UpdateBetUI();
        }
        else
        {
            return;
        }
    }
}
