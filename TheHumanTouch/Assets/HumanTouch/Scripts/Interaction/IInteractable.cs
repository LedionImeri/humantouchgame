namespace HumanTouch
{
    public interface IInteractable
    {
        /// <summary>Prompt text such as "Use terminal". Empty means not interactable right now.</summary>
        string Prompt { get; }
        bool CanInteract { get; }
        void Interact();
    }
}
