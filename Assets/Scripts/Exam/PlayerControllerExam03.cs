using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerExam03 : MonoBehaviour
{
    public float speed;
    public float xRange = 10;
    public GameObject projectilePrefab;

    public bool enableAutoFireMode;
    public float autoFireInterval = 5f;
    private float nextTimeFire = 0;

    private float horizontalInput;
    private InputAction moveAction;
    private InputAction shootAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");
    }

    // Update is called once per frame
    void Update()
    {
            horizontalInput = moveAction.ReadValue<Vector2>().x;
            transform.Translate(horizontalInput * speed * Time.deltaTime * Vector3.right);

            if (transform.position.x < -xRange)
            {
                transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
            }
            if (transform.position.x > xRange)
            {
                transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
            }
        //exam03

        if (enableAutoFireMode == false)
        {
            if (shootAction.triggered)
            {
                Instantiate(projectilePrefab, transform.position, transform.rotation);
            }
        }
        else
        {
            if (Time.time >= nextTimeFire)
            {
                Instantiate(projectilePrefab, transform.position, transform.rotation);
                nextTimeFire = Time.time + autoFireInterval;
            }
            
        }
        
    }
}
