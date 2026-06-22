using System;

// Shared contract for anything that can present a set of dialogue choices
// and report back which one was picked. Lets ConversationManager swap between
// presentation styles (flat list, carousel, etc.) without caring which.
public interface IChoicePresenter
{
    void Show(DialogueChoice[] choices, Action<int> onPicked);
    void Hide();
}