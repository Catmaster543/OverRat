using UnityEngine;

public interface IEffect
{
    public string Name { get; }
    public string Description { get; }
    public int Level { get; }
    public float costMult { get; }
    public void UseEffect(ref float totalDamage, GameObject obj);
}
