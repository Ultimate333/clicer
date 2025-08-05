using UnityEngine;
using UnityEngine.UI;

public class Clicer : MonoBehaviour
{

    [SerializeField] private Text scoreText;
    [SerializeField] private Image buttonImage;
    [SerializeField] private AudioSource clickSound;

    private int score;
    private Color originalColor;

    void Start()
    {
        originalColor = buttonImage.color;
        UpdateUI();
    }

    public void OnButtonClick()
    {
        score++;
        UpdateUI();

        // Визуальная обратная связь
        
        

        if (clickSound) clickSound.Play();
    }

    private void UpdateUI() => scoreText.text = $"Очки: {score}";
    private void ResetColor() => buttonImage.color = originalColor;
}