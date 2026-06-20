using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : MovementBaseState
{
   public override void EnterState(MovementStateManager movement)
{
    movement.currentMoveSpeed = 0;

    movement.anim.SetBool("Walking", false);
    movement.anim.SetBool("Running", false);
    movement.anim.SetBool("Crouching", false);
}
  public override void UpdateState(MovementStateManager movement)
{  
    if(movement.dir.magnitude>0.1f)
    {
  if(Input.GetKey(KeyCode.LeftShift))movement.SwitchState(movement.Run);
  else movement.SwitchState(movement.Walk);
   }
   if(Input.GetKeyDown(KeyCode.C))movement.SwitchState(movement.Crouch);
}
}
