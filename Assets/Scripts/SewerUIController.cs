using NUnit.Framework;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SewerUIController : MonoBehaviour
{
    [Header("Values")]
    float purchasedMult = 1f;
    IEffect lastEffect;
    string lastInf;
    InfectionEvoButtonController lastButtonController;
    List<InfectionEvoButtonController> evoButtons = new List<InfectionEvoButtonController>();

    [Header("Scene references")]
    [SerializeField] private GameObject inf_buttonsPanel;
    [SerializeField] private TextMeshProUGUI inf_nameText;
    [SerializeField] private TextMeshProUGUI inf_descText;
    [SerializeField] private TextMeshProUGUI inf_costText;
    [SerializeField] private GameObject purchaseTextObj;

    [Header("References")]
    [SerializeField] MainSceneFlipper mainSceneFlipper;
    
    void Start()
    {
        mainSceneFlipper = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MainSceneFlipper>();

        inf_nameText.text = null;
        inf_descText.text = null;
        inf_costText.text = null;
        purchaseTextObj.SetActive(false);

        InfectionEvoButtonController[] buttons = GetComponentsInChildren<InfectionEvoButtonController>();
        Debug.Log($"Found {buttons}, {buttons.Length}");
        for (int i = 0; i < buttons.Length; i++)
        {
            evoButtons.Add(buttons[i]);
        }
    }

    public void Re_set(List<IEffect> unlockedEffects)
    {
        evoButtons.Clear();
        InfectionEvoButtonController[] buttons = GetComponentsInChildren<InfectionEvoButtonController>();
        Debug.Log($"Found {buttons}, {buttons.Length}");
        for (int i = 0; i < buttons.Length; i++)
        {
            evoButtons.Add(buttons[i]);
        }
        Debug.Log($"Passed in: {unlockedEffects.Count}");
        Debug.Log($"EvoButtons present: {evoButtons.Count}");
        foreach (InfectionEvoButtonController evoButton in evoButtons)
        {
            bool found = false;
            foreach (IEffect effect in unlockedEffects)
            {
                if (effect.Name == evoButton.GetComponent<IEffect>().Name && !mainSceneFlipper.playerEffects.Contains(effect))
                {
                    Debug.Log($"Found {evoButton} in {effect}");
                    bool found2 = false;
                    foreach (IEffect effect2 in mainSceneFlipper.playerEffects)
                    {
                        if (effect2.Name == effect.Name)
                        {
                            Debug.Log($"Player already has {effect}.");
                            evoButton.MakePurchased();
                            found2 = true;
                            found = true;
                        }
                    }
                    if (!found2)
                    {
                        Debug.Log($"{effect} is not already on player and fits.");
                        evoButton.MakeAvailable();
                        evoButton.DeSelect();
                        found = true;
                    }
                }
            }
            if (!found)
            {
                Debug.Log($"{evoButton} not found => is not unlocked.");
                evoButton.MakeUnavailable();
            }
        }
        
        if (lastButtonController != null && !lastButtonController.purchased)
        {
            lastButtonController.DeSelect();
        }

        mainSceneFlipper = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MainSceneFlipper>();
        inf_nameText.text = null;
        inf_descText.text = null;
        inf_costText.text = null;

        lastInf = null;
    }

    void Update()
    {
        
    }
    
    public void UpdateInfoPanel(GameObject obj)
    {
        IEffect effect = obj.GetComponent<IEffect>();
        bool purchase = false;
        if (effect == null)
        {
            Debug.LogError($"IEffect on the gameobject {obj.name} not found!");
        }
        if (lastEffect == effect)
        {
            if (mainSceneFlipper.playerXp >= CalculateCost(effect.costMult))
            {
                #region Technical part
                mainSceneFlipper.playerXp -= (int)CalculateCost(effect.costMult);
                mainSceneFlipper.UpdateXpCounter();
                mainSceneFlipper.playerEffects.Add(effect);
                #endregion

                #region Visual part
                if (obj.TryGetComponent<InfectionEvoButtonController>(out InfectionEvoButtonController buttonController3))
                {
                    purchase = true;
                    buttonController3.Purchase();
                }
                else
                {
                    Debug.LogError($"{obj.name} is missing the InEButtonController! - lil Purchase");
                }

                inf_costText.text = null;
                inf_descText.text = null;
                inf_nameText.text = null;
                purchaseTextObj.SetActive(false);
                #endregion
            }
            else
            {
                StartCoroutine(WarnLowBalance());
            }
        }
        else if (lastEffect != null)
        {
            
        }

        if (!purchase)
        {
            inf_nameText.text = effect.Name;
            inf_descText.text = effect.Description;
            inf_costText.text = CalculateCost(effect.costMult).ToString();
            purchaseTextObj.SetActive(true);
        }

        lastInf = effect.Name;
        lastEffect = effect; 
        if (lastButtonController != null && !lastButtonController.purchased && !purchase)
        {
            lastButtonController.DeSelect();
        }
        else
        {
            Debug.LogError($"{obj.name} is missing the InEButtonController!");
        }
        
        if (obj.TryGetComponent<InfectionEvoButtonController>(out InfectionEvoButtonController buttonController2) && !purchase)
        {
            Debug.Log($"Selecting {buttonController2} on {buttonController2.gameObject.name}");
            buttonController2.Select();
            lastButtonController = buttonController2;
        }
        else if (purchase)
        {
            purchase = false;
        }
        else
        {
            Debug.LogError($"{obj.name} is missing the InEButtonController!");
        }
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
