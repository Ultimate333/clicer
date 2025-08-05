using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Clicer : MonoBehaviour
{

    public float oxygen = 100f;
    public float oxygenDrain = 10f;
    public Image oxygenBar;
    public Gradient oxygenGradient;

    void Update()
    {
        // Уменьшение кислорода
        oxygen -= oxygenDrain * Time.deltaTime;
        oxygen = Mathf.Clamp(oxygen, 0, 100);

        // Обновление UI
        UpdateOxygenUI();

        // Проверка кислорода
        if (oxygen <= 0) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateOxygenUI()
    {
        float fillAmount = oxygen / 100f;
        oxygenBar.fillAmount = fillAmount;
        oxygenBar.color = oxygenGradient.Evaluate(fillAmount);
    }

    public void AddOxygen(float amount) => oxygen = Mathf.Clamp(oxygen + amount, 0, 100);
}