    using UnityEngine;

public class RigidBodyScript : MonoBehaviour
{
    private Rigidbody _rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _rb.AddForce(0,250,0);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            _rb.AddForce(0,0,100);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            _rb.AddForce(-100,0,0);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            _rb.AddForce(0,0,-100);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            _rb.AddForce(100,0,0);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            _rb.AddTorque(0,-20,0);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            _rb.AddTorque(0,20,0);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            _rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezeAll;
        }
    }
}
