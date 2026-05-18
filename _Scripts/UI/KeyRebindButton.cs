using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyRebindButton : MonoBehaviour
{
    [Header("UI Refs")]
    public Button button;
    public TMP_Text actionLabel;
    public TMP_Text keyLabel;

    private string actionName;
    private KeyCode currentKey;
    private Action<KeyCode> onRebound;
    private bool waitingForKey = false;
    private float ignoreInputUntil = 0f;

    public void Initialize(string action, KeyCode initialKey, Action<KeyCode> callback)
    {
        actionName = action;
        currentKey = initialKey;
        onRebound = callback;

        if (actionLabel) actionLabel.text = action;
        if (keyLabel)    keyLabel.text    = currentKey.ToString();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(BeginRebind);
    }

    void BeginRebind()
    {
        waitingForKey = true;
        ignoreInputUntil = Time.unscaledTime + 0.15f;
        if (keyLabel) keyLabel.text = "Press a key...";
    }

    void Update()
    {
        if (!waitingForKey) return;
        if (Time.unscaledTime < ignoreInputUntil) return;

        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            waitingForKey = false;
            if (keyLabel) keyLabel.text = currentKey.ToString();
            return;
        }

        
        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            
            if ((int)key >= (int)KeyCode.Mouse0 && (int)key <= (int)KeyCode.Mouse6) continue;
            if (key == KeyCode.None) continue;

            if (Input.GetKeyDown(key))
            {
                currentKey = key;
                waitingForKey = false;
                if (keyLabel) keyLabel.text = currentKey.ToString();
                onRebound?.Invoke(currentKey);
                return;
            }
        }
    }
}