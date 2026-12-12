using UnityEngine;

public class SlipperySpitEffect : MonoBehaviour, IEffect
{
    public string Name => "Slippery spit";
    public string Description => "Whoops! The floor is slippery, freezes the enemy on spot for a moment, allowing you to bite them.";
    public int Level => 0;
    public float costMult => 1.2f;
    public void UseEffect(ref float damage, GameObject obj)
    {
        StartCoroutine(obj.GetComponent<WanderAi>().Freeze(2 * (1.5f * Level)));
    }
}
