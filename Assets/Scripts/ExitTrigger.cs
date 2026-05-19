using System.Collections;
using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(GameManager.instance.CanExitLevel())
            {
                StartCoroutine(LevelExit());
            }
            else
            {
                Debug.Log("Coin belum cukup!");
            }
        }
    }

    IEnumerator LevelExit()
    {
        yield return new WaitForSeconds(0.1f);

        UIManager.instance.fadeToBlack = true;

        yield return new WaitForSeconds(2f);

        GameManager.instance.LevelComplete();
    }
}