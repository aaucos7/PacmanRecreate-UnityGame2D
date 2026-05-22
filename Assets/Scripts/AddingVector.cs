using UnityEngine;

public class PacmanMove : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.8f;

    void Update()
    {
        // Vector R: di chuyển ngang theo phím mũi tên
        //Vì di chuyển ngang -> y=0
        Vector2 R = new Vector2(Input.GetAxisRaw("Horizontal"), 0);

        //Vector D: lực kéo xuống
        //X=0 -> không có lực ngang
        Vector2 D = new Vector2(0, gravity * Time.deltaTime);

        //Vector V = R + D
        Vector2 V = R * speed * Time.deltaTime + D;

        //transform.position = vị trí hiện tại
        //+= V -> cộng thêm 1 đoạn di chuyển mới
        //(Vector3) -> ép kiểu vì V là vector2, position là Vector3
        transform.position += (Vector3)V;

    }

}