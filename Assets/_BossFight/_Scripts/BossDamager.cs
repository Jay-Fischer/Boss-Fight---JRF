using UnityEngine;
using UnityEngine.Events;

public class BossDamager : MonoBehaviour
{
    public UnityEvent<int> damagePlayer;
    PlayerHealth player;
    public int damage;

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        if (player != null){
            damagePlayer.AddListener(player.takeDamage);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")){
            damagePlayer?.Invoke(damage);
        }
    }
}
