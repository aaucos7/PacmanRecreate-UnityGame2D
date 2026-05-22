using UnityEngine;

public class SmoothMover : MonoBehaviour
{
    public Vector3 velocityGoal;
    public Vector3 velocity;
    public Vector3 position;
    public Vector3 target;
    public float speed = 8.0f;

    public void Start()
    {
        position = transform.position;
    }

    public void Update()
    {
        float dt = Time.deltaTime;
        //Xác định hướng đi, vận tốc mong muốn
        //vector hướng từ position hiện tại đến target
        velocityGoal = (target - position).normalized * speed;
        //Tạo smooth movement theo các trục
        //Approach chỉ nhận float ko nhận Vector3
        // Vector 3 gồm 3 giá trị float x,y,z
        // VelocityGoal.x = float
        //vận tốc trên trục X
        velocity.x = Approach(velocityGoal.x, velocity.x, dt * 20f);
        //vận tốc trên trục Y
        velocity.y = Approach(velocityGoal.y, velocity.y, dt * 20f);
        //vận tốc trên trục Z
        velocity.z = Approach(velocityGoal.z, velocity.z, dt * 20f);

        //Update vị trí
        //position mới = position cũ + velocity * dt;
        position = position + velocity * dt;

        // khi có position mới -> đẩy giá trị đó vào transform để object thực sự di chuyển trong scene
        transform.position = position;
        
    }

    //
    float Approach(float goal, float current, float delta)
    {
        float difference = goal - current;

        if (difference > delta)
            return current + delta;
        if (difference < -delta)
            return current - delta;

        return goal;
    }       
}
