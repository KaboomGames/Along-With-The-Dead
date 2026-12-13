using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // Remove this if you're using legacy Text instead of TextMeshPro

public class LoadingScreenManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("If it has a fade in/out blackscreen...Animation names FadeIn-FadeOut")]
    public Animator animator;

    [Tooltip("Slider used as the progress bar (min = 0, max = 1)")]
    public Slider progressSlider;

    [Tooltip("TextMeshPro text that shows percentage. Use legacy Text if not using TMP.")]
    public TextMeshProUGUI percentageText;

    [Tooltip("Optional: Additional status text (e.g. 'Loading assets...')")]
    public TextMeshProUGUI statusText;

    [Header("Loading Settings")]
    [Tooltip("Build index of the scene to load (set in Inspector or via script)")]
    public int sceneIndex = 1;

    [Tooltip("Minimum time in seconds the loading screen is visible (for polish)")]
    [Range(0f, 5f)]
    public float minimumLoadTime = 1.5f;

    [Tooltip("How smoothly the slider fills (higher = snappier)")]
    [Range(1f, 20f)]
    public float smoothSpeed = 5f;

    // -------------------------------------------------------
    // Internal state
    // -------------------------------------------------------
    private float _targetProgress = 0f;
    private float _displayedProgress = 0f;

    // Optional status messages shown at different load stages
    public string[] _statusMessages =
    {
        "Initializing...",
        "Loading assets...",
        "Building world...",
        "Almost there...",
        "Done!"
    };

    // -------------------------------------------------------
    // Singleton
    // -------------------------------------------------------
    public static LoadingScreenManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // persists between scenes so we can clean up after

        // Set slider range (0 to 1)
        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.interactable = false;
            progressSlider.value = 0f;
        }
    }

    // -------------------------------------------------------
    // Start — automatically kicks off the load
    // -------------------------------------------------------
    private void Start()
    {
        LoadScene();
    }

    // -------------------------------------------------------
    // Public API
    // -------------------------------------------------------

    /// <summary>
    /// Loads the scene set in the public newSceneIndex field.
    /// </summary>
    public void LoadScene()
    {
        StartCoroutine(LoadSceneAsync(sceneIndex));
    }

    /// <summary>
    /// Convenience overload — pass the index directly.
    ///     LoadingScreenManager.Instance.LoadScene(2);
    /// </summary>
    public void LoadScene(int index)
    {
        sceneIndex = index;
        StartCoroutine(LoadSceneAsync(index));
    }

    // -------------------------------------------------------
    // Core loading coroutine
    // -------------------------------------------------------
    private IEnumerator LoadSceneAsync(int index)
    {
        // --- 1. Show loading screen ---
        _displayedProgress = 0f;
        _targetProgress = 0f;
        UpdateUI(0f);

        yield return null; // Wait one frame so the panel renders

        animator.Play("FadeOut");
        yield return new WaitForSeconds(1f);

        // --- 2. Start async load (do NOT allow it to activate yet) ---
        AsyncOperation operation = SceneManager.LoadSceneAsync(index);
        operation.allowSceneActivation = false; // Hold at 90% until we're ready

        float elapsedTime = 0f;

        // --- 3. Update slider until load is complete ---
        while (!operation.isDone)
        {
            elapsedTime += Time.deltaTime;

            // Unity reports 0–0.9 while loading; 1.0 only after activation.
            // Remap 0–0.9 ? 0–1 so the slider reaches 100% visually.
            float rawProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Enforce minimum load time by slowing artificial progress
            float timeProgress = minimumLoadTime > 0
                ? Mathf.Clamp01(elapsedTime / minimumLoadTime)
                : 1f;

            _targetProgress = Mathf.Min(rawProgress, timeProgress);

            // Smooth the displayed value toward the target
            _displayedProgress = Mathf.MoveTowards(
                _displayedProgress,
                _targetProgress,
                Time.deltaTime * smoothSpeed
            );

            UpdateUI(_displayedProgress);

            // Once both the scene AND the minimum time are done ? activate
            if (operation.progress >= 0.9f && elapsedTime >= minimumLoadTime)
            {
                // Snap slider to 100%
                _displayedProgress = 1f;
                UpdateUI(1f);
                yield return new WaitForSeconds(0.2f); // tiny pause to show "100%"

                animator.Play("FadeIn");
                yield return new WaitForSeconds(1f);

                // Allow the new scene to activate
                operation.allowSceneActivation = true;

                // Wait one frame for the scene to fully load
                yield return null;

                // Destroy this entire GameObject (loading screen included) — gone for good
                Destroy(gameObject);
                yield break;
            }

            yield return null;
        }
    }

    // -------------------------------------------------------
    // UI helpers
    // -------------------------------------------------------
    private void UpdateUI(float progress)
    {
        // Slider value (0–1)
        if (progressSlider != null)
            progressSlider.value = progress;

        // Percentage label
        int percent = Mathf.RoundToInt(progress * 100f);
        if (percentageText != null)
            percentageText.text = percent + "%";

        // Optional status text
        if (statusText != null)
        {
            int msgIndex = Mathf.Clamp(
                Mathf.FloorToInt(progress * (_statusMessages.Length - 1)),
                0,
                _statusMessages.Length - 1
            );
            statusText.text = _statusMessages[msgIndex];
        }
    }
}