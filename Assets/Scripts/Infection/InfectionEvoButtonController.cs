using UnityEngine;
using UnityEngine.UI;

public class InfectionEvoButtonController : MonoBehaviour
{
    Button button;
    Sprite defaultSprite;
    [SerializeField] Sprite selectedSprite;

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
}
