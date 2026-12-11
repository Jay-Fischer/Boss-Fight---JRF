using System.Collections;
using UnityEngine;
using UnityEngine.AI;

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
	[SerializeField] Transform model;
	Rigidbody rb;
	[SerializeField] Transform projectileSpawn;
	[SerializeField] Rigidbody projectilePrefab;
	[SerializeField] Animator anim;

	[Header("Movement")]
    float moveSpeed = 4;
    float turnSpeed = 180;

	[Header("Melee")]
	
	float meleeAttackDistance = 2;
    int meleeDamage = 10;
    float MeleeRecoveryTime = 1.2f;

	[Header("Charge")]
    [SerializeField] float timeUntilNextCharge;
    float chargeAttackDistance = 8;
	float windUpTime = 1f;
	float chargeDuration = 3;
	float chargeSpeed = 14;
	float chargeRecoveryTime = 2.5f;

	[Header("Jump and Fireball Barrage")]
    [SerializeField] float timeUntilJump;
	float jumpDuration = 4;
    float jumpHeight = 50;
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
    private static readonly int chasingHash = Animator.StringToHash("Chasing");

    private void Awake()
    {
		player = FindAnyObjectByType<PlayerController>().transform;
		damager = GetComponentInChildren<BossDamager>();
        agent = GetComponent<NavMeshAgent>();
		anim = GetComponentInChildren<Animator>();
		rb = GetComponent<Rigidbody>();

		damager.damage = meleeDamage;
		damager.enabled = false;
		agent.speed = moveSpeed;
		agent.angularSpeed = turnSpeed;
		agent.updateRotation = false;
		timeUntilJump = Time.time + barrageTime;
    }

    private void Update()
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        float dotProduct = Vector3.Dot(transform.forward, directionToPlayer);

        float distance = Vector3.Distance(player.transform.position, transform.position);

		if(distance <= meleeAttackDistance) inMeleeRange = true;
		else inMeleeRange = false;
		if(distance <= chargeAttackDistance) inChargeRange = true;
        
        switch (state){
			case bossStates.Chase:
                facePlayer();
                if (distance > 2){
					agent.speed = moveSpeed;
                    anim.SetFloat(speedHash, 1);
                    agent.SetDestination(player.position);
                }
				else{
					anim.SetFloat(speedHash, 0);
					agent.speed = 0;
				}

				if(dotProduct > 0.9f && inMeleeRange){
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
        if (timeUntilJump > 0)
        {
            timeUntilJump -= Time.deltaTime;
        }
        else if (state == bossStates.Chase)
        {
            Debug.Log("Attempting Jump");
            StartCoroutine(fireballJump());
        }
        if (timeUntilNextCharge > 0)
        {
            timeUntilNextCharge -= Time.deltaTime;
        }
        else if (timeUntilNextCharge <= 0 && inChargeRange == true && state == bossStates.Chase)
        {
            StartCoroutine(chargeAttack());
        }
    }

	IEnumerator closeAttack(){
		stopChasing();
        state = bossStates.Melee;
        yield return new WaitForSeconds(0.5f);
		anim.SetTrigger(meleeHash);
        yield return new WaitForSeconds(0.3f);
        damager.enabled = true;
        yield return new WaitForSeconds(0.4f);
		damager.enabled = false;
		StartCoroutine(recover(MeleeRecoveryTime));
	}

	IEnumerator chargeAttack(){
		stopChasing();
		state = bossStates.Charge;
		anim.SetTrigger(windUpHash);
		yield return new WaitForSeconds(windUpTime);
        Vector3 playerPosition = player.position;
        Vector3 chargeDirection = (playerPosition - transform.position).normalized;
		
		float distance = Vector3.Distance(
			new Vector3(playerPosition.x, 0, playerPosition.z),
			new Vector3(transform.position.x, 0, transform.position.z));
        float timer = chargeDuration;
        while (distance > 2 && timer > 0)
		{
			distance = Vector3.Distance(
				new Vector3(playerPosition.x, 0, playerPosition.z),
                new Vector3(transform.position.x, 0, transform.position.z));
            Debug.Log(distance);
            
			agent.Move(chargeDirection * chargeSpeed * Time.deltaTime);
			
			timer -= Time.deltaTime;
			yield return new WaitForSeconds(Time.deltaTime);
		}


        agent.isStopped = true;
        anim.SetTrigger(chargeHash);
        yield return new WaitForSeconds(0.2f);
        timeUntilNextCharge = chargeTime;
        damager.enabled = true;
        yield return new WaitForSeconds(0.4f);
        damager.enabled = false;
        StartCoroutine(recover(chargeRecoveryTime));
    }

	IEnumerator fireballJump(){
		stopChasing();
		anim.SetFloat(speedHash, 0);
        state = bossStates.Jump;
		yield return new WaitForSeconds(1);
		Vector3 targetPosition = arenaCenter.position;
        Vector3 startPosition = rb.position;
        float elapsedTime = 0f;

        while (elapsedTime < jumpDuration)
        {
            yield return new WaitForFixedUpdate();

            elapsedTime += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / jumpDuration);

            rb.MovePosition(Vector3.Lerp(startPosition, targetPosition, t));

			float secondT = Mathf.PingPong(t * 2, 1f);
			Vector3 modelJumpPos = new Vector3(0, jumpHeight, 0);
			model.localPosition = Vector3.Lerp(Vector3.zero, modelJumpPos, secondT);
        }
        rb.MovePosition(targetPosition);

		state = bossStates.Barrage;
		yield return new WaitForSeconds(barrageInterval * 2);
		for(int i = 0; i < numberOfBarrages; i ++){
            anim.SetTrigger(summonHash);
			yield return new WaitForSeconds(0.35f);
            spawnFireball();
            Debug.Log("Fireball!");
            yield return new WaitForSeconds(barrageInterval);
		}
		timeUntilJump = barrageTime;
		StartCoroutine(recover(barrageRecoveryTime));
    }

	IEnumerator recover(float recovery){
        Debug.Log("Recovering for " + recovery + " seconds");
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