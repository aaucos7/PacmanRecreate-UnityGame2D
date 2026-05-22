using UnityEngine;

public class Passage : MonoBehaviour
{
    //when you collide with that trigger 
    public Transform connection;

    private void OnTriggerEnter2D(Collider2D other)
    {
        //get the object's current position
        Vector3 position = other.transform.position;
        //Pacman has the same vector position X,Y with connection.
        position.x = connection.position.x;
        position.y = connection.position.y;
        //Update current object position. 
        // vị trí hiện tại của object = biến toạ độ dc gán.
        other.transform.position = position;

    }
}
