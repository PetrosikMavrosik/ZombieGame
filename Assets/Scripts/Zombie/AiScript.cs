using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using DG.Tweening;


public class AiScript : MonoBehaviour
{
    [Header("Статистика зомби")]
    public ZombieHealth zombieHealth;
    public float movementspeed = 3.5f;
    public float crawlingSpeed;
    public float attackCooldown = 2f;
    private float nextAttackTime;
    public Collider AttackTrigger;
    private bool isCrawling;
    public bool IsCrawling => isCrawling;

    [Header("Преследлование игрока")]
    private NavMeshAgent agent;

    private Transform player;
    private PlayerHealth playerHealth;


    public Animator animator;

    

    private bool playerInRange;

    [Header("Поворот к игроку")]
    public float rotationSpeed = 720f;

    [Header("Твин атаки")]
    public Transform[] attackArm;
    public Vector3 attackPunchRotation = new Vector3(-40f, 0f, 0f);
    public float attackTweenDuration = 0.25f;

    public Transform head;
    public Vector3 headBitePunchRotation = new Vector3(20f, 0f, 0f);
    public float headTweenDuration = 0.2f;

    [Header("Момент нанесения урона")]
    public float attackHitDelay = 0.1f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
        agent = GetComponent<NavMeshAgent>();
        agent.speed = movementspeed;
        crawlingSpeed = movementspeed / 1.5f;
    }


    void Update()
    {
        if (player != null)
        {
            if (zombieHealth.isDead)
            {
                StopFollowingPlayer();
                return;
            }

            if (playerInRange)
            {
                // Вплотную к игроку — отдаём поворот в ручное
                // управление, чтобы зомби мог довернуться лицом,
                // даже если сам не двигается (agent тут бездействует).
                agent.updateRotation = false;
                RotateTowardsPlayer();

                if (Time.time >= nextAttackTime)
                {
                    StartCoroutine(AttackPlayer());
                    nextAttackTime = Time.time + attackCooldown;
                }
                return;
            }

            // Далеко от игрока — возвращаем поворот агенту, он сам
            // развернёт зомби вдоль пути, в том числе при обходе
            // препятствий, без "бокового" скольжения.
            agent.updateRotation = true;
            FollowPlayer();
        }
    }

    public void SetPlayerInRange(bool value)
    {
        playerInRange = value;
    }

    public void FollowPlayer()
    {
        animator.SetBool("Running", true);
        agent.SetDestination(player.position);
    }

    public void StopFollowingPlayer()
    {
        agent.enabled = false;
    }

    private void RotateTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    public IEnumerator AttackPlayer()
    {
        PlayAttackTween();
        yield return new WaitForSeconds(attackHitDelay);
        playerHealth.ApplyDamagePlayer(20f);
    }

    private void PlayAttackTween()
    {
        if (attackArm != null)
        {
            foreach (Transform arm in attackArm)
            {
                if (arm == null)
                {
                    continue;
                }

                arm.DOKill();
                arm.DOPunchRotation(attackPunchRotation, attackTweenDuration, vibrato: 1, elasticity: 0f);
            }
        }

        if (head != null)
        {
            head.DOKill();
            head.DOPunchRotation(headBitePunchRotation, headTweenDuration, vibrato: 1, elasticity: 0f);
        }
    }
    

    public void SetCrawling()
    {
    if (isCrawling)
    {
        return;
    }

    isCrawling = true;
    agent.speed = crawlingSpeed;
    animator.SetBool("Crawling", true);
    }
}