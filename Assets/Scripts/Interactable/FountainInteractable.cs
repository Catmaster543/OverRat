using System.Collections;
using UnityEngine;

public class FountainInteractable : MonoBehaviour, IInteractable
{
    int timesCracked = 0;
    Rat player;
    ParticleSystem splash;

    public void OnInteract(GameObject obj, Rat rat)
    {
        player = rat;
        Crack();
    }

    public void Crack()
    {
        if (timesCracked <= 3)
        {
            player.ShowTipText("You bite with all your force but the concrete doesn't even budge..");
        }
        if (timesCracked <= 6 && timesCracked >= 3)
        {
            player.ShowTipText("The concrete seems to crack ever so slightly..");
        }
        if (timesCracked == 7)
        {
            StartCoroutine(SplashThePlayer());
            player.ShowTipText("SPLASH! You're now soaking wet, amazing...");
            SlipperySpitEffect effect = gameObject.AddComponent<SlipperySpitEffect>();
            player.switcher.unlockedEffects.Add(effect);
        }
        if (timesCracked >= 8)
        {
            player.ShowTipText("You've already gotten splashed; no point in getting soaked twice silly!");
        }

        timesCracked++;
    }

    public IEnumerator SplashThePlayer()
    {
        splash.Play();
        yield return new WaitForSeconds(2f);
        splash.Stop();
    }

    void Start()
    {
        splash = GetComponent<ParticleSystem>();
        splash.Stop();
    }

    void Update()
    {
        
    }
}
