using System.Collections;
using System.Globalization;
using UnityEngine;

public class Person : MonoBehaviour
{
    [Header("Values")]
    public float hp;
    public float walkSpeed;
    public int xpReward;

    [Header("Scene references")]
    private MainSceneFlipper switcher;

    [Header("References")]
    public GameObject ratPrefab;
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material hitMaterial;

    [Header("Shared references")]
    public WanderAi wanderAI;

    void Start()
    {
        switcher = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MainSceneFlipper>();
        wanderAI = GetComponent<WanderAi>();
    }

    void Update()
    {
        if (hp <= 0)
        {
            Vector3 pos = transform.position;
            pos.y = -0.4f;
            Instantiate(ratPrefab, pos, Quaternion.identity);
            switcher.playerXp += xpReward;
            switcher.UpdateXpCounter();
            switcher.people.Remove(gameObject);
            switcher.CheckCompletion();
            Destroy(gameObject);
        }
    }

    public IEnumerator TakeDamage(float damage)
    {
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        //Material currentMaterial = GetComponent<Material>();
        
        meshRenderer.material = hitMaterial;
        hp -= damage;
        yield return new WaitForSeconds(0.5f);

        meshRenderer.material = defaultMaterial;
    }

    public void StartTakeFireDamage(float damage, int level)
    {
        StartCoroutine(TakeFireDamage(damage, level));
    }
    public IEnumerator TakeFireDamage(float damage, int Level)
    {
        Debug.Log("TakingFireDamage");
        for (int i = 0; i < (Level * 2) + 2; i++)
        {
            yield return new WaitForSeconds(0.7f);
            StartCoroutine(TakeDamage((damage / 10) * (Level * 1.5f)));
        }
    }
}
