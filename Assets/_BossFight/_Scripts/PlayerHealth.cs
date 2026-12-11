using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public UnityEvent<float> restart;
    public PlayerAttack attacking;
    public PlayerController controller;
    public int health = 100;
    float immunityTime = 0.5f;
    private float immunityTimer;
    private void Awake()
    {
        healthText.text = ("HEALTH: " + health).ToString();
        controller = GetComponent<PlayerController>();
        attacking = GetComponent<PlayerAttack>();
    }

    private void Update()
    {
        if(immunityTimer > 0) {immunityTimer -= Time.deltaTime;}
        else {immunityTimer = 0; }
    }

    public void takeDamage(int amount){
        if (immunityTimer <= 0)
        {
            immunityTimer = immunityTime;
            health -= amount;
            healthText.text = ("HEALTH: " + health).ToString();

            if (health <= 0)
            {
                controller.enabled = false;
                attacking.enabled = false;
                restart?.Invoke(1);
            }
        }
    }
}
