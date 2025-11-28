using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Card : MonoBehaviour
{
    [SerializeField] private GameObject front;  // face-down side
    [SerializeField] private GameObject back;   // face-up side
    [SerializeField] private string cardText;
    [SerializeField] private string pairID;

    public string CardText => cardText;  // <-- Public property to access cardText
    public string PairID => pairID;      // <-- Public property to access pairID

    public GameManager gameManager;

    private bool isFlipped = false;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnCardClicked);
        }
        else
        {
            Debug.LogError("Button component missing on card prefab.");
        }
    }

    public void SetCard(string text, string id)
    {
        cardText = text;
        pairID = id;

        TMP_Text textComponent = back.GetComponentInChildren<TMP_Text>();
        if (textComponent != null)
        {
            textComponent.text = text;
        }

        ResetCard();
    }

    public void OnCardClicked()
    {
        if (!isFlipped)
        {
            FlipCard();

            if (gameManager != null)
            {
                gameManager.CardClicked(this);
            }
        }
    }

    public void FlipCard()
    {
        front.SetActive(false);
        back.SetActive(true);
        isFlipped = true;
        Debug.Log($"Card flipped: {cardText}");
    }

    public void ResetCard()
    {
        front.SetActive(true);
        back.SetActive(false);
        isFlipped = false;
        Debug.Log($"Card reset: {cardText}");
    }

    public bool IsFlipped()
    {
        return isFlipped;
    }
}