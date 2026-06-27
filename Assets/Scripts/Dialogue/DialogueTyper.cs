using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class DialogueTyper : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private int charsPerSecond = 20;

    private CancellationTokenSource typingCts;

    public bool IsTyping { get; private set; }

    private void OnDisable()
    {
        CancelTyping();
        IsTyping = false;
    }

    // Call this to start typing a new line into this box.
    public void Play(string line)
    {
        gameObject.SetActive(true);
        CancelTyping();
        typingCts = new CancellationTokenSource();
        PlayTextAsync(line, typingCts.Token).Forget();
    }

    // Snaps straight to the full line instead of typing it out character by character.
    public void SkipToEnd()
    {
        if (!IsTyping) return;
        CancelTyping();
        textComponent.ForceMeshUpdate();
        textComponent.maxVisibleCharacters = textComponent.textInfo.characterCount;
        IsTyping = false;
    }

    public void Clear()
    {
        CancelTyping();
        textComponent.SetText(string.Empty);
        IsTyping = false;
    }

    private void CancelTyping()
    {
        typingCts?.Cancel();
        typingCts?.Dispose();
        typingCts = null;

    }

    private async UniTaskVoid PlayTextAsync(string text, CancellationToken cancellationToken)
    {
        IsTyping = true;

        textComponent.SetText(text);
        textComponent.maxVisibleCharacters = 0;
        textComponent.ForceMeshUpdate(); // Ensures textInfo.characterCount is correct this frame, not stale/zero

        float delay = 1f / charsPerSecond;
        float currentTime = Time.time;

        await UniTask.Yield(cancellationToken);

        while (textComponent.maxVisibleCharacters < textComponent.textInfo.characterCount)
        {
            await UniTask.Yield(cancellationToken);

            float time = Time.time;
            while (time - currentTime >= delay &&
                   textComponent.maxVisibleCharacters < textComponent.textInfo.characterCount)
            {
                currentTime += delay;
                textComponent.maxVisibleCharacters++;
            }
        }

        textComponent.maxVisibleCharacters = textComponent.textInfo.characterCount;
        IsTyping = false;
    }
}