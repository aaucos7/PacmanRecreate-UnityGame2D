using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//This class mostly manage different references -> all respective behaviors can access different properties.
public class Ghosts : MonoBehaviour
{
    public Movement movement { get; private set; }
    public GhostHome home { get; private set; }
    public GhostChase chase { get; private set; }
    public GhostScatter scatter { get; private set; }
    public GhostFrightened frightened { get; private set; }
    public GhostBehavior initialBehavior; 
    //Object that the ghosts targeting (chasing or running away from)
    public Transform target;
    public int points = 200;

    private void Awake()
    {
        //Creating references -> each behaviors is gonna reference other behaviors.
        //Ex: when it scattering, it needs a transition to chase and so on.
        this.movement = GetComponent<Movement>();
        this.home = GetComponent<GhostHome>();
        this.chase = GetComponent<GhostChase>();
        this.scatter = GetComponent<GhostScatter>();
        this.frightened = GetComponent<GhostFrightened>();
    }
    
    public void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        gameObject.SetActive(true);
        movement.ResetState();

        frightened.Disable();
        chase.Disable();
        scatter.Enable();

        if (home != this.initialBehavior)
        {
            home.Disable();
        }

        //If initialBehavior is assigned to Inspector (không rỗng/null) -> enable this method. 
        if (initialBehavior != null)
        {
            initialBehavior.Enable();
        }
    }

    public void SetPosition(Vector3 position)
    {
        // Keep the z-position the same since it determines draw depth
        position.z = transform.position.z;
        transform.position = position;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
         
         if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
         {
             if (this.frightened.enabled) {
                //this = passing the ghost that was eaten 
                FindObjectOfType<GameManager>().GhostEaten(this);
            }
            else {
                FindObjectOfType<GameManager>().PacmanEaten(); 
            }
         }

    }
}
