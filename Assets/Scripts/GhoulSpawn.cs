using UnityEngine;

public class GhoulSpawn : MonoBehaviour
{
    public Animator ghoulAnimator;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            ghoulAnimator.SetTrigger("Appear");
            GameObject.FindGameObjectWithTag("SceneManager").GetComponent<MainSceneFlipper>().objectiveText.text = "● Talk to the weird blue rat.";
            Destroy(gameObject);
        }
    }
}
