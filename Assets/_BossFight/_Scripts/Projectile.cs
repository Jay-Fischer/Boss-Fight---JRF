using UnityEngine;

public class Projectile : MonoBehaviour
{
    BossDamager damager;
    public int damage;
    public float lifetime;

    private void Awake()
    {
        damager = GetComponent<BossDamager>();
        damager.damage = damage;
        Invoke("KillObject", lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Ground") || other.CompareTag("Player")){
            KillObject();
        }
    }

    public void KillObject(){
        Destroy(gameObject);
    }
}
