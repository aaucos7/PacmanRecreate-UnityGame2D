using UnityEngine;

public class PowerPellet : Pellet
{
    public float duration = 8.0f;

    protected override void Eat()
    {
        //FindObjectOfType<GameManager>: Tìm game manager đang có trong scene
        //PowerPelletEaten(this): Gọi hàm PowerPelletEaten trong GameManager
        FindObjectOfType<GameManager>().PowerPelletEaten(this);
    }
}
 