using UnityEngine;

namespace Battle
{
    public class AimBar : MonoBehaviour
    {
        [SerializeField] Renderer arrow;
        [SerializeField] Color fullColor;
        [SerializeField] Color emptyColor;

        private void OnEnable()
        {
            arrow.material.SetColor("_Color", emptyColor);
        }

        public void ChangeAimBar(float percentage)
        {
            arrow.material.SetFloat("_Progress", percentage);
            Color currentColor = Color.Lerp(emptyColor, fullColor, percentage);
            arrow.material.SetColor("_Color", currentColor);
        }
    }

}
