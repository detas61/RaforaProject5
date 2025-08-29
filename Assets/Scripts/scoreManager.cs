using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class scoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public static float score;
    
    void Start()
    {
        score= -10;
    }
    void Update()
    {
        scoreText.text = "Skor: " + (score).ToString();
    }
}
