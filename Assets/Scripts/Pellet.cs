using Unity.VisualScripting;
using UnityEngine;

public class Pellet : MonoBehaviour
{
    public int points = 10;
    //protected = access it from any subclasses
    //virtual = allow to override code
    protected virtual void Eat()
    {
        FindObjectOfType<GameManager>().PelletEaten(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            Eat();
        }
    }
}
 