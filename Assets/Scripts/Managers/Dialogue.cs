using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dialogue : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textComponent;
    [SerializeField] string[] lines;
    [SerializeField] private float textSpeed;

    private int index;
    private bool isTyping;

    [SerializeField] private InputActionReference next;

    private void Start()
    {
        InputManager.Instance.EnableUI();
        textComponent.text = string.Empty;
        StartDialogue();
    }

    private void Update()
    {
        // Check for skipping through dialogue
        if (next.action.WasPressedThisFrame())
        {
            // if line is already typed out, proceed to next
            if (!isTyping)
            {
                NextLine();
            }
            else // if line is still typing, finish it immediately
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
                isTyping = false;
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;

        // Type each character 1 by 1
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed * Time.deltaTime);
        }

        isTyping = false;
    }

    void NextLine()
    {
        // Begin typing the next line in lines array
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            // If no more lines, disable dialogue box
            gameObject.SetActive(false);
        }
    }
}
