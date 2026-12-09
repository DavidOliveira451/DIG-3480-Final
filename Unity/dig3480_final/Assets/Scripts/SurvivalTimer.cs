using UnityEngine;
using TMPro;

public class SurvivalTimer : MonoBehaviour
{
    public TMP_Text timerText;
    private float survivalTime = 0f;

    void Update()
    {
        survivalTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(survivalTime / 60);
        int seconds = Mathf.FloorToInt(survivalTime % 60);

        timerText.text = "Time: " + minutes.ToString("00") 
                       + ":" + seconds.ToString("00");
    }
}