using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class PreGameManager : MonoBehaviour
{
    [Header("References")]
    public MainSceneFlipper flipper;
    public GameObject playerPrefab;

    [Header("Scene references")]
    public GameObject pregameCanvas;
    public Transform playerSpawn;
    [SerializeField] private TextMeshProUGUI collectTimeText;
    [SerializeField] private GameObject lab;
    [SerializeField] public GameObject gameUi;
    [SerializeField] private GameObject resultObj;
    [SerializeField] private Material resultMaterial;
    [SerializeField] private GameObject infoText;
    [SerializeField] public GameObject invPanel;
    [SerializeField] private GameObject tpSpot1;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI effect1Text;
    [SerializeField] private TextMeshProUGUI effect1TT;
    public GameObject player;
    [SerializeField] GameObject sewerIntroObj;
    
    [Header("Settings")]
    //[SerializeField] private float collectTime;

    bool tick = false;

    void Start()
    {
        SpawnPlayer();
    }

    void Update()
    {
        
    }

    public void StartThePreGame()
    {
        pregameCanvas.SetActive(true);
        collectTimeText.gameObject.SetActive(true);
        infoText.SetActive(true);
        invPanel.SetActive(true);
        tpSpot1.SetActive(true);
        flipper.gameStage = Rat.GameStage.PreGame;
        StartCoroutine(flipper.ShowTipWithDelay());
    }

    public void SpawnPlayer()
    {
        GameObject spawnedPlayer = Instantiate(playerPrefab, playerSpawn);
        Rat currentRat = spawnedPlayer.GetComponent<Rat>();
        currentRat.switcher = flipper;
        currentRat.gameStage = Rat.GameStage.PreGame;
        currentRat.preGManager = this;
        flipper.gameStage = Rat.GameStage.PreGame;
        player = spawnedPlayer;
        flipper.currentRat = spawnedPlayer;
    }

    public void SetResultColors()
    {
        List<Color> ingColors = new();
        List<float> ingSmoothness = new();

        foreach (GameObject obj in flipper.collectedIngredients)
        {
            ingColors.Add(obj.GetComponent<Ingredient>().colorEffect);
            ingSmoothness.Add(obj.GetComponent<Ingredient>().smoothnessEff);
        }

        resultMaterial.color = resultObj.GetComponent<InfColorResolver>().MatchUpColor(ingColors);
        resultMaterial.SetFloat("_Glossiness", resultObj.GetComponent<InfColorResolver>().MatchUpSmoothness(ingSmoothness));
    }

    public IEnumerator BeginIntroCutscene()
    {
        flipper.FadeIn();
        yield return new WaitForSeconds(0.5f);
        collectTimeText.gameObject.SetActive(false);
        lab.SetActive(true);
        gameUi.SetActive(false);
        player.GetComponent<Rat>().forceKill = true;
        Destroy(player);
        flipper.StopFade();
        SetResultColors();
        flipper.playerDamage += CheckIngredients();
    }

    int CheckIngredients()
    {
        int bonusDamage = 0;

        foreach (GameObject obj in flipper.invSlots)
        {
            Slot slot = obj.GetComponent<Slot>();

            if (slot.currentItem != null)
            {
                bonusDamage += slot.currentItem.GetComponent<Ingredient>().damageBonus;
            }

            if (slot.effect != null)
            {
                bonusDamage += slot.effect.bonusDamage;

                effect1Text.text = slot.effect.name;
                effect1TT.text = slot.effect.description;
            }
        }

        damageText.text = $"Damage: {10 + bonusDamage}";
        return bonusDamage;
    }

    public void PlayIntroSewer()
    {
        flipper.HidePlayerUI(1);
        sewerIntroObj.SetActive(true);
        flipper.gameStage = Rat.GameStage.PreGame;
        player.GetComponent<Rat>().DisableRat();
        player.SetActive(false);
    }

    public void FinishHover()
    {
        Speaker speaker = sewerIntroObj.GetComponent<Speaker>();
        Line[] lines = new Line[3];
        lines[0] = new Line("Heeeeloooo aaaagaaaaiiiiin liiiitleeeee ooooooneeeee");
        lines[0].activeSpeaker = speaker;
        lines[1] = new Line("Sooooo yooooo'reeeee noooooow fiiiiniiiisheeeed cooooolleeeectiiiing goooodiiiieeees??");
        lines[1].activeSpeaker = speaker;
        lines[2] = new Line("Veeeeeryyyyy weeeeeell... leeeeeeet's geeeet cooookiiing!!");
        lines[2].activeSpeaker = speaker;
        flipper.gameObject.GetComponent<MisterDialogue>().StartDialogue(lines, speaker);
    }

    public void IntroCutscene()
    {
        sewerIntroObj.SetActive(false);
        StartCoroutine(BeginIntroCutscene());
    }

    public void FinishIntroCutscene()
    {
        flipper.ShowPlayerUI();
    }
}
