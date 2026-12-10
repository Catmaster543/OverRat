using System.Collections;
using System.Xml.Schema;
using UnityEngine;

public class HotTeethEffect : MonoBehaviour, IEffect
{
    public string Name => "Hot teeth";
    public string Description => "Sets the bitten target on fire, causing little damage.";
    public int Level => 0;
    public float costMult => 1f;
    public void UseEffect(ref float totalDamage, GameObject obj)
    {
        StartCoroutine(TakeFireDamage(totalDamage, obj));
    }

    IEnumerator TakeFireDamage(float damage, GameObject obj)
    {
        Person targetPerson = obj.GetComponent<Person>();
        for (int i = 0; i < (Level * 2) + 2; i++)
        {
            yield return new WaitForSeconds(0.7f);
            StartCoroutine(targetPerson.TakeDamage((damage / 10) * (Level * 1.5f)));
        }
    }
}
