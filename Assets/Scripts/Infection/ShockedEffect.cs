using UnityEngine;

public class ShockedEffect : MonoBehaviour, IEffect
{
    public string Name => "Shocked";
    public string Description => "Causes the bitten target to damage people in range";
    public int Level => 0;
    public float costMult => 2f;
    public void UseEffect(Rat rat, ref float totalDamage, GameObject obj)
    {

    }
}
