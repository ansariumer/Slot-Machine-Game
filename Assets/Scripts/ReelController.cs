using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    private Image newSymbol;
    public Sprite[] symbols;
    
    void Start()
    {
        newSymbol = GetComponent<Image>(); // Component reference
    }

    public void SymbolSelection()
    {
        newSymbol.sprite = symbols[Random.Range(0, symbols.Length)]; // Select a random symbol and change the source image
    }

    public Sprite ChosenSymbol() //This gives the currently displayed symbol
    {
        return newSymbol.sprite;
    }
}
