using System.Collections;
using System.Xml.Schema;
using UnityEngine;

public class HotTeethEffect : MonoBehaviour, IEffect
{
    public string Name => "Hot teeth";
    public string Description => "Sets the bitten target on fire, causing little damage.";
    public int Level => 0;
    public float costMult => 1f;
    public void UseEffect(Rat rat, ref float totalDamage, GameObject obj)
    {
        Person target = obj.GetComponent<Person>();
        target.StartTakeFireDamage(totalDamage, Level);
    }


}
