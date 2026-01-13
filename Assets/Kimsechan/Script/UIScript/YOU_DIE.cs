using UnityEngine;

public class YOU_DIE : MonoBehaviour
{
    public GameObject youdied;

    private void Update()
    {
        if (PlayerManager.instance.Hp > 0) return;
        youdied.SetActive(true);
    }
}
