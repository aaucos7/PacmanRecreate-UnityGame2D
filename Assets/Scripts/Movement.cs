using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Movement : MonoBehaviour
{
    // base speed
    public float speed = 8.0f;
    // hệ số nhân tốc độ = linh hoạt điều chỉnh tốc độ trong những case đặc biệt
    public float speedMultiplier = 1.0f;
    //field = set in Inspector - can access outside class.
    public Vector2 initialDirection;
    // Check layers for those raycasts
    public LayerMask obstacleLayer;
    public Rigidbody2D rb { get; private set; }
    // direction currently moving.
    //property = no set in Inspector - read only - cannot access outside class.
    public Vector2 direction { get; private set; }

    public Vector2 nextDirection { get; private set; }
    // transform.position trong Unity luôn là Vector3 -> startingPosition dùng Vector 3.
    public Vector3 startingPosition { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        this.startingPosition = this.transform.position;
    }

    private void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        //LOGIC
        //Set pacman về lại tốc độ ban đầu
        speedMultiplier = 1.0f;
        //Set pacman chạy đúng hướng mặc định ban đầu (vd: sang phải))
        //initialDirection được set thủ công trong inspector
        //direction = initialDirection -> nếu initialDirection (0,1) thì direction = (0,1)
        direction = initialDirection;
        //nextDirection = hướng người chơi muốn rẽ, nhưng chưa rẽ được vì đang kẹt (ví dụ sớm bấm nút)
        //Khi người chơi bấm phím, game lưu ý định đó vào nextDirection
        //Nên khi reset, ta phải xóa ý định cũ đi (Vector2.zero nghĩa là không có hướng nào được bấm cả)
        nextDirection = Vector2.zero;
        //PHYSIC
        //Đưa Pacman về toạ độ gốc
        //Rigidbody vẫn nhớ vị trí cuối cùng
        //Nếu ta chỉ đổi hướng mà không đổi vị trí, Pacman vẫn “bắt đầu lại” ở chỗ cũ
        transform.position = this.startingPosition;
        // enable physic engine.
        rb.isKinematic = false;
        // if our script is enable
        enabled = true;
    }

    //KIỂM TRA Ý ĐỊNH ĐỔI HƯỚNG
    private void Update()
    {
        //Re-check kiểm tra người chơi có "ý định" đổi hướng ko?
        if (this.nextDirection != Vector2.zero)
        {
            // ex: SetDirection(up) -> if path clear, Pacman will turn.
            /* SetDirection lưu ý định lên nextDirection nếu player bấm sớm.
            Khi tới ngã rẽ, Pacman sẽ rẽ sau đó.*/
            SetDirection(this.nextDirection);
        }
    }

    //THỰC HIỆN DI CHUYỂN VẬT LÝ
    //Tính toán & di chuyển theo thời gian
    private void FixedUpdate()
    {
        // MOVEMENT SYSTEM
        // To move our position, we need to calculate what that position is.
        // Using rb.position is better than transform.position when it comes to physics.
        Vector2 position = this.rb.position;
        // how much we move.
        Vector2 translation = this.direction * this.speed * this.speedMultiplier * Time.fixedDeltaTime;
        this.rb.MovePosition(position + translation);
    }

    //THAY ĐỔI HƯỚNG NẾU HỢP LỆ
    //Kiểm tra tường và update hướng
    public void SetDirection(Vector2 direction, bool forced = false)
    {
        // if that direction is not occupied
        //forced -> ép đổi hướng, dành cho code điều khiển (AI, reset, teleport)
        //forced = true = đổi hướng ngay
        //forced = false = chỉ đổi khi ko có tường chắn
        if (forced || !Occupied(direction))
        {
            //Gán hướng mà mình muốn đi (direction từ tham số) thành hướng di chuyển thực sự của nhân vật (this.direction)
            this.direction = direction;
            //Ko cần lưu hướng tiếp, vì đã di chuyển hướng mới.
            //Xoá hướng chờ cũ để ko bị lặp hoặc xung đột
            this.nextDirection = Vector2.zero;
        }
        else
        {
            //giữ hướng người chơi muốn đổi, chờ khi nào trống thì mới rẽ
            this.nextDirection = direction;
        }
    }

    // DÒ XEM CÓ VẬT CẢN KO
    public bool Occupied(Vector2 direction)
    {
        // RaycastHit2D = phát hiện vật cản, kiểm tra đường đi
        // origin = điểm bắt đầu cast (transform.position)
        // boxSize = kích thước hộp để cast = Vector2.one * 0.75f
        // Vector2.one = (1,1) * 0.75 -> (1 * 0.75, 1 * 0.75) = (0.75, 0.75) -> nhỏ hơn 1 tile một chút.
        // distance = bao xa ta kiểm tra có vật cản (obstacleLayer) phía trước hay không (1 tile => 1.0f)
        // obstacleLayer = LayerMask để chỉ kiểm tra tường.
        //RaycastHit2D hit = Physics2D.BoxCast(...) = bộ ba này phải đi với nhau
        RaycastHit2D hit = Physics2D.BoxCast(this.transform.position, Vector2.one * 0.75f, 0.0f, direction, 1.5f, this.obstacleLayer);
        // Có chạm collider nào ko?
        // null = giá trị rỗng
        // = null nếu ko có vật cản/ != null nếu đã va chạm. 
        //Vì hàm tên là Occupied (bị chiếm), nên ta cần trả về true khi có va chạm
        return hit.collider != null;
    }

}
