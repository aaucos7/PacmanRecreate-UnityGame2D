using System.Collections;
using UnityEngine;

public class GhostHome : GhostBehavior
{
    //Create 2 game object for inside/outside and set the transformation
    //Then drag them to the inside/outside we created in code below
    public Transform inside;
    public Transform outside;

    private void OnEnable() {
        StopAllCoroutines();
    }

    // OnDisable() chạy khi component bị tắt, hoặc object chứa nó bị SetActive(false)
    //gameObject.activeSelf = check nếu object đang dc active dù cho component đã bị tắt. Để tránh lỗi tắt object nhưng coroutine vẫn run được
    private void OnDisable()
    {
        if (gameObject.activeSelf){
        StartCoroutine(ExitTransition());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(true);
        // Check if the collided object is belong to "Obstacle" layer
        // Check if the layer number of collided object is the same as the layer number of "Obstacle"
        if (enabled & collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            // Handle behavior when hitting an obstacle
            ghost.movement.SetDirection(-ghost.movement.direction);
        }
    } 

    private IEnumerator ExitTransition()
    {
         // Turn off movement while we manually animate the position
        ghost.movement.SetDirection(Vector2.up, true);
        //Disable physic engine
        ghost.movement.rb.isKinematic = true;
        ghost.movement.enabled = false;

        //Vị trí của game object mà script này đang gắn
        Vector3 position = transform.position;

        //Takes 0.5f to go between each node
        float duration = 0.5f;
        // elapsed = đồng hồ đếm thời gian đã trôi qua kể từ khi animation bắt đầu
        float elapsed = 0.0f;

        // Animate to the starting point
        while (elapsed < duration)
        {
            //Lerp = Interpolate (gán giá trị trung gian) between 2 values so it create smooth moves
            //t = percentage of time
            ghost.SetPosition(Vector3.Lerp(position, inside.position, elapsed / duration));
            //** increase time
            elapsed += Time.deltaTime;
            //***
            yield return null;
        }

        elapsed = 0f;

        // Animate exiting the ghost home
        while (elapsed < duration)
        {
            //Lerp = Interpolate (gán giá trị trung gian) between 2 values so it create smooth moves
            //t = percentage of time
            ghost.SetPosition(Vector3.Lerp(inside.position, outside.position, elapsed / duration));
            //** increase time
            elapsed += Time.deltaTime;
            //***
            yield return null;
        }


        //MOVEMENT CỦA GHOST SAU KHI RA KHỎI HOME
        //ternary operator: condition ? value_if_true : value_if_false
        //                  Random.value < 0.5 ? -1.0f : 1.0f
        // if Random.value < 0.5 is true -> result is -1.0f
        // if Random.value < 0.5 is false -> result is 1.0f
        // The result for true and false is decided by developers 
        ghost.movement.SetDirection(new Vector2(Random.value < 0.5 ? -1.0f : 1.0f, 0f), true);
        //Enable physic engine
        ghost.movement.rb.isKinematic = false;
        ghost.movement.enabled = true;
    }
}

        
        /* StartCoroutine()
        Đăng ký hàm IEnumerator vào hệ thống coroutine nội bộ
        Chạy hàm này đến khi gặp yield
        Khi gặp yield nó tạm dừng coroutine đó
        Frame tiếp theo hoặc sau thời gian chờ, Unity gọi lại coroutine và chạy tiếp tại đúng dòng tiếp theo
        Lặp lại đến khi hàm IEnumerator kết thúc (return hoặc hết code).
        Khi kết thúc → Unity xóa coroutine khỏi hệ thống. */

        //** ELASPED += TIME.DELTATIME
        // Time.deltaTime = thời gian của frame hiện tại (tính lại mỗi frame, không cộng dồn).
        // Muốn biết tổng thời gian animation đã chạy → cần tự cộng dồn vào elapsed.   
        // Nếu chỉ dùng Time.deltaTime < duration, vòng lặp sẽ không bao giờ dừng
        // vì deltaTime luôn khoảng 0.016 và reset mỗi frame → điều kiện luôn đúng → game bị treo
        // → elapsed đóng vai trò như đồng hồ đếm thời gian animation đang chạy
        // ex: Frame 1: elapsed += 0.016  →  elapsed = 0.016
        // Frame 2: elapsed += 0.016  →  elapsed = 0.032
        // Frame 3: elapsed += 0.016  →  elapsed = 0.048
        //...

        //*** YIELD RETURN NULL
        // Thay vì chạy tất cả trong 1 frame (gây giật hoặc delay lâu), 
        // dùng yield return null để chia nhỏ công việc qua các frame của object trong coroutine
        // tạm dừng coroutine 1 frame, các object khác vẫn chạy bình thường cùng lúc với object coroutine
        // Mà game không bị ngừng lại.
    
