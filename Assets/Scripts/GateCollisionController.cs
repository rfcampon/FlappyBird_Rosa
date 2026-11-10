using UnityEngine;

public class GateCollisionController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //METODO PARA DETECTAR COLISION CON LA PUERTA FINAL Y AVANZAR AL SIGUIENTE NIVEL
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            LevelController levelController = FindAnyObjectByType<LevelController>();

            //Si hay un levelController
            if(levelController)
            {
                //Si la puerta es una de transicion entre niveles
                if(this.gameObject.tag == "nextDoor")
                {
                    levelController.LoadNextLevel();
                }

                //Si la puerta es la meta final
                if(this.gameObject.tag == "goalDoor")
                {
                    levelController.FinishGame();
                }
            }
        }
    }
}
