using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyAI : MonoBehaviour
{

    //Booleans
    bool isDead;
    bool isHit;
    bool isAttacking;

    //Event Action
    public System.Action OnEnemyDeath;


    [Header("References")]
    [SerializeField]BoxCollider enemyWeapon;
    [SerializeField] ParticleSystem hitPS;

    [Header("Combat")]
    public int enemyHP;
    [SerializeField] float attackCD = 3f;
    [SerializeField] float attackRange = 1f;
    [SerializeField] float aggroRange = 4f;
    [SerializeField] Slider enemyHpSlider;
    

    // Components
    AudioSource enemyAS;
    PlayerCombat player;
    NavMeshAgent agent;
    Animator animator;

    //Time Count
    float timePassed;

    private void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        enemyAS = GetComponent<AudioSource>();
        enemyAS.enabled = false;
        enemyHpSlider.maxValue = enemyHP;
        enemyHpSlider.value = enemyHP;
       

    }
    private void Update()
    {
        if (isDead || isHit) return;
        if (player.isDead) return;


        float distance = Vector3.Distance(player.transform.position, transform.position);

        animator.SetFloat("Speed", agent.velocity.magnitude / agent.speed);

        
        if (distance <= aggroRange)
        {
            agent.SetDestination(player.transform.position);
        }

       
        if (distance <= attackRange && !isAttacking)
        {
            agent.isStopped = true;
            agent.ResetPath(); 

            timePassed += Time.deltaTime;

            if (timePassed >= attackCD)
            {
                Attack();
                timePassed = 0f;
            }
        }
        else if (distance > attackRange)
        {
            timePassed = 0f;
            agent.isStopped = false;
        }

    }
    void Attack()
    {
        if (isAttacking) return;

        isAttacking = true;
        agent.isStopped = true;

        animator.CrossFade("Attack", 0.1f);
    }
    public void EndAttack()
    {
        isAttacking = false;
        agent.isStopped = false;
    }


    public void TakeDamage(int damage)
    {
        if (isDead) return;

        enemyHP -= damage;
        enemyHP = (int)Mathf.Clamp(enemyHP, 0, enemyHpSlider.maxValue);

        enemyHpSlider.value = enemyHP;

        isHit = true;
        timePassed = 0f; 

        agent.isStopped = true;
        enemyWeapon.enabled = false;
        hitPS.Play();
        animator.CrossFade("GetHit", 0.1f);

        CheckDeath();
        hitPS.Stop();
    }

    void CheckDeath()
    {
        if (enemyHP <= 0)
        {
            enemyHP = 0;
            enemyHpSlider.value = enemyHP;
            isDead = true;
            enemyAS.enabled = true;
            animator.Play("Death", 0, 0.1f);
            agent.acceleration = 0f;
            agent.updateRotation = false;
            OnEnemyDeath?.Invoke();
            Debug.Log("Enemy Dead");
            Destroy(gameObject,1.5f);
        }
       
    }
    public void EndHit()
    {
        if (isDead) return;

        isHit = false;
        agent.isStopped = false;
    }

    public void EnableEnemyWeapon()
    {
        enemyWeapon.enabled = true;
    }
    public void DisableEnemyWeapon()
    {
        enemyWeapon.enabled = false;
    }
}
