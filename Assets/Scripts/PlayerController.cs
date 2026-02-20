using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed ;

    // [6] set the range of the player's movement in z-axis
    public float zRange = 10;

    // [8] declare Projectile prefab variable
    public GameObject projectilePrefab;

    private float verticalInput;

    // [1] declare a private InputAction variable
    private InputAction moveAction;
    // [10] declare a private InputAction variable for shooting
    private InputAction shootAction;

    private void Awake()
    {
        // [2] find the action by name
        // this is to optimize the search for the action
        moveAction = InputSystem.actions.FindAction("Move");

        // [11] find the action by name
        shootAction = InputSystem.actions.FindAction("Shoot");
    }

    // Update is called once per frame
    void Update()
    {
        // [3] use input system to get horizontal input
        verticalInput = moveAction.ReadValue<Vector2>().y;

        // [4] move the player
        transform.Translate(verticalInput * speed * Time.deltaTime * Vector3.left);

        
        if (transform.position.z < -zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -zRange);
        }
        if (transform.position.z > zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRange);
        }

        // [12] check if the player is shooting
        if (shootAction.triggered)
        {
            // [13] spawn a projectile
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}
