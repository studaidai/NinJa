using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace RubyAdventure.Credits
{
    [DisallowMultipleComponent]
    public class CreditsScroller : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;
        [SerializeField] private TextMeshProUGUI contentText;
        [SerializeField] private CreditsData credits;

        [Header("Scrolling")]
        [SerializeField, Min(0f)] private float scrollSpeed = 120f;
        [SerializeField, Min(0f)] private float startGap = 40f;
        [SerializeField, Min(0f)] private float endGap = 40f;
        [SerializeField, Min(0f)] private float horizontalPadding = 80f;
        [SerializeField] private bool loop;
        [SerializeField] private bool playOnEnable = true;

        [Header("Completion")]
        [SerializeField] private UnityEvent onFinished = new UnityEvent();
        [SerializeField] private bool loadSceneOnFinish;
        [SerializeField] private string nextSceneName = "Menu";
        [SerializeField, Min(0f)] private float loadSceneDelay = 0.5f;

        [Header("Input")]
        [SerializeField] private bool returnToMenuOnEscape = true;
        [SerializeField] private string menuSceneName = "Menu";

        private bool initialized;
        private bool isPlaying;
        private bool finished;
        private bool isLeaving;
        private float progress;
        private float contentHeight;

        public bool IsPlaying => isPlaying;
        public bool HasFinished => finished;
        public float Progress => progress;

        private void Start()
        {
            if (!Initialize()) return;

            if (playOnEnable) Restart();
            else ApplyScrollPosition();
        }

        private void Update()
        {
            if (!returnToMenuOnEscape || isLeaving) return;
            if (Input.GetKeyDown(KeyCode.Escape)) ReturnToMenu();
        }

        private void LateUpdate()
        {
            if (!initialized || !isPlaying) return;

            float distance = GetTravelDistance();
            if (distance <= 0f || scrollSpeed <= 0f) return;

            progress += scrollSpeed * Time.unscaledDeltaTime / distance;

            if (progress < 1f)
            {
                ApplyScrollPosition();
                return;
            }

            if (loop)
            {
                progress = Mathf.Repeat(progress, 1f);
                ApplyScrollPosition();
                return;
            }

            Complete();
        }

        public void Play()
        {
            if (!initialized && !Initialize()) return;

            if (finished) Restart();
            else isPlaying = true;
        }

        public void Stop()
        {
            isPlaying = false;
        }

        public void Restart()
        {
            if (!initialized && !Initialize()) return;

            progress = 0f;
            finished = false;
            isPlaying = true;
            ApplyScrollPosition();
        }

        public void ReturnToMenu()
        {
            if (isLeaving || string.IsNullOrEmpty(menuSceneName)) return;

            isLeaving = true;
            isPlaying = false;
            SceneManager.LoadScene(menuSceneName);
        }

        private bool Initialize()
        {
            if (initialized) return true;
            if (!ResolveReferences()) return false;

            Canvas.ForceUpdateCanvases();

            content.anchorMin = new Vector2(0.5f, 0.5f);
            content.anchorMax = new Vector2(0.5f, 0.5f);
            content.pivot = new Vector2(0.5f, 1f);

            if (credits != null)
            {
                contentText.text = credits.BuildRichText();
            }
            else
            {
                Debug.LogWarning("CreditsScroller has no CreditsData assigned.", this);
                contentText.text = string.Empty;
            }

            float width = Mathf.Max(1f, viewport.rect.width - horizontalPadding * 2f);
            Vector2 preferred = contentText.GetPreferredValues(contentText.text, width, 0f);
            contentHeight = Mathf.Ceil(Mathf.Max(preferred.y, 1f)) + 2f;
            content.sizeDelta = new Vector2(width, contentHeight);
            contentText.ForceMeshUpdate();

            initialized = true;
            ApplyScrollPosition();
            return true;
        }

        private bool ResolveReferences()
        {
            if (viewport == null) viewport = transform.Find("Viewport") as RectTransform;
            if (content == null && viewport != null) content = viewport.Find("Content") as RectTransform;
            if (contentText == null && content != null) contentText = content.GetComponent<TextMeshProUGUI>();

            if (viewport == null || content == null || contentText == null)
            {
                Debug.LogError("CreditsScroller is missing its viewport, content, or TextMeshProUGUI reference.", this);
                enabled = false;
                return false;
            }

            if (contentText.rectTransform != content)
            {
                Debug.LogError("CreditsScroller expects TextMeshProUGUI to be on the Content object.", this);
                enabled = false;
                return false;
            }

            return true;
        }

        private float GetStartY()
        {
            return -viewport.rect.height * 0.5f - startGap;
        }

        private float GetTravelDistance()
        {
            float endY = viewport.rect.height * 0.5f + contentHeight + endGap;
            return endY - GetStartY();
        }

        private void ApplyScrollPosition()
        {
            content.anchoredPosition = new Vector2(0f, GetStartY() + GetTravelDistance() * progress);
        }

        private void Complete()
        {
            progress = 1f;
            isPlaying = false;
            finished = true;
            ApplyScrollPosition();

            onFinished?.Invoke();

            if (loadSceneOnFinish && !string.IsNullOrEmpty(nextSceneName))
            {
                StartCoroutine(LoadNextScene());
            }
        }

        private IEnumerator LoadNextScene()
        {
            if (loadSceneDelay > 0f)
            {
                yield return new WaitForSecondsRealtime(loadSceneDelay);
            }

            if (isLeaving) yield break;

            isLeaving = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
