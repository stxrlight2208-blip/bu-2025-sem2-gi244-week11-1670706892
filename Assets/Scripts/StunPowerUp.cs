using System.Collections;
using UnityEngine;

public class StunPowerUp : MonoBehaviour
{
    public float stunTime = 5f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Stun Activated!");
            StartCoroutine(StunEnemies());
            Destroy(gameObject);
        }
    }

    IEnumerator StunEnemies()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();

        foreach (Enemy e in enemies)
        {
            e.isStunned = true;
        }

        yield return new WaitForSeconds(stunTime);

        foreach (Enemy e in enemies)
        {
            e.isStunned = false;
        }
    }
}
