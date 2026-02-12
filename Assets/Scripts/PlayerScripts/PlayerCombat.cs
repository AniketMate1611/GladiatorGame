using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    Animator animator;
    [SerializeField] Weapon weapon;
    [SerializeField] Slider hpslider;
    [SerializeField] ParticleSystem hitPS;
    AudioSource playerAS;

    //Bools
    public bool isDead { get; private set; } =false;

    [Header("Combat Settings")]
    public int playerHP;
    public float attackCooldown =0.2f;
    public float comboCooldown = 0.4f;
    int comboCounter;
    public List<AttackSO> attacks;
    float lastClickedTime;
    float lastComboEnd;
   

    void Start()
    {
        animator = GetComponent<Animator>();
        hpslider.maxValue = playerHP;
        hpslider.value = playerHP;
        playerAS = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonUp("Cancel") && !GameManager.Instance.isGamePaused)
        {
            GameManager.Instance.PauseGame();
        }
        else if(Input.GetButtonUp("Cancel") || Input.GetButtonUp("Back") && GameManager.Instance.isGamePaused)
        {
            GameManager.Instance.ResumeGame();
        }
        if (Input.GetButtonDown("Fire1"))
        {
            Attack();
            Debug.Log("Fire1 Pressed");
        }
        EndAttack();
    }

    void Attack()
    {
        if(Time.time - lastComboEnd>comboCooldown &&  comboCounter <=attacks.Count)
        {

            if (Time.time - lastClickedTime >= attackCooldown)
            {
                animator.runtimeAnimatorController = attacks[comboCounter].animatorOV;
                playerAS.Play();
                animator.Play("Attack", 0, 0);
                weapon.damage = attacks[comboCounter].damage;

                //Add Effects or Knockbacks here

                comboCounter++;
                lastClickedTime = Time.time;
                CancelInvoke("EndCombo");
                if (comboCounter >= attacks.Count)
                {
                    comboCounter = 0;
                }

            }
        }
    }
    void EndAttack()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f && animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
        {
            Invoke("EndCombo", 1);
        }
    }

    void EndCombo()
    {
        comboCounter = 0;
        lastComboEnd = Time.time;
    }
    public void EnableWeapon()
    {
        
        weapon.EnableWeapon();
    }
    public void DisableWeapon()
    {
        
        weapon.DisableWeapon();
    }
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        playerHP -= damage;
        playerHP = (int)Mathf.Clamp(playerHP, 0, hpslider.maxValue);

        hpslider.value = playerHP;
        hitPS.Play();
        animator.CrossFade("GetHit", 0.1f);

        CheckDeath();
        hitPS.Stop();
    }

    void CheckDeath()
    {
        if (playerHP <= 0)
        {
            playerHP =0;
            hpslider.value =playerHP;
            isDead = true;
            animator.Play("Death", 0, 0.1f);
            Debug.Log("Enemy Dead");
            //Destroy(gameObject, 1.5f);
            
            StartCoroutine(DisableObjectAfterDelay(gameObject, 1.5f));
        }
    }

  
    IEnumerator DisableObjectAfterDelay(GameObject obj,float delay)
    {
        GameManager.Instance.GameOver();
        yield return null;
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }
}
