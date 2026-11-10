using UnityEngine;

public class MoverObstacle : MonoBehaviour
{
    [SerializeField] [Range (-5f, 5f)] float amplitude;//Rango en el que se movera el obstaculo
    [SerializeField] float final_frequency;
    Vector3 startPos;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.localPosition; //Posicion inicial unity
    }

    // Update is called once per frame
    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * final_frequency) * amplitude;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
    }
}
