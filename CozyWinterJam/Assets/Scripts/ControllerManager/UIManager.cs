using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private void Start()
    {
    }
    public void UpdateScoreText(int scoreValue)
    {
        if (scoreText == null)
        {
            Debug.LogError("Score text is not assigned in the UIManager Inspector.", this);
            return;
        }

        scoreText.text = scoreValue.ToString();
    }

}