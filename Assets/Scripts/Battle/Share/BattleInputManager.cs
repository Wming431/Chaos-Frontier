using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class BattleInputManager : InputManager
    {
        private void OnEnable()
        {
            Enable();
            input.Player.Enable();
        }
        private void OnDisable()
        {
            Disable();
            input.Building.Disable();
        }

    }
}