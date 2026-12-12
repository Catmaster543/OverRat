using UnityEngine;
using UnityEngine.UI;

public class InfectionEvoButtonController : MonoBehaviour
{
    Button button;
    Sprite defaultSprite;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Sprite purchasedSprite;

    void Start()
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
    }

    void MakeUnavailable()
    {
        button.image.color = Color.black;
        button.enabled = false;
    }
}
