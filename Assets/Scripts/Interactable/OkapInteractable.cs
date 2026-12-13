using UnityEngine;

public class OkapInteractable : MonoBehaviour, IInteractable
{
    bool used = false;
    public void OnInteract(GameObject obj, Rat rat)
    {
        if (!used)
        {
            used = true;
            rat.ShowTipText("You feel your teeth grind against the harsh steel of the pipe..");
            SteeledTeethEffect effect = gameObject.AddComponent<SteeledTeethEffect>();
            rat.switcher.unlockedEffects.Add(effect);
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
