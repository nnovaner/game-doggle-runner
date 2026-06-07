using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // 1. Tambahkan ini (Hapus UnityEngine.UI)

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // 2. Ganti 'Text' menjadi 'TextMeshProUGUI'
    private float score;

    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            score += 1 * Time.deltaTime;
            scoreText.text = ((int)score).ToString();
        }
    }
}