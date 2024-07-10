using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController12 : MonoBehaviour
{
    Animator animator;
    public float y = 0;
    public float x = 0;
    public float speed = 1.5f;

    public float attackDelay = 1;
    public int currentAttackState = 0;

    public float attackCooldown = 1;
    public float attackTime = 0;
    public float attackResetTime = 1.5f;
    public bool countAttackTime = false;
    public bool canAttack = true;
    public bool canMove = true;

    public GameObject tail;

    private CharacterController characterController;


    void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        tail.SetActive(false);
        canAttack = true;
        canMove = true;
    }

    void Update()
    {

        Controller();
        MovementAnimation();
        SwordAttack();
        if(canMove == false)
        {
            speed = 0;
        }
        else
        {
            speed = 1.5f;
        }

    }

    void Controller()
    {
        Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        characterController.Move(move * Time.deltaTime * speed);
    }

    void SwordAttack()
    {
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            countAttackTime = true;
            currentAttackState += 1;
            animator.SetInteger("swordAttackState", currentAttackState);
            canAttack = false;
            attackTime = 0;
            canMove = false;
        }

        if (countAttackTime == true)
        {
            attackTime += 1 * Time.deltaTime;
        }
        if (attackTime >= attackCooldown)
        {
            canAttack = true;
        }
        if (attackTime >= attackResetTime)
        {
            countAttackTime = false;
            attackTime = 0;
            currentAttackState = 0;
            animator.SetInteger("swordAttackState", currentAttackState);
            canMove = true;
        }

        if (currentAttackState > 4)
        {
            currentAttackState = 0;
            animator.SetInteger("swordAttackState", currentAttackState);

        }
    }

    void EnableTail()
    {
        tail.SetActive(true);
    }

    void DisableTail() 
    { 
        tail.SetActive(false);
    }

    void MovementAnimation()
    {
        if (canMove)
        {
            if (Input.GetKey(KeyCode.W))
            {
                y += speed * Time.deltaTime;
                animator.SetFloat("y", y);
            }
            else
            {
                if (y >= 0)
                {
                    y -= speed * Time.deltaTime;
                }
                animator.SetFloat("y", y);
            }

            if (Input.GetKey(KeyCode.D))
            {
                x += speed * Time.deltaTime;
                animator.SetFloat("x", x);
            }
            else
            {
                if (x >= 0)
                {
                    x -= speed * Time.deltaTime;
                }

                animator.SetFloat("x", x);
            }

            if (Input.GetKey(KeyCode.S))
            {
                y -= speed * Time.deltaTime;
                animator.SetFloat("y", y);
            }
            else
            {
                if (y < -0)
                {
                    y += speed * Time.deltaTime;

                }
                animator.SetFloat("y", y);
            }

            if (Input.GetKey(KeyCode.A))
            {
                x -= speed * Time.deltaTime;
                animator.SetFloat("x", x);
            }
            else
            {
                if (x <= 0)
                {
                    x += speed * Time.deltaTime;
                }
                animator.SetFloat("x", x);
            }
        }

        if (x >= 1)
        {
            x = 1;
        }
        if (y >= 1)
        {
            y = 1;
        }
        if (x <= -1)
        {
            x = -1;
        }
        if (y <= -1)
        {
            y = -1;
        }
    }
}
