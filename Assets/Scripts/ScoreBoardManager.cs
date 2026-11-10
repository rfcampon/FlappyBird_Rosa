using UnityEngine;
using TMPro;

public class ScoreBoardManager : MonoBehaviour
{
    //private int score;

    [SerializeField] TMP_Text scoreBoardText;  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //score = 0;
        scoreBoardText.text = GameSceneManager.Instance.points.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseScore(int amount)
    {
        //score += amount; ya no usamos esto pq cambiamos la variable de puntos persistente
        GameSceneManager.Instance.points += amount;
        //scoreBoardText.text = score.ToString();
        scoreBoardText.text = GameSceneManager.Instance.points.ToString();
    }
}
