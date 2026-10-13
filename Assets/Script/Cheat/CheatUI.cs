using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CheatUI : MonoBehaviour
{
    [SerializeField] private GameObject[] pages;
    [SerializeField] private Button nextBt, backBt, escBt, resetBt;
    [SerializeField] private GameObject UICheat;

    private int currentPage = 0;

    private void Start()
    {
        foreach (var page in pages)
        {
            page.SetActive(false);
        }
        pages[0].SetActive(true);

        UpdateButtons();

        nextBt.onClick.AddListener(OnNextClicked);
        backBt.onClick.AddListener(OnBackClicked);
        escBt.onClick.AddListener(OnEscClicked);
        resetBt.onClick.AddListener(OnResetClicked);
   
    }

    private void OnNextClicked()
    {
        if (currentPage < pages.Length - 1)
        {
            pages[currentPage].SetActive(false);
            currentPage++;
            pages[currentPage].SetActive(true);
            UpdateButtons();
        }
    }

    private void OnBackClicked()
    {
        if (currentPage > 0)
        {
            pages[currentPage].SetActive(false);
            currentPage--;
            pages[currentPage].SetActive(true);
            UpdateButtons();
        }
    }

    private void OnEscClicked()
    {
        UICheat.SetActive(false);
        Time.timeScale = 1.0f;
    }

    private void OnResetClicked()
    {
        SaveManager.Instance.reseted = true;
        SaveManager.Instance.DeleteSaveFile();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    // Nếu đang chạy trên thiết bị, thoát ứng dụng
    Application.Quit();
#endif
    }


    private void UpdateButtons()
    {
        nextBt.gameObject.SetActive(currentPage < pages.Length - 1);
        backBt.gameObject.SetActive(currentPage > 0);
    }
}
