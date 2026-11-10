using UnityEngine;

public class TriggerActivator : MonoBehaviour
{
    [SerializeField] Dropper target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //METODO PARA DETECTAR TRIGGER DEL JUGADOR
    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.root.CompareTag("Player"))
        {
            if(target) target.Activate();
        }
        Debug.Log("Trigger Activated!"); //Para ver si se ha activado el trigger
    }
}
