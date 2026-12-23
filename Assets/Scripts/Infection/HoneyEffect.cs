using UnityEngine;

public class HoneyEffect : MonoBehaviour, IEffect
{
    public string Name => "Honeyglazed glands";
    public string Description => "Extra damage each bite, but slows you down.";
    public int Level => 0;
    public float costMult => 3f;
    public void UseEffect(Rat rat, ref float totalDamage, GameObject obj)
    {
        totalDamage *= 1.2f;
    }
}
