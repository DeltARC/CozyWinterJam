using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{

    [SerializeField] private GameObject StartButton;
    [SerializeField] private GameObject SettingsButton;
    [SerializeField] private GameObject QuitButton;
    [SerializeField] private GameObject OptionsMenu;

    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Settings()
    {
        StartButton.SetActive(false);
        SettingsButton.SetActive(false);
        QuitButton.SetActive(false);
        OptionsMenu.SetActive(true);

        if (EventSystem.current == null)
        {
            Debug.LogError("Aucun EventSystem actif pour la navigation dans les options.", this);
            return;
        }

        Selectable firstOption = OptionsMenu.GetComponentInChildren<Selectable>();
        if (firstOption == null)
        {
            Debug.LogError("Le panneau d'options ne contient aucun controle selectionnable.", OptionsMenu);
            return;
        }

        EventSystem.current.SetSelectedGameObject(firstOption.gameObject);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void BackToMainMenu()
    {
        StartButton.SetActive(true);
        SettingsButton.SetActive(true);
        QuitButton.SetActive(true);
        OptionsMenu.SetActive(false);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(StartButton);
    }

     public void ReturnMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
