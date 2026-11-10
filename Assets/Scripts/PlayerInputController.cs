using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    bool jump; 
    Rigidbody rb;

    public float JumpForce;

    [SerializeField] Vector3 directionVector; 
    [SerializeField]  float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>(); //Llamamos a este metodo cuando el componente está en algún objeto anidado en mi objeto.
        rb = GetComponent<Rigidbody>(); //Me devuelve un componente del tipo que sea. Lo llamo cuando el componente esta en este objeto donde esta el script
    
        speed = 2f;
        directionVector = transform.right; //Empieza a moverse para la derecha
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(
        directionVector.x * speed * Time.deltaTime,
        directionVector.y * speed * Time.deltaTime,
        directionVector.z * speed * Time.deltaTime);

        if(jump)
        {
            Jump();
        }
    }
    

    //MÉTODOS PARA QUE EL JUGADOR SALTE (LAS VECES QUE QUIERA)
    private void Jump()
    {
        jump = false;
        Debug.Log("Jumping!");

        rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }
}
