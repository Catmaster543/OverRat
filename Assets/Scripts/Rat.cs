using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Rat : MonoBehaviour
{
    public MainSceneFlipper switcher;
    public PreGameManager preGManager;
    public FirstPersonControler firstPersonControler;
    public float damage;
    public float range;
    public float biteCd;
    private Ray ray;
    private Ray intRay;

    private float clocker;
    private bool biteTipActive = true;
    private Image enemyHpIndicator;

    public List<GameObject> collectedIngredients = new();

    public GameStage gameStage;
    public bool forceKill;

    private Camera playerCam;

    float interactClocker = 0f;

    #region Infection
    public List<IEffect> effects = new List<IEffect>();
    #endregion

    public enum GameStage
    {
        Intro,
        PreGame,
        Game
    }

    void Start()
    {
        enemyHpIndicator = switcher.enemyHpIndicator;
        damage = switcher.playerDamage;
        range = switcher.playerRange;
        playerCam = GetComponentInChildren<Camera>();
        firstPersonControler = GetComponent<FirstPersonControler>();
    }
    void Update()
    {
        clocker += Time.deltaTime;
        interactClocker += Time.deltaTime;

        if (interactClocker >= 0.2f)
        {
            intRay = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            CheckForInteractions();
            interactClocker = 0f;
        }

    }

    public void Bite()
    {
        if (biteTipActive)
        {
            switcher.HideBiteTip();
            StopCoroutine(switcher.ShowTipWithDelay());
            biteTipActive = false;
        }
        if (clocker >= biteCd)
        {
            clocker = 0;
            ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            CheckForCollisions();
        }
    }

    void CheckForInteractions()
    {
        if (Physics.Raycast(intRay, out RaycastHit hit, range))
        {
            if (hit.collider.gameObject.tag == "Person" && gameStage == GameStage.Game || hit.collider.gameObject.tag == "Ingredient" && gameStage == GameStage.PreGame || hit.collider.gameObject.tag == "NPC" || hit.collider.gameObject.tag == "Interactable")
            {
                switcher.SetCursor(true);
            }
            else
            {
                switcher.SetCursor(false);
            }
        }
        else
        {
            switcher.SetCursor(false);
        }
    }

    void CheckForCollisions()
    {
        Debug.Log("Shot a ray");
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            if (hit.collider.gameObject.tag == "Person" && gameStage == GameStage.Game)
            {
                #region Base setup
                float totalDamage = 0;
                #endregion
                
                #region Damage calculation
                totalDamage += damage;
                #endregion

                #region Infection effects
                foreach (IEffect effect in effects)
                {
                    effect.UseEffect(this, ref totalDamage, hit.collider.gameObject);
                }
                #endregion

                Debug.Log("Hit a person (aka. valid target)");
                Person person = hit.collider.gameObject.GetComponent<Person>();
                enemyHpIndicator.gameObject.SetActive(true);
                Debug.Log("Interrupting all coroutines..");
                StopCoroutine(DisableEnemyHpIndicator());
                StartCoroutine(person.TakeDamage(totalDamage));
                enemyHpIndicator.rectTransform.sizeDelta = new Vector3(person.hp * 2, enemyHpIndicator.rectTransform.sizeDelta.y);
                Debug.Log("Starting a new coroutine");
                StartCoroutine(DisableEnemyHpIndicator());
            }
            else if (hit.collider.gameObject.tag == "Ingredient" && gameStage == GameStage.PreGame)
            {
                bool found = false;
                Debug.Log("Hit an ingredient");
                for (int i  = 0; i < switcher.invSlots.Length; i++)
                {
                    Slot currentSlot = switcher.invSlots[i].GetComponent<Slot>();
                    Debug.Log($"Current slot is {currentSlot}");
                    if (currentSlot.currentItem == null)
                    {
                        found = true;
                        currentSlot.currentItem = hit.collider.gameObject;
                        currentSlot.UpdateIcon();
                        collectedIngredients.Add(hit.collider.gameObject);
                        if (hit.collider.gameObject.GetComponent<Ingredient>().isChild)
                        {
                            hit.collider.transform.parent.gameObject.SetActive(false);
                        }
                        hit.collider.gameObject.SetActive(false);
                        switcher.collectedIngredients = collectedIngredients;
                        if (!switcher.showingPickUp)
                        {
                            switcher.ShowPickedUpInfo(hit.collider.gameObject);
                        }
                        else
                        {
                            switcher.UpdatePickedUpInfo(hit.collider.gameObject);
                        }
                        break;
                    }
                }
                if (!found)
                {
                    Debug.Log("Inventory full, unable to pick up!");
                }
            }
            else if (hit.collider.gameObject.tag == "NPC")
            {
                Debug.Log("Hit an NPC, starting dialogue.");
                GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MisterDialogue>().StartDialogue(hit.collider.gameObject.GetComponent<Speaker>().lines, hit.collider.gameObject.GetComponent<Speaker>());
            }
            else if (hit.collider.gameObject.tag == "Interactable")
            {
                Debug.Log("Hit something interactable, interacting with it.");
                IInteractable interactable = hit.collider.gameObject.GetComponent<IInteractable>();
                interactable.OnInteract(hit.collider.gameObject, this);
            }
            else
            {
                Debug.Log("Hit something else");
            }
        }
        else
        {
            Debug.Log("Missed, or object is out of range");
        }
    }

    private void OnDestroy()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        switcher.collectedIngredients = collectedIngredients;
        if (gameStage == GameStage.Intro || gameStage == GameStage.PreGame && !forceKill)
        {
            switcher.RespawnPlayer();
        }
        if (gameStage == GameStage.Game)
        {
            switcher.SwitchToSewerV();
        }
        forceKill = false;
    }

    public IEnumerator DisableEnemyHpIndicator()
    {
        Debug.Log("Waiting 2s till hiding the indicator.");
        yield return new WaitForSeconds(2);
        Debug.Log("2s passed without interuption, hiding the indicator.");
        enemyHpIndicator.gameObject.SetActive(false);
    }

    public bool ActivateBiteTip()
    {
        if (biteTipActive)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ShowTipText(string text)
    {
        switcher.ShowInfoText(text);
    }

    public void DisableRat()
    {
        preGManager.gameUi.SetActive(false);
        preGManager.pregameCanvas.SetActive(false);
        playerCam.gameObject.SetActive(false);
        firstPersonControler.frozen = true;
    }

    public void EnableRat()
    {
        preGManager.gameUi.SetActive(true);
        preGManager.pregameCanvas.SetActive(true);
        playerCam.gameObject.SetActive(true);
        firstPersonControler.frozen = false;
    }

    public void GiveEffectToAllItems(Effect effect)
    {
        foreach (GameObject obj in switcher.invSlots)
        {
            obj.GetComponent<Slot>().EffectSlot(effect);
        }
    }
}
