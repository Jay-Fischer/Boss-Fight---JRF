using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public PlayerAttack attacking;
    public PlayerController controller;
    public int health = 100;
    public SkinnedMeshRenderer skin;
    public Material baseMat;
    public Material hitFlashMat;
    float immunityTime = 0.5f;
    private float immunityTimer;
    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        attacking = GetComponent<PlayerAttack>();
        skin = GetComponentInChildren<SkinnedMeshRenderer>();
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
            StartCoroutine(hitFlash());

            if (health <= 0)
            {
                controller.enabled = false;
                attacking.enabled = false;
            }
        }
    }

    IEnumerator hitFlash(){
        if (health > 0)
        {
            skin.material = hitFlashMat;
            yield return new WaitForSeconds(0.1f);
            skin.material = baseMat;
        }
    }
}
