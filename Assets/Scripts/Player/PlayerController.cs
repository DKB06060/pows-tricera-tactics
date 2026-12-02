using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] InputAction moveAction;
    [SerializeField] LayerMask solidLayer;
    [SerializeField] LayerMask encounterLayer;

    public event Action OnEncountered;

    bool isMoving;
    Vector2 input;
    Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    public void HandleUpdate()
    {
        if (!isMoving)
        {
            input = moveAction.ReadValue<Vector2>();

            if (input != Vector2.zero)
            {
                if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                {
                    input = new Vector2(Mathf.Sign(input.x), 0);
                }
                else
                {
                    input = new Vector2(0, Mathf.Sign(input.y));
                }

                animator.SetFloat("MoveX", input.x);
                animator.SetFloat("MoveY", input.y);

                var targetPos = transform.position;
                targetPos.x += input.x;
                targetPos.y += input.y;

                if (IsWalkable(targetPos))
                {
                    StartCoroutine(Move(targetPos));
                }
            }
        }

        animator.SetBool("IsMoving", isMoving);
    }

    IEnumerator Move(Vector3 targetPos)
    {
        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = targetPos;
        isMoving = false;

        CheckForEncounters();
    }

    bool IsWalkable(Vector3 targetPos)
    {
        if (Physics2D.OverlapCircle(targetPos, 0.5f, solidLayer) != null)
        {
            return false;
        }
        return true;
    }

    void CheckForEncounters()
    {
        if (Physics2D.OverlapCircle(transform.position, 0.5f, encounterLayer) != null)
        {
            if (UnityEngine.Random.Range(1, 101) <= 10)
            {
                animator.SetBool("IsMoving", false);
                OnEncountered();
            }
        }
    }
}