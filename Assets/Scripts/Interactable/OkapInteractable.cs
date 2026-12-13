using UnityEngine;

public class OkapInteractable : MonoBehaviour, IInteractable
{
    public void OnInteract(GameObject obj, Rat rat)
    {
        rat.ShowTipText("You feel your teeth grind against the harsh steel of the pipe..");
        SteeledTeethEffect effect = gameObject.AddComponent<SteeledTeethEffect>();
        rat.switcher.unlockedEffects.Add(effect);
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
