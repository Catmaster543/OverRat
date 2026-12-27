using UnityEngine;

public class HoneyInteractable : MonoBehaviour, IInteractable
{
    bool givenEffect = false;
    public void OnInteract(GameObject target, Rat rat)
    {
        if (!givenEffect)
        {
            givenEffect = true;
            rat.ShowTipText("Yummyy! Though your feet are all sticky...");
            rat.gameObject.GetComponent<FirstPersonControler>().walkSpeed = 2;
            HoneyEffect effect = gameObject.AddComponent<HoneyEffect>();
            rat.switcher.unlockedEffects.Add(effect);
        }
        else
        {
            rat.ShowTipText("Your feet are already sticky enough");
        }
    }
}
