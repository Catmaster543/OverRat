using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainSceneFlipper : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    
    [SerializeField] private int livesLeft;
    public int playerXp;

    [Header("Scene References")]
    [SerializeField] public PreGameManager preGameManager;
    [SerializeField] private GameObject sewerCam;
    [SerializeField] private GameObject playerSpawn;
    [SerializeField] private GameObject sewerUI;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject biteTip;
    [SerializeField] public TextMeshProUGUI xpText;
    [SerializeField] private TextMeshProUGUI damageUpgradeText;
    [SerializeField] private TextMeshProUGUI rangeUpgradeText;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private Animator uniAnimator;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject killBox;
    [SerializeField] private GameObject sacrificalRatsGroup;
    [SerializeField] Animator[] sacrificalRatsAnimator;
    public GameObject lab;
    public GameObject[] invSlots = new GameObject[3];
    [SerializeField] SewerUIController sewerUIController;
    [SerializeField] Button playButton;
    public Image cursor;
    public Sprite regCursorSprite;
    public Sprite interactCursorSprite;

    [Header("Shared References")]
    public Image enemyHpIndicator;
    public int playerDamage = 10;
    public int playerRange = 3;
    public List<IEffect> playerEffects = new List<IEffect>();
    public List<IEffect> unlockedEffects = new List<IEffect>();
    public List<GameObject> people;
    public RandomIngredientsSpawner ingredientsSpawner;
    public GameObject infoObj;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI objectiveText;
    public bool showingPickUp;

    [Header("Live References")]
    public GameObject currentRat;

    public List<GameObject> collectedIngredients = new();

    public Rat.GameStage gameStage;

    private int damageUpgradeCost = 10;
    private int rangeUpgradeCost = 10;

    public List<GameObject> spawnedIngredients = new();

    public Coroutine runningTipTextCoroutine;

    bool show = false;
    float clockedTime;
    bool clock;

    [Header("Sprite references")]
    public Sprite[] effectSprites;

    void Start()
    {
        Debug.Log(unlockedEffects);

        uniAnimator.Play("FadeOut");

        foreach (GameObject obj in invSlots)
        {
            obj.GetComponent<Slot>().switcher = this;
        }
    }

    void Update()
    {
        if (clock)
        {
            if (clockedTime >= 1.5f)
            {
                infoObj.GetComponent<Animator>().SetTrigger("PopOut");
                clockedTime = 0;
                clock = false;
                showingPickUp = false;
            }
            else
            {
                clockedTime += Time.deltaTime;
            }
        }
    }

    public IEnumerator SwitchToMain(bool showTip = false)
    {
        biteTip.GetComponent<TextMeshProUGUI>().text = "Click to bite";
        if (livesLeft > 0)
        {
            sacrificalRatsAnimator[livesLeft - 1].SetTrigger("Cross");
            playButton.enabled = false;
            Color prevColor = playButton.image.color;
            playButton.image.color = Color.black;
            yield return new WaitForSeconds(1.7f);
            FadeIn();
            yield return new WaitForSeconds(0.9f);
            sacrificalRatsGroup.SetActive(false);
            xpText.gameObject.SetActive(true);
            sewerUI.SetActive(false);
            GameObject player = Instantiate(playerPrefab, playerSpawn.transform.position, playerSpawn.transform.rotation);
            Rat rat = player.GetComponent<Rat>();
            rat.switcher = this;
            rat.gameStage = gameStage;
            rat.effects = playerEffects;
            currentRat = player;
            sewerCam.SetActive(false);
            playButton.enabled = true;
            playButton.image.color = prevColor;
            FadeOut();
            yield return new WaitForSeconds(0.9f);
            inventoryPanel.SetActive(false);
            gameUI.SetActive(true);
            livesLeft--;
            biteTip.SetActive(true);
            if (showTip)
            {
                StartCoroutine(ShowTipWithDelay());
            }
        }
    }

    public IEnumerator SwitchToSewer(GameObject objToTurnOff = null)
    {
        if (livesLeft <= 0)
        {
            FadeIn();
            yield return new WaitForSeconds(0.9f);
            sewerCam.SetActive(true);
            gameOverUI.SetActive(true);
            TextMeshProUGUI gameOverText = gameOverUI.GetComponentInChildren<TextMeshProUGUI>();
            gameOverText.text = "All your rat lives are gone, Game over!";
        }
        else
        {
            FadeIn();
            yield return new WaitForSeconds(0.9f);
            if (objToTurnOff != null)
            {
                objToTurnOff.SetActive(false);
            }
            sacrificalRatsGroup.SetActive(true);
            sacrificalRatsAnimator[livesLeft - 1].SetTrigger("ReadyUp");
            sewerUIController.Re_set(unlockedEffects);
            sewerCam.SetActive(true);
            sewerUI.SetActive(true);
            gameUI.SetActive(false);
            biteTip.SetActive(false);
            FadeOut();
            yield return new WaitForSeconds(0.9f);
            livesText.text = $"Lives left: {livesLeft}";
        }
    }

    public void SwitchToMainV()
    {
        StartCoroutine(SwitchToMain());
    }

    public void SwitchToSewerV()
    {
        StartCoroutine(SwitchToSewer());
    }

    public void HideBiteTip()
    {
        biteTip.SetActive(false);
    }

    public void UpdateXpCounter()
    {
        xpText.text = $"{playerXp} xp";
    }

    public void UpgradeDamage()
    {
        if (playerXp >= damageUpgradeCost)
        {
            playerXp -= damageUpgradeCost;
            UpdateXpCounter();
            playerDamage += 10;
            damageUpgradeCost += 10;
            damageUpgradeText.text = $"Upgrade Damage \nCost: {damageUpgradeCost} xp";
        }
    }

    public void UpgradeRange()
    {
        if (playerXp >= rangeUpgradeCost)
        {
            playerXp -= rangeUpgradeCost;
            UpdateXpCounter();
            playerRange += 1;
            rangeUpgradeCost += 10;
            rangeUpgradeText.text = $"Upgrade Range \nCost: {rangeUpgradeCost} xp";
        }
    }

    public void CheckCompletion()
    {
        if (people.Count == 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            gameOverUI.SetActive(true);
            TextMeshProUGUI gameOverText = gameOverUI.GetComponentInChildren<TextMeshProUGUI>();
            gameOverText.text = "You've infected everyone, congrats!";
        }
    }

    public void FinishCollecting()
    {
        Destroy(currentRat);
    }

    public void SpawnIngredients()
    {
       StartCoroutine(ingredientsSpawner.Spawn(collectedIngredients));
    }

    public void FinishIntroCutscene()
    {
        gameStage = Rat.GameStage.Game;
        objectiveText.text = "● Infect everyone.";
        killBox.SetActive(true);
        foreach (GameObject obj in spawnedIngredients)
        {
            Destroy(obj);
        }
        StartCoroutine(SwitchToSewer(lab));
    }

    public void FadeIn()
    {
        uniAnimator.SetTrigger("FadeIn");
    }

    public void FadeOut()
    {
        uniAnimator.SetTrigger("FadeOut");
    }

    public void StopFade()
    {
        uniAnimator.SetTrigger("StopFade");
    }

    public void PlayButtonPress()
    {
        StartCoroutine(SwitchToMain());
    }

    public IEnumerator ShowTipWithDelay()
    {
        yield return new WaitForSeconds(2);
        if (currentRat != null)
        {
            if (currentRat.TryGetComponent<Rat>(out Rat rat))
            {
                if (rat.ActivateBiteTip())
                {
                    biteTip.SetActive(true);
                }
                else
                {
                    biteTip.SetActive(false);
                }
            }
        }
    }

    public void ShowPickedUpInfo(GameObject ingredient)
    {
        DisplayTipText($"Picked up {ingredient.name}");
    }

    public void DisplayTipText(string text)
    {
        infoText.text = text;
        if (!showingPickUp)
        {
            infoObj.GetComponent<Animator>().SetTrigger("PopUp");
        }
        showingPickUp = true;
        clock = true;
        clockedTime = 0;
    }

    public void ShowInfoText(string text)
    {
        DisplayTipText(text);
    }

    public void UpdatePickedUpInfo(GameObject ingredient)
    {
        infoText.text = $"Picked up {ingredient.name}"; ;
    }
    
    public void RespawnPlayer()
    {
        StartCoroutine(RespawnPlayerC());
    }

    public IEnumerator RespawnPlayerC()
    {
        FadeIn();
        yield return new WaitForSeconds(1.5f);
        GameObject player = Instantiate(playerPrefab, playerSpawn.transform.position, playerSpawn.transform.rotation);
        Rat newRat = player.GetComponent<Rat>();
        newRat.switcher = this;
        newRat.gameStage = gameStage;
        if (gameStage == Rat.GameStage.PreGame)
        {
            newRat.preGManager = preGameManager;
        }
        preGameManager.player = player;
        foreach (GameObject obj in invSlots)
        {
            obj.GetComponent<Slot>().currentItem = null;
            obj.GetComponent<Slot>().UpdateIcon();
        }
        currentRat = player;
        FadeOut();
        yield return new WaitForSeconds(0.9f);
    }

    public void ResultsConfirmClick()
    {
        lab.GetComponent<Animator>().SetTrigger("ExitResults");
    }

    public void SetCursor(bool interact)
    {
        if (interact)
        {
            cursor.sprite = interactCursorSprite;
        }
        else
        {
            cursor.sprite = regCursorSprite;
        }
    }

    public void HidePlayerUI(int option)
    {
        if (option == 0)
        {
            inventoryPanel.SetActive(false);
            gameUI.SetActive(false);
        }
        else if (option == 1)
        {
            inventoryPanel.SetActive(false);
            gameUI.SetActive(false);
            
        }
    }

    public void ShowPlayerUI()
    {
        inventoryPanel.SetActive(true);
        gameUI.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
