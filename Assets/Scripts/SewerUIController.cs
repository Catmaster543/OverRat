using NUnit.Framework.Constraints;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SewerUIController : MonoBehaviour
{
    [Header("Values")]
    float purchasedMult = 1f;
    TextMeshProUGUI lastText;
    string lastInf;

    [Header("Scene references")]
    [SerializeField] private GameObject inf_buttonsPanel;
    [SerializeField] private TextMeshProUGUI inf_nameText;
    [SerializeField] private TextMeshProUGUI inf_descText;
    [SerializeField] private TextMeshProUGUI inf_costText;

    [Header("References")]
    MainSceneFlipper mainSceneFlipper;
    
    void Start()
    {
        mainSceneFlipper = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MainSceneFlipper>();

        inf_nameText.text = null;
        inf_descText.text = null;
        inf_costText.text = null;
        /*
        Button[] buttons = GetComponentsInChildren<Button>();
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => UpdateInfoPanel(button.gameObject));
        }
        */
    }

    public void Re_set()
    {
        mainSceneFlipper = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MainSceneFlipper>();
        inf_nameText.text = null;
        inf_descText.text = null;
        inf_costText.text = null;

        lastInf = null;
        /*
        Button[] buttons = GetComponentsInChildren<Button>();
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => UpdateInfoPanel(button.gameObject));
        }
        */
    }

    void Update()
    {
        
    }

    public void UpdateInfoPanel(GameObject obj)
    {
        IEffect effect = obj.GetComponent<IEffect>();
        if (effect == null)
        {
            Debug.LogError($"IEffect on the gameobject {obj.name} not found!");
        }
        if (lastText == obj.GetComponentInChildren<TextMeshProUGUI>())
        {
            if (mainSceneFlipper.playerXp >= CalculateCost(effect.costMult))
            {
                mainSceneFlipper.playerXp -= (int)CalculateCost(effect.costMult);
                mainSceneFlipper.UpdateXpCounter();
                mainSceneFlipper.playerEffects.Add(effect);
                Button button = obj.GetComponent<Button>();
                button.GetComponent<Image>().color = Color.black;
                button.enabled = false;
            }
            else
            {
                StartCoroutine(WarnLowBalance());
            }
        }
        else if (lastText != null)
        {
            lastText.text = lastInf;
        }

        inf_nameText.text = effect.Name;
        inf_descText.text = effect.Description;
        inf_costText.text = CalculateCost(effect.costMult).ToString();

        lastInf = effect.Name;
        lastText = obj.GetComponentInChildren<TextMeshProUGUI>();
        obj.GetComponentInChildren<TextMeshProUGUI>().text = "Purchase?";
    }

    float CalculateCost(float costMulti)
    {
        return ((20 * costMulti) * purchasedMult);
    }

    IEnumerator WarnLowBalance()
    {
        Debug.Log("Balance too low");
        inf_costText.color = Color.red;
        mainSceneFlipper.xpText.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        inf_costText.color = Color.white;
        mainSceneFlipper.xpText.color = Color.white;
        yield return new WaitForSeconds(0.2f);
        inf_costText.color = Color.red;
        mainSceneFlipper.xpText.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        inf_costText.color = Color.white;
        mainSceneFlipper.xpText.color = Color.white;
    }
}
