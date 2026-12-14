using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HumanTouch
{
    public enum GameMode { MainMenu, Playing, Paused, Ending }

    /// <summary>
    /// Boots every runtime system, owns the game mode (menu / playing / paused / ending),
    /// cursor state, and scene restarts.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public enum StartRequest { None, NewGame, Continue }

        public static GameManager Instance { get; private set; }
        /// <summary>Survives scene reloads: what to do once the reloaded scene starts.</summary>
        public static StartRequest Pending = StartRequest.None;

        public GameMode Mode { get; private set; } = GameMode.MainMenu;

        private Camera menuCamera;
        private Transform uiRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            InputGate.Reset();
            GameSettings.Load();

            AudioManager.Ensure();
            PostFX.Ensure();

            uiRoot = new GameObject("HT_UI").transform;
            UIFactory.EnsureEventSystem();
            HUD.Ensure(uiRoot);
            DialogueManager.Ensure(uiRoot);
            MenuUI.Ensure(uiRoot);

            // Make sure a facility exists (the editor builder normally saves it into the scene).
            if (FindAnyObjectByType<PlayerController>() == null)
                FacilityBuilder.Build(null);

            if (FindAnyObjectByType<StoryDirector>() == null)
                new GameObject("HT_StoryDirector").AddComponent<StoryDirector>();
            if (FindAnyObjectByType<EndingManager>() == null)
                new GameObject("HT_EndingManager").AddComponent<EndingManager>();

            ApplyAtmosphere();
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        /// <summary>Global fog/ambient for the underground facility.</summary>
        public static void ApplyAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.035f, 0.04f, 0.045f);
            RenderSettings.fogDensity = 0.032f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.075f, 0.08f, 0.09f);
            RenderSettings.skybox = null;
        }

        private void Start()
        {
            var mc = GameObject.Find("HT_MenuCamera");
            if (mc != null) menuCamera = mc.GetComponent<Camera>();

            var player = PlayerController.Instance;
            if (player != null) PostFX.SetupCamera(player.Cam);
            if (menuCamera != null) PostFX.SetupCamera(menuCamera);

            GameSettings.ApplyRuntime();

            var req = Pending;
            Pending = StartRequest.None;
            if (req == StartRequest.NewGame) StartNewGame();
            else if (req == StartRequest.Continue && SaveSystem.HasSave) ContinueGame();
            else EnterMainMenu();
        }

        // ---------------- Modes ----------------

        private void SetCameras(bool menu)
        {
            var player = PlayerController.Instance;
            if (menuCamera != null)
            {
                menuCamera.enabled = menu;
                var ml = menuCamera.GetComponent<AudioListener>();
                if (ml != null) ml.enabled = menu;
            }
            if (player != null && player.Cam != null)
            {
                bool usePlayer = !menu || menuCamera == null;
                player.Cam.enabled = usePlayer;
                var pl = player.Cam.GetComponent<AudioListener>();
                if (pl != null) pl.enabled = usePlayer;
            }
        }

        public void EnterMainMenu()
        {
            Mode = GameMode.MainMenu;
            Time.timeScale = 1f;
            SetCameras(true);
            HUD.Instance?.SetGameplayVisible(false);
            HUD.Instance?.SetFade(0f);
            MenuUI.Instance?.ShowMain();
            AudioManager.Instance?.PlayMusic(ProceduralAudio.Drone, 0.45f, 2f);
        }

        public void StartNewGame()
        {
            GameState.Reset();
            BeginPlay();
            StoryDirector.Instance?.BeginNewGame();
        }

        public void ContinueGame()
        {
            if (!SaveSystem.Load()) { StartNewGame(); return; }
            BeginPlay();
            StoryDirector.Instance?.BeginFromSave();
        }

        private void BeginPlay()
        {
            MenuUI.Instance?.HideAll();
            SetCameras(false);
            worldDirty = true;
            Mode = GameMode.Playing;
            Time.timeScale = 1f;
            HUD.Instance?.SetGameplayVisible(true);
            AudioManager.Instance?.StopMusic(3f);
        }

        /// <summary>Called by menu buttons: new game reloads the scene so the world starts pristine.</summary>
        public void RequestNewGame()
        {
            if (Mode == GameMode.MainMenu && !worldDirty) { StartNewGame(); return; }
            Reload(StartRequest.NewGame);
        }

        public void RequestContinue()
        {
            if (Mode == GameMode.MainMenu && !worldDirty) { ContinueGame(); return; }
            Reload(StartRequest.Continue);
        }

        public void RequestRestart()
        {
            Reload(SaveSystem.HasSave ? StartRequest.Continue : StartRequest.NewGame);
        }

        public void RequestMainMenu() => Reload(StartRequest.None);

        private bool worldDirty;
        public void MarkWorldDirty() => worldDirty = true;

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Reload(StartRequest req)
        {
            Pending = req;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0) SceneManager.LoadScene(scene.buildIndex);
            else
            {
#if UNITY_EDITOR
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
                SceneManager.LoadScene(0);
#endif
            }
        }

        public void Pause()
        {
            if (Mode != GameMode.Playing) return;
            Mode = GameMode.Paused;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            MenuUI.Instance?.ShowPause();
        }

        public void Resume()
        {
            if (Mode != GameMode.Paused) return;
            Mode = GameMode.Playing;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            MenuUI.Instance?.HideAll();
        }

        public void EnterEnding()
        {
            Mode = GameMode.Ending;
            HUD.Instance?.SetGameplayVisible(false);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame && !InputGate.ModalJustClosed)
            {
                if (Mode == GameMode.Playing && InputGate.ModalCount == 0) Pause();
                else if (Mode == GameMode.Paused)
                {
                    if (MenuUI.Instance != null && MenuUI.Instance.InSubPanel) MenuUI.Instance.ShowPause();
                    else Resume();
                }
                else if (Mode == GameMode.MainMenu && MenuUI.Instance != null && MenuUI.Instance.InSubPanel)
                    MenuUI.Instance.ShowMain();
            }

            bool free = InputGate.CursorFree;
            var want = free ? CursorLockMode.None : CursorLockMode.Locked;
            if (Cursor.lockState != want) Cursor.lockState = want;
            if (Cursor.visible != free) Cursor.visible = free;
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!focus && Mode == GameMode.Playing && InputGate.ModalCount == 0 && !InputGate.Cinematic)
            {
#if !UNITY_EDITOR
                Pause();
#endif
            }
        }

        /// <summary>Helper so non-MonoBehaviours can run coroutines.</summary>
        public static Coroutine Run(IEnumerator routine) => Instance != null ? Instance.StartCoroutine(routine) : null;
    }
}
