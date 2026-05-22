using UnityEngine;

//GhostScatter inherits GhostBehavior -> so GhostBehavior handles enabling and disabling them.
public class GhostScatter : GhostBehavior
{
    private void OnDisable() {
        this.ghost.chase.Enable();
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        Node node = other.GetComponent<Node>();
        //enabled = We want to execute this if the behavior is enabled
        if (node != null && enabled && !ghost.frightened.enabled)
        {
            //List uses Count. Array uses Length
            int index = Random.Range(0, node.availableDirections.Count);

            //node.availableDirections.Count > 1 = nếu nhiều hơn 1 hướng
            // Prefer not to go back the same direction so increment the index to
            // the next available direction
            // node.availableDirections[index] == -ghost.movement.direction
            // Hướng được chọn random là hướng ngược lại với hướng hiện tại của ma
            if (node.availableDirections.Count > 1 && node.availableDirections[index] == -ghost.movement.direction)
            {
                index++;
                
                // Wrap the index back around if overflowed
                if (index >= node.availableDirections.Count)
                {
                    index = 0;
                }

            }

            ghost.movement.SetDirection(node.availableDirections[index]);
        }
    }
}
