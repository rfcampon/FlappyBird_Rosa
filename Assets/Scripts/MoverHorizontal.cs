using UnityEngine;

public class MoverHorizontal : MonoBehaviour
{
    [SerializeField] [Range (-5f, 5f)] float amplitudeH;//Rango en el que se movera el obstaculo
    [SerializeField] float final_frequencyH;
    Vector3 startPosH;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosH = transform.localPosition; //Posicion inicial unity
    }

    // Update is called once per frame
    void Update()
    {
        float newX = startPosH.x + Mathf.Sin(Time.time * final_frequencyH) * amplitudeH;
        transform.localPosition = new Vector3(newX, startPosH.y, startPosH.z);
    }
}
