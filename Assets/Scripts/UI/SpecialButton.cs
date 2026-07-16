using UnityEngine;
using UnityEngine.UI;

public class SpecialButton : MonoBehaviour
{
    void Start()
    {
        Image image = GetComponent<Image>();
        image.alphaHitTestMinimumThreshold = 0.1f;
    }
}
