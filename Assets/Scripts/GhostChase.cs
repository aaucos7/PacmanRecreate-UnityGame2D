using UnityEngine;

public class GhostChase : GhostBehavior
{
    //when chase is disable -> enable scatter
    private void OnDisable() 
    {
        ghost.scatter.Enable();
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        Node node = other.GetComponent<Node>();

        //this.enabled = chase is enable
        if (node != null && enabled && !ghost.frightened.enabled)
        {
            Vector2 direction = Vector2.zero;
            //MaxValue = dùng tìm giá trị nhỏ nhất -> Vì mọi giá trị thực tế đều sẽ nhỏ hơn nó
            float minDistance = float.MaxValue;

            foreach (Vector2 availableDirection in node.availableDirections)
            {
                Vector3 newPosition = transform.position + new Vector3(availableDirection.x, availableDirection.y, 0.0f);
                /*sqrMagnitude = Bình phương độ dài -> unity tính toán nhanh hơn (ở đây dùng để so sánh khoảng cách thôi)
                Cho dù có căn bậc thì chỉ cho số khác nhau nhưng thứ tự vẫn y chang*/
                //magnitude = độ dài vector -> unity tính chậm hơn (dùng cho khi cần giá trị thật của độ dài)
                float distance = (ghost.target.position - newPosition).sqrMagnitude;

                if (distance < minDistance)
                {
                    direction = availableDirection;

                    //Update minDistance = newly found distance -> save as the basis for the next distance comparisons 
                    /* ex: distance = 9, minDistance = MaxValue
                            -> 9 < MaxValue -> minDistance = 9 */
                    minDistance = distance;
                }
            }

            ghost.movement.SetDirection(direction);
        }
    }
}
