using UnityEngine;

//SMOOTH MOVEMENT - LERP

public class SmoothMovement : MonoBehaviour
{
    //
    public Vector3 vecVelocityGoal;
    public Vector3 vecVelocity;
    public Vector3 vecPosition;
    public Vector3 vecGravity = new Vector3(0, -9.8f, 0);

    void Update()
    {
        float dt = Time.deltaTime;

        // Làm mượt vận tốc theo hướng người chơi nhấn phím
        vecVelocity.x = Approach(vecVelocityGoal.x, vecVelocity.x, dt * 20f);
        vecVelocity.z = Approach(vecVelocityGoal.z, vecVelocity.z, dt * 20f);

        // Cập nhật vị trí theo vận tốc
        vecPosition += vecVelocity * dt;
        vecVelocity += vecGravity * dt;

        // Không cho rơi xuyên sàn
        if (vecPosition.y < 0)
        {
            vecPosition.y = 0;
            vecVelocity.y = 0;
        }

        // Cập nhật transform thật của object trong Unity
        transform.position = vecPosition;
    }

    // --- Hàm Approach giống như bản C++ ---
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
