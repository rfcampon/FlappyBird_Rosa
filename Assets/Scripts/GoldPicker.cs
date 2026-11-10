using UnityEngine;

public class GoldPicker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
            if(scoreBoardManager)
            {
                //Si la moneda es una super moneda
                if(this.gameObject.tag == "SuperCoin")
                {
                    scoreBoardManager.IncreaseScore(2);
                }

                //Si la moneda es normal
                if(this.gameObject.tag == "Coin")
                {
                        scoreBoardManager.IncreaseScore(1);
                }
            }
            Destroy(this.gameObject);
        }
    }
}
