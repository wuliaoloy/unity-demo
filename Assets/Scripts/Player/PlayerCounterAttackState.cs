using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{
    private bool canCreateClonne;
    public PlayerCounterAttackState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        canCreateClonne = true;
        StateTimer = player.counterAttackDuration;
        player.anim.SetBool("SuccessfulCounterAttack", false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        player.SetZeroVelocity();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                if (hit.GetComponent<Enemy>().CanBeStunned())
                {
                    StateTimer = 10;
                    player.anim.SetBool("SuccessfulCounterAttack", true);
                    player.skill.parry.UseSkill();
                    if (canCreateClonne)
                    {
                        canCreateClonne = false;
                        player.skill.parry.MakeMirageOnParry(hit.transform);
                    }

                }
            }
        }
        if (StateTimer < 0 || triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }
}
