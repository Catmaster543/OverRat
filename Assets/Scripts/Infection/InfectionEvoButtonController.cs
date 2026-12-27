using UnityEngine;
using UnityEngine.UI;

public class InfectionEvoButtonController : MonoBehaviour
{
    Button button;
    Sprite defaultSprite;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Sprite purchasedSprite;

    public bool purchased = false;

    private void Awake()
    {
        button = GetComponent<Button>();
        defaultSprite = GetComponent<Button>().image.sprite;
    }

    public void Select()
    {
        button.image.sprite = selectedSprite;
    }

    public void DeSelect()
    {
        button.image.sprite = defaultSprite;
    }

    public void Purchase()
    {
        button.image.sprite = purchasedSprite;
        button.enabled = false;
        purchased = true;
    }

    public void MakeUnavailable()
    {
        button = GetComponent<Button>();
        defaultSprite = GetComponent<Button>().image.sprite;

        button.image.color = Color.black;
        button.enabled = false;
    }

    public void MakeAvailable()
    {
        button = GetComponent<Button>();
        defaultSprite = GetComponent<Button>().image.sprite;

        button.image.color = Color.white;
        button.enabled = true;
    }

    public void MakePurchased()
    {
        button = GetComponent<Button>();

        button.image.sprite = purchasedSprite;
        button.enabled = false;
        purchased = true;
    }
}
