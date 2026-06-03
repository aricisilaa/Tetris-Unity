using UnityEngine;
using UnityEngine.SceneManagement;
public class UIManager : MonoBehaviour
{
    public bool oyunDurduMu=false;

    public GameObject pausePanel;

    private GameManager gameManager;

    private void Awake()
    {

        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start()
    {
        if (pausePanel)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            PausePanelAcKapat();
        }
    }
    public void PausePanelAcKapat()
    {
        if (gameManager.gameOver)
            return;

        oyunDurduMu = !oyunDurduMu;

        if (pausePanel)
        {
            pausePanel.SetActive(oyunDurduMu);

            if (SoundManager.instance)
            {
                SoundManager.instance.SesEfektiCikar(3);
                Time.timeScale = (oyunDurduMu) ? 0 : 1;
            }
        }
    }
    public void YenidenOynaFNC()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}






