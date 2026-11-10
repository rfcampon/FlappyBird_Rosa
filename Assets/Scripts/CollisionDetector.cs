using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("Se ha detectado colision!");

        //if(other.gameObject.tag == "Player")
        if(other.transform.root.CompareTag("Player")) 
        {
            PlayerCollisionManager playerCollisionManager = other.gameObject.GetComponentInParent<PlayerCollisionManager>();
            playerCollisionManager.ProcessHit();
        }
    }

    /*private void OnCollisionExit(Collision other)
    {
        GetComponent<MeshRenderer>().material.color = normalColor;
    }*/
}

// HAY QUE HACER QUE SE CARGGUE LA ESCENA NUMERO 2

//GetComponentInParent busca el componente en el propio objeto y si no lo encuentra lo busca en sus padres.
//Esto lo puse así porque el player está anidado en un objeto vacío, y si usamos directamente GetComponet puede 
//dar problemas.
