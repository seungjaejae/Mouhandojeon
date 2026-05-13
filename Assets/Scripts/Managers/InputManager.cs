using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{

   private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        EventHub.Instance.RaiseEvent(new InGameStructs.MoveInputEvent(h));

        if (Input.GetKeyDown(KeyCode.Space))
        {
            EventHub.Instance.RaiseEvent(new InGameStructs.JumpInputEvent());
        }

        if(Input.GetKeyDown(KeyCode.LeftControl))
        {
            EventHub.Instance.RaiseEvent(new InGameStructs.AttackInputEvent());
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            EventHub.Instance.RaiseEvent(new InGameStructs.ESCPushedEvent());
        }
    }
}
