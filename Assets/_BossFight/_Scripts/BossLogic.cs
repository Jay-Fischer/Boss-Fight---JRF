using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.Experimental.GraphView.GraphView;

public class BossLogic : MonoBehaviour
{
	public enum bossStates
    {
		Chase,
		Charge,
		Melee,
		Jump,
		Barrage,
		Recover
    }

	[Header("References")]
    [SerializeField] NavMeshAgent agent;
    [SerializeField] bossStates state;
    [SerializeField] float barrageTime = 60;
    [SerializeField] float chargeTime = 10;
    [SerializeField] Transform player;
	[SerializeField] BossDamager damager;
	[SerializeField] PlayerHealth playerHealth;
    [SerializeField] Transform arenaCenter;
	[SerializeField] Transform projectileSpawn;
	[SerializeField] Rigidbody projectilePrefab;
	[SerializeField] Animator anim;

	[Header("Movement")]
    float moveSpeed = 4;
    float turnSpeed = 80;

	[Header("Melee")]
	float meleeAttackDistance = 1;
    int meleeDamage = 10;
    float MeleeRecoveryTime = 1.2f;

	[Header("Charge")]
    [SerializeField] float timeUntilNextCharge;
    float chargeAttackDistance = 5;
	float windUpTime = 0.5f;
	float chargeDuration = 2;
	float chargeSpeed = 8;
	float chargeRecoveryTime = 2.5f;

	[Header("Jump and Fireball Barrage")]
    [SerializeField] float timeUntilJump;
	float jumpDuration = 1;
    float jumpHeight = 25;
    int numberOfBarrages = 3;
    float barrageInterval = 0.8f;
    int numberOfFireballs = 7;
    float spreadAngle = 90;
    float barrageRecoveryTime = 1.5f;

	[Header("Bools")]
    bool inMeleeRange;
    bool inChargeRange;

    [Header("AnimationHashes")]
	private static readonly int speedHash   = Animator.StringToHash("Speed");
	private static readonly int meleeHash   = Animator.StringToHash("Melee");
	private static readonly int windUpHash  = Animator.StringToHash("WindUp");
	private static readonly int chargeHash  = Animator.StringToHash("Charge");
	private static readonly int summonHash  = Animator.StringToHash("Summon");
	private static readonly int deathHash   = Animator.StringToHash("Dead");
    private static readonly int chasingHash = Animator.StringToHash("Chasing");

    private void Awake()
    {
		player = FindAnyObjectByType<PlayerController>().transform;
		damager = GetComponentInChildren<BossDamager>();
        agent = GetComponent<NavMeshAgent>();
		anim = GetComponentInChildren<Animator>();

		damager.damage = meleeDamage;
		damager.enabled = false;
		agent.speed = moveSpeed;
		agent.angularSpeed = turnSpeed;
		agent.updateRotation = false;
		timeUntilJump = Time.time + barrageTime;
    }

    private void Update()
    {
		float distance = Vector3.Distance(player.transform.position, transform.position);

		if(distance <= meleeAttackDistance) inMeleeRange = true;
		else inMeleeRange = false;
		if(distance <= chargeAttackDistance) inChargeRange = true;

        switch(state){
			case bossStates.Chase:
				if(distance > 2){
					agent.speed = moveSpeed;
                    anim.SetFloat(speedHash, 1);
                    agent.SetDestination(player.position);
                }
				else{
					anim.SetFloat(speedHash, 0);
					agent.speed = 0;
				}
                
                facePlayer();
				if (timeUntilJump > 0){
					timeUntilJump -= Time.deltaTime;
				}
				else{
                    Debug.Log("Attempting Jump");
                    StartCoroutine(fireballJump());
				}

				if(timeUntilNextCharge > 0){
					timeUntilNextCharge -= Time.deltaTime;
				}
				else if (timeUntilNextCharge <=0 && inChargeRange == true){
					StartCoroutine(chargeAttack());
				}
				if(inMeleeRange){
					Debug.Log("Attempting Melee Attack...");
					StartCoroutine(closeAttack());
				}
				break;
			case bossStates.Charge:
				break;
			case bossStates.Melee:
				break;
			case bossStates.Jump:
				break;
			case bossStates.Barrage:
                facePlayer();
                break;
			case bossStates.Recover:
				break;
		}
    }

	IEnumerator closeAttack(){
		stopChasing();
		anim.SetTrigger(meleeHash);
		state = bossStates.Melee;
		damager.enabled = true;
        yield return new WaitForSeconds(1f);
		damager.enabled = false;
		StartCoroutine(recover(MeleeRecoveryTime));
	}

	IEnumerator chargeAttack(){
		stopChasing();
		state = bossStates.Charge;
		anim.SetTrigger(windUpHash);
		yield return new WaitForSeconds(windUpTime);
        anim.SetTrigger(chargeHash);
        yield return new WaitForSeconds(chargeDuration);
		timeUntilNextCharge = chargeTime;
		StartCoroutine(recover(chargeRecoveryTime));
    }

	IEnumerator fireballJump(){
		stopChasing();
		state = bossStates.Jump;
		yield return new WaitForSeconds(jumpDuration);

		state = bossStates.Barrage;
		for(int i = 0; i < numberOfBarrages; i ++){
            anim.SetTrigger(summonHash);
			yield return new WaitForSeconds(0.3f);
            spawnFireball();
            Debug.Log("Fireball!");
            yield return new WaitForSeconds(barrageInterval);
		}
		timeUntilJump = barrageTime;
		StartCoroutine(recover(barrageRecoveryTime));
    }

	IEnumerator recover(float recovery){
		state = bossStates.Recover;
		yield return new WaitForSeconds(recovery);
		anim.SetBool(chasingHash, true);
		state = bossStates.Chase;
		agent.speed = moveSpeed;
		agent.isStopped = false;
	}

	void spawnFireball(){
        Rigidbody _shot;
        float angleStep = spreadAngle / (numberOfFireballs - 1);
        float startAngle = -spreadAngle / 2f;


        for (int i = 0; i < numberOfFireballs; i++)
        {
            float _angle = startAngle + angleStep * i;
            Quaternion _rotation = Quaternion.AngleAxis(_angle, Vector3.up);

            Vector3 _direction = _rotation * transform.forward;

            _shot = Instantiate(projectilePrefab, projectileSpawn.position,
                Quaternion.LookRotation(_direction)) as Rigidbody;
            _shot.AddForce(_direction * (400f));
        }
    }

	void stopChasing(){
		agent.speed = 0;
		agent.isStopped = true;
		anim.SetBool(chasingHash, false);
	}

	void facePlayer(){
		Vector3 lookPosition = player.position - transform.position;
			
		Quaternion lookRotation = Quaternion.LookRotation(lookPosition);
		transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);
    }
}

/*
**** You want to require ai navigation here ***
public class (** Name of Script**): MonoBehaviour
{
	
	***UPDATE FUNCTION***
	{
		Call the FACE PLAYER FUNCTION when the CHASE States
		Call on the various coroutines here
	}
	
	***CLOSE MELEE ATTACK COROUTINE***
	{
		Set the Melee state here and call the attack
		Switch back to CHASE state.
	}
	
	***CHARGING ATTACK COROUTINE***
	{
		Use a WHILE Loop to Set up the Anticipation Animation and timing variables
		Use a WHILE Loop to travel to the player
	}
	
	*** JUMP and FIREBALL ATTACK COROUTINE***
	{
		Use a while loop to jump to the center with the Jump Duration and Jump Height variables
		Then use a FOR LOOP to fire the projectiles
	}
	
	***SPAWNING FIREBALL FUNCTION***
	{
		This is similar to the spread attack in the TWIN-STICK Assignment
	}
	
	***FACE PLAYER FUNCTION***
	{
		This is similar to the Enemy Hurt attack in the 3D Platformer Assignment
	}
}*/