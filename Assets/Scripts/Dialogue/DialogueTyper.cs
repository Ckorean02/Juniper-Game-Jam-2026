using System;
using System.Collections;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueTyper : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textComponent;
    [SerializeField] private float textSpeed;

    private string currentFullText;

    public bool IsTyping { get; private set; }


    private void OnDisable()
    {
        StopAllCoroutines();
        IsTyping = false;
    }


    
    // Call this to start typing a new line
    public void Play(string line)
    {
        gameObject.SetActive(true);
        currentFullText = line;
        textComponent.text = string.Empty;
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    // Types out rest of line immediately
    public void SkipToEnd()
    {
        if (!IsTyping) return;
        StopAllCoroutines();
        textComponent.text = currentFullText;
        IsTyping = false;
    }

    public void Clear()
    {
        StopAllCoroutines();
        textComponent.text = string.Empty;
        IsTyping = false;
    }

    IEnumerator TypeLine()
    {
        IsTyping = true;

        // Type each character 1 by 1
        foreach (char c in currentFullText)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        IsTyping = false;
    }
}
