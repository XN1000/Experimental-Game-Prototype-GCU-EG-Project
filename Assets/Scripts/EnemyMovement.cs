using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 7.5f;

    [SerializeField] private float movementLength = 1f;
    
    public Transform pointOfMovement;

    private TurnManager turnManager;


    void Start()
    {
        pointOfMovement.parent = null;
        turnManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<TurnManager>();
    }

    void Update()
    {
        
    }

    public void Move()
    {
        
    }
}