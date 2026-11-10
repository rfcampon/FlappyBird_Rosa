using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelController : MonoBehaviour
{
    bool isReload;
    [SerializeField] float reloadLapseTime = 1f;
    
    [SerializeField] GameObject EndGamePanel;
    [SerializeField] TMP_Text finalPoints;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isReload)
        {
            isReload = false;
            Invoke("ReloadLevel", reloadLapseTime);
        }
    }


    public void TriggerReloadLevel()
    {
        isReload = true;
    }

    //METODO PARA REINICIAR NIVEL SI CHOCAS O CAES AL SUELO
    void ReloadLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentScene);
        Debug.Log("Reloading level...");
    }

    //METODO PARA AVANZAR AL SIGUIENTE NIVEL SI LLEGAS A LA META
    public void LoadNextLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene((CurrentScene + 1) % SceneManager.sceneCountInBuildSettings);
    }

    //METODO PARA MOSTRAR PUNTEACION AL FINAL DEL JUEGO
    public void FinishGame()
    {
        EndGamePanel.SetActive(true); //Activamos el panel para que se vea por pantalla
        finalPoints.text = "Puntos Totales: " + GameSceneManager.Instance.points.ToString();
        Time.timeScale = 0f; //No se para que es esta linea
    }
}
