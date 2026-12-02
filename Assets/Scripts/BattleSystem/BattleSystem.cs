using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

public enum BattleStates
{
    Start,
    PlayerAction,
    PlayerMove,
    EnemyMove,
    Busy
}

public class BattleSystem : MonoBehaviour
{
    [SerializeField] InputAction uiNavigationInput;
    [SerializeField] InputAction enter;
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleHud playerHud;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleHud enemyHud;
    [SerializeField] BattleDialogBox dialogBox;

    public event Action<bool> OnBattleOver;

    BattleStates state;
    int currentRow = 0;
    int currentCol = 0;
    int moveRow = 0;
    int moveCol = 0;
    bool isMoveNavigating = false;
    int currentMove;

    private void OnEnable()
    {
        uiNavigationInput.Enable();
        enter.Enable();
    }

    private void OnDisable()
    {
        uiNavigationInput.Disable();
        enter.Disable();
    }

    public void StartBattle()
    {
        StartCoroutine(SetupBattle());
    }

    public IEnumerator SetupBattle()
    {
        playerUnit.Setup(playerUnit.Pow);
        enemyUnit.Setup(enemyUnit.Pow);
        playerHud.SetData(playerUnit.Pow);
        enemyHud.SetData(enemyUnit.Pow);

        dialogBox.SetMoveNames(playerUnit.Pow.Moves);

        yield return dialogBox.TypeDialog($"A wild {enemyUnit.Pow.Base.Name} appeared!");

        PlayerAction();
    }

    void PlayerAction()
    {
        state = BattleStates.PlayerAction;
        dialogBox.EnableDialogText(true);
        dialogBox.EnableActionSelector(true);
        StartCoroutine(dialogBox.TypeDialog("Choose an action..."));

        currentRow = 0;
        currentCol = 0;
    }

    void PlayerMove()
    {
        state = BattleStates.PlayerMove;
        dialogBox.EnableActionSelector(false);
        dialogBox.EnableDialogText(false);
        dialogBox.EnableMoveSelector(true);

        moveRow = 0;
        moveCol = 0;
        currentMove = 0;
        isMoveNavigating = false;

        if (playerUnit.Pow.Moves.Count > 0)
        {
            dialogBox.UpdateMoveSelection(currentMove, playerUnit.Pow.Moves[currentMove]);
        }
    }

    IEnumerator PerformPlayerMove()
    {
        state = BattleStates.Busy;
        dialogBox.EnableDialogText(true);

        var move = playerUnit.Pow.Moves[currentMove];
        yield return dialogBox.TypeDialog($"{playerUnit.Pow.Base.Name} used {move.Base.Name}!");

        playerUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);

        enemyUnit.PlayHitAnimation();

        var damageDetails = enemyUnit.Pow.TakeDamage(move, playerUnit.Pow);
        yield return enemyHud.UpdateHP();
        yield return ShowDamageDetails(damageDetails);

        if (damageDetails.Fainted)
        {
            yield return dialogBox.TypeDialog($"{enemyUnit.Pow.Base.Name} Fainted...");
            enemyUnit.PlayFaintAnimation();

            yield return new WaitForSeconds(2f);
            OnBattleOver(true);
        }
        else
        {
            StartCoroutine(EnemyMove());
        }
    }

    IEnumerator EnemyMove()
    {
        state = BattleStates.EnemyMove;
        dialogBox.EnableDialogText(true);

        var move = enemyUnit.Pow.GetRandomMove();
        yield return dialogBox.TypeDialog($"{enemyUnit.Pow.Base.Name} used {move.Base.Name}!");

        enemyUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);

        playerUnit.PlayHitAnimation();

        var damageDetails = playerUnit.Pow.TakeDamage(move, enemyUnit.Pow);
        yield return playerHud.UpdateHP();
        yield return ShowDamageDetails(damageDetails);

        if (damageDetails.Fainted)
        {
            yield return dialogBox.TypeDialog($"{playerUnit.Pow.Base.Name} Fainted...");
            playerUnit.PlayFaintAnimation();

            yield return new WaitForSeconds(2f);
            OnBattleOver(false);
        }
        else
        {
            PlayerAction();
        }
    }

    IEnumerator ShowDamageDetails(DamageDetails damageDetails)
    {
        dialogBox.EnableDialogText(true);

        if (damageDetails.Critical > 1f)
        {
            yield return dialogBox.TypeDialog("A critical hit!");
        }

        if (Mathf.Approximately(damageDetails.TypeEffectiveness, 0f))
        {
            yield return dialogBox.TypeDialog("It had no effect...");
        }
        else if (damageDetails.TypeEffectiveness > 1f)
        {
            yield return dialogBox.TypeDialog("It's super effective!");
        }
        else if (damageDetails.TypeEffectiveness < 1f)
        {
            yield return dialogBox.TypeDialog("It's not very effective...");
        }
    }

    public void HandleUpdate()
    {
        if (state == BattleStates.PlayerAction)
        {
            HandleActionSelection();
        }
        else if (state == BattleStates.PlayerMove)
        {
            HandleMoveSelection();
        }
    }

    void HandleActionSelection()
    {
        Vector2 input = uiNavigationInput.ReadValue<Vector2>();

        if (input.y > 0.5f)
        {
            currentRow = Mathf.Max(0, currentRow - 1);
        }
        else if (input.y < -0.5f)
        {
            currentRow = Mathf.Min(1, currentRow + 1);
        }

        if (input.x < -0.5f)
        {
            currentCol = Mathf.Max(0, currentCol - 1);
        }
        else if (input.x > 0.5f)
        {
            currentCol = Mathf.Min(1, currentCol + 1);
        }
        int currentAction = (currentRow * 2) + currentCol;

        dialogBox.UpdateActionSelection(currentAction);

        if (enter.triggered)
        {
            dialogBox.EnableActionSelector(false);

            if (currentAction == 0)
            {
                PlayerMove();
            }
            else if (currentAction == 1)
            {
                //Item
                Debug.Log("Item");
                PlayerAction();
            }
            else if (currentAction == 2)
            {
                //Swap
                Debug.Log("Swap");
                PlayerAction();
            }
            else
            {
                //Run
                Debug.Log("Run");
                PlayerAction();
            }
        }
    }

    void HandleMoveSelection()
    {
        Vector2 input = uiNavigationInput.ReadValue<Vector2>();

        if (!isMoveNavigating)
        {
            bool moved = false;

            if (input.y > 0.5f)
            {
                moveRow = Mathf.Max(0, moveRow - 1);
                moved = true;
            }
            else if (input.y < -0.5f)
            {
                moveRow = Mathf.Min(1, moveRow + 1);
                moved = true;
            }

            if (input.x < -0.5f)
            {
                moveCol = Mathf.Max(0, moveCol - 1);
                moved = true;
            }
            else if (input.x > 0.5f)
            {
                moveCol = Mathf.Min(1, moveCol + 1);
                moved = true;
            }

            if (moved)
            {
                int calculatedMove = (moveRow * 2) + moveCol;

                currentMove = Mathf.Clamp(calculatedMove, 0, playerUnit.Pow.Moves.Count - 1);

                moveCol = currentMove % 2;
                moveRow = currentMove / 2;

                isMoveNavigating = true;
            }
        }
        else if (input.sqrMagnitude < 0.04f)
        {
            isMoveNavigating = false;
        }

        dialogBox.UpdateMoveSelection(currentMove, playerUnit.Pow.Moves[currentMove]);

        if (enter.triggered)
        {
            dialogBox.EnableMoveSelector(false);
            dialogBox.EnableDialogText(true);
            StartCoroutine(PerformPlayerMove());
        }
    }
}