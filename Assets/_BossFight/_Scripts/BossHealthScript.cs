using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossHealthScript : MonoBehaviour
{
    public UnityEvent<float> restart;
    Animator anim;
    public BossLogic logic;
    public int bossHealth = 300;
    bool dead;
    public int hitDamage = 10;

    [Header("Skin Mesh Materials")]
    public SkinnedMeshRenderer skin;
    public Material baseMat;
    public Material hitFlashMat;

    [Header("Stun Timer")]
    public float stunTimer = 0.25f;
    [SerializeField] private float _stun;

    private void Awake()
    {
        logic = GetComponent<BossLogic>();
        anim = GetComponentInChildren<Animator>();
        skin = GetComponentInChildren<SkinnedMeshRenderer>();
    }

    private void Update()
    {
        if (_stun > 0) _stun -= Time.deltaTime;
        else _stun = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "SwordHitVolume" && _stun <= 0)
        {
            _stun = stunTimer;
            StartCoroutine(TakeDamage());
        } 
    }

    IEnumerator TakeDamage()
    {
        bossHealth -= hitDamage;
        if (bossHealth > 0)
        {
            skin.material = hitFlashMat;
            yield return new WaitForSeconds(0.1f);
            skin.material = baseMat;
        }

        else if (!dead)
        {
            dead = true;
            Debug.Log("BOSS IS DEAD");
            logic.enabled = false;
            anim.SetTrigger("Dead");
            restart?.Invoke(5);
        }
    }
}
