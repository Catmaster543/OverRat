using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SewerUIController : MonoBehaviour
{
    [Header("Values")]
    float purchasedMult = 1f;

    [Header("Scene references")]
    [SerializeField] private GameObject inf_buttonsPanel;
    [SerializeField] private TextMeshProUGUI inf_nameText;
    [SerializeField] private TextMeshProUGUI inf_descText;
    [SerializeField] private TextMeshProUGUI inf_costText;

    void Start()
    {
        Button[] buttons = GetComponentsInChildren<Button>();
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => UpdateInfoPanel(button.gameObject));
        }
    }

    void Update()
    {
        
    }

    public void UpdateInfoPanel(GameObject obj)
    {
        IEffect effect = obj.GetComponent<IEffect>();
        inf_nameText.text = effect.Name;
        inf_descText.text = effect.Description;
        inf_costText.text = CalculateCost(effect.costMult);
    }

    string CalculateCost(float costMulti)
    {
        return ((20 * costMulti) * purchasedMult).ToString();
    }
}
