using UnityEngine;

public class Dropper : MonoBehaviour
{
    Rigidbody myRigidBody;
    [SerializeField] float waitTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Activate()
    {
        myRigidBody.useGravity = true;
    }
}
