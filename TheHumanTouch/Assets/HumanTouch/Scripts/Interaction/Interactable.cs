using System;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Generic interactable. The facility builder places these with an id; StoryDirector
    /// attaches behaviour at runtime through <see cref="PromptProvider"/>, <see cref="Condition"/>
    /// and <see cref="Interacted"/>.
    /// </summary>
    public class Interactable : RegisteredBehaviour<Interactable>, IInteractable
    {
        public string prompt = "Interact";
        public bool highlight = true;

        [NonSerialized] public Func<string> PromptProvider;
        [NonSerialized] public Func<bool> Condition;
        public event Action Interacted;

        public string Prompt => PromptProvider != null ? PromptProvider() : prompt;

        public bool CanInteract => isActiveAndEnabled && (Condition == null || Condition()) && !string.IsNullOrEmpty(Prompt);

        public void Interact() => Interacted?.Invoke();

        public void ClearHandlers()
        {
            Interacted = null;
            PromptProvider = null;
            Condition = null;
        }
    }
}
