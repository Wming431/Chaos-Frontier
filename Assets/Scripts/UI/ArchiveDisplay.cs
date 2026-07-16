using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArchiveDisplay : MonoBehaviour
{
    [SerializeField]
    private List<Transform> childs = new();
    [SerializeField]
    private List<float> stopPosition = new();
    [SerializeField]
    private Transform infoPanel;
    private float time;
    void Start()
    {
        
    }

    void Update()
    {
        time += Time.deltaTime;
        if (time < 0.5f)
        {
            InfoMovement();
        }
        if (time < 1f)
        {
            FlameMovement();
        }
    }
    private void FlameMovement()
    {
        for(int i = 0; i < childs.Count; i++)
        {
            if (childs[i].localPosition.y == stopPosition[i])
            {
                continue;
            }
            childs[i].position += new Vector3(0, 5000 * Time.deltaTime, 0);
            if (childs[i].localPosition.y > stopPosition[i])
            {
                childs[i].localPosition = new Vector3(0, stopPosition[i], 0);
            }
        }
    }
    private void InfoMovement()
    {
        float rotation = -30;
        float angle = rotation * Mathf.Deg2Rad;
        Vector2 direction = new(
            Mathf.Cos(angle), Mathf.Sin(angle)
        );
        Vector2 movement = 4000 * Time.deltaTime * direction;
        infoPanel.position += (Vector3)movement;
    }
}
