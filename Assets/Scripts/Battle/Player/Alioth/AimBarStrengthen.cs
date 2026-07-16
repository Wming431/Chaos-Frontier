using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class AimBarStrengthen : AimBar
    {
        [SerializeField] Renderer strengthenArrow;
        [SerializeField] Color strengthenColor;

        private void OnEnable()
        {
            strengthenArrow.material.SetColor("_Color", strengthenColor);
            strengthenArrow.material.SetFloat("_Progress", 0);
        }

        public void ChangeStrengthenAimBar(float percentage)
        {
            strengthenArrow.material.SetFloat("_Progress", percentage);
        }
    }
}
