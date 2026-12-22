using UnityEngine;

public class PCInteractable : MonoBehaviour, IInteractable
{
    bool givenEffect = false;
    public void OnInteract(GameObject obj, Rat rat)
    { 
        if (!givenEffect)
        {
            givenEffect = true;
            rat.ShowTipText("BZZZ! You got hit by electricity!");
            HotTeethEffect effect = gameObject.AddComponent<HotTeethEffect>();
            rat.switcher.unlockedEffects.Add(effect);
        }
    }
}
