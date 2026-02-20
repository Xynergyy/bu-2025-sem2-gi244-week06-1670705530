using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerExam05 : MonoBehaviour
{
    public float speed;
    public float xRange = 10;
    public GameObject projectilePrefab;


    // Exam 05 ...
    public int maxBulletCount = 10;
    public float bulletRegenerateCooldown = 1f;
    // ...
    private int bulletCount = 0;

    private float horizontalInput;
    private InputAction moveAction;
    private InputAction shootAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");

        bulletRegenerateCooldown = 0f;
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

        
        if (bulletRegenerateCooldown > 0)
        {
            bulletRegenerateCooldown -= Time.deltaTime;
            if (bulletRegenerateCooldown <= 0)
            {
                bulletCount = 0; 
                Debug.Log("Reload Complete!");
            }
        }
        else
        {
            if (shootAction.triggered && bulletCount < maxBulletCount)
            {
                Instantiate(projectilePrefab, transform.position, transform.rotation);
                bulletCount++;

                
                if (bulletCount >= maxBulletCount)
                {
                    bulletRegenerateCooldown = 1f;
                    Debug.Log("Out of Ammo!");
                }
            }
        }

    }
}
