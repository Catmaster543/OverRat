using UnityEngine;

public class SteeledTeethEffect : MonoBehaviour, IEffect
{
    public string Name => "Steeled teeth";
    public string Description => "Increases your damage by 1.5x";
    public int Level => 0;
    public float costMult => 1.5f;
    public void UseEffect(Rat rat, ref float totalDamage, GameObject obj)
    {
        totalDamage *= 1.5f;
    }
}
