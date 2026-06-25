using UnityEngine;

public class FadeAnimationRelay : MonoBehaviour
{
    public void OnFadeOutComplete()
    {
        TransitionManager.Instance.OnFadeOutComplete();
    }

    public void OnFadeInComplete()
    {
        TransitionManager.Instance.OnFadeInComplete();
    }
}