namespace HumanTouch
{
    /// <summary>Single place that decides whether the player may move, look or interact.</summary>
    public static class InputGate
    {
        /// <summary>Number of open modal UIs (puzzles, documents, choices).</summary>
        public static int ModalCount;
        public static bool Cinematic;

        public static bool Playing => GameManager.Instance != null && GameManager.Instance.Mode == GameMode.Playing;
        public static bool DialogueBlocking => DialogueManager.Instance != null && DialogueManager.Instance.IsBlocking;

        public static bool MovementAllowed => Playing && ModalCount <= 0 && !Cinematic && !DialogueBlocking;
        public static bool LookAllowed => Playing && ModalCount <= 0 && !Cinematic;
        public static bool InteractAllowed => MovementAllowed;
        public static bool CursorFree =>
            ModalCount > 0 || (GameManager.Instance != null && (GameManager.Instance.Mode == GameMode.MainMenu || GameManager.Instance.Mode == GameMode.Paused));

        public static int LastModalCloseFrame = -10;

        public static void OpenModal() => ModalCount++;

        public static void CloseModal()
        {
            ModalCount = ModalCount > 0 ? ModalCount - 1 : 0;
            LastModalCloseFrame = UnityEngine.Time.frameCount;
        }

        /// <summary>True if a modal closed this frame (so its Escape press doesn't also open the pause menu).</summary>
        public static bool ModalJustClosed => UnityEngine.Time.frameCount - LastModalCloseFrame <= 1;

        public static void Reset() { ModalCount = 0; Cinematic = false; }
    }
}
