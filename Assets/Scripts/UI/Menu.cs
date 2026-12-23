using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject escPanel;

    [SerializeField] private bool pauseGame = true;    
    [SerializeField] private bool showCursor = true;

    public bool canGoFinal = false;

    private bool prevCursorVisible;
    private CursorLockMode prevCursorLockMode;
    private bool escReady;

    public bool IsOpen
    {
        get { return escPanel != null && escPanel.activeSelf; }
    }

    private void Awake()
    {
        if (escPanel == null)
        {
            Transform found = transform.Find("Canvas/Esc");
            if (found != null) escPanel = found.gameObject;
        }

        escReady = escPanel != null;

        if (escReady) escPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Time.timeScale = 1f;            
            SceneManager.LoadScene("Final");
        }

        if (!escReady) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Toggle();
        }
    }

    // ---------------- 主菜单按钮 ----------------

    public void StartGame()
    {
        Time.timeScale = 1f;   
        SceneManager.LoadScene("MainScence");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------------- Esc 暂停菜单 ----------------

    public void Toggle()
    {
        SetOpen(!IsOpen);
    }

    public void Open()
    {
        SetOpen(true);
    }

    public void Close()
    {
        SetOpen(false);
    }

    public void SetOpen(bool open)
    {
        if (escPanel == null) return;

        escPanel.SetActive(open);

        if (pauseGame)
        {
            Time.timeScale = open ? 0f : 1f;
        }

        if (showCursor)
        {
            if (open)
            {
                prevCursorVisible = Cursor.visible;
                prevCursorLockMode = Cursor.lockState;

                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = prevCursorVisible;
                Cursor.lockState = prevCursorLockMode;
            }
        }
    }
}
