using ScriptsObject;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

public class StartControl : MonoBehaviour
{
    [SerializeField]
    private StringEventSO button;
    [SerializeField]
    private Transform buttons;
    [SerializeField]
    private Transform chaosRegion;
    private bool starting;
    private List<float> dir = new();
    private float time;
    [SerializeField]
    private GameObject archive;
    private string loadType;
    [SerializeField]
    private InitialSystem initialSystem;
    [SerializeField]
    private UnityEvent tip;

    private void OnEnable()
    {
        button.OnEventRaised += Button;
    }
    private void OnDisable()
    {
        button.OnEventRaised -= Button;
    }

    private void Button(string str)
    {
        if (starting) return;
        loadType = str;
        if (loadType == "exit")
        {
            Application.Quit();
            return;
        }
        if (loadType == "tutorial")
        {
            tip.Invoke();
            return;
        }
        if (loadType == "setting")
        {
            tip.Invoke();
            return;
        }
        if (loadType == "continue")
        {
            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Saves");
            string filePath2 = Path.Combine(basePath, "Setting");
            if (!File.Exists(filePath2)) return;
        }
        starting = true;
    }

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            dir.Add(Random.Range(0, 2) * 2 - 1);
        }

    }

    void Update()
    {
        if (starting)
        {
            MoveAlong();
            float a = time;
            time += Time.deltaTime;
            if (0.7f > time && time > 0.4f)
            {
                chaosRegion.position -= new Vector3(2000 * Time.deltaTime, 0, 0);
            }
            if (a < 1f && time >= 1f)
            {
                starting = false;
                Disappear();
            }
        }
    }
    private void MoveAlong()
    {
        for (int i = 0; i < 5; i++)
        {
            float rotation = buttons.GetChild(i).localEulerAngles.z;
            float angle = rotation * Mathf.Deg2Rad;
            Vector2 direction = new(
                Mathf.Cos(angle), Mathf.Sin(angle)
            );
            Vector2 movement = dir[i] * 5000 * Time.deltaTime * direction;
            buttons.GetChild(i).position += (Vector3)movement;
        }
    }
    private void Disappear()
    {
        Destroy(buttons.gameObject);
        if (loadType == "start") archive.SetActive(true);
        if (loadType == "continue")
        {
            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Saves");
            string filePath2 = Path.Combine(basePath, "Setting");
            if (!File.Exists(filePath2)) return;
            string json = File.ReadAllText(filePath2);
            initialSystem.LoadScene(int.Parse(json));
        }
    }
}
