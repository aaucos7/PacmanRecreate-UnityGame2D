using UnityEngine;

public class GhostFrightened : GhostBehavior
//GhostFrightened inherits fields, properties, methods from GhostBehavior
// If we want to override, the child class must inherits from the father class
{
    public SpriteRenderer body;
    public SpriteRenderer eyes;
    public SpriteRenderer blue;
    public SpriteRenderer white;

    private SmoothMover smoothMove;

    void Awake() {

        //SmoothMover smoothMove = GetComponent<SmoothMover>()
        //smoothMove is local to the method (Awake()), cannot be accessed by other methods (ex:Eaten())
        smoothMove = GetComponent<SmoothMover>();

    }

    // The on Enable function is only get called and worked 
    // if it actually enable from a disable state
    //If it's already enabled and you enable it again -> the function won't actually get called
    public bool eaten { get; private set; }

    public override void Enable(float duration)
    {
        base.Enable(duration);

        body.enabled = false;
        eyes.enabled = false;
        blue.enabled = true;
        white.enabled = false;

        Invoke(nameof(Flash), duration / 2.0f );
    }

    public override void Disable()
    {
        base.Disable();

        body.enabled = true;
        eyes.enabled = true;
        blue.enabled = false;
        white.enabled = false;
    }

    private void Eaten()
    {
        eaten = true;

        //position = ghost.transform.position;
        //smoothMove.target = ghost.home.inside.position;
        Vector3 position = ghost.home.inside.position;
        position.z = ghost.transform.position.z;
        ghost.transform.position = position;
        ghost.home.Enable(duration);
        
        body.enabled = false;
        eyes.enabled = true;
        blue.enabled = false;
        white.enabled = false;
    }

    private void Flash() {
        if (!eaten)
        {
            blue.enabled = true;
            white.enabled = true;
            //Animation is being reset to the beginning
            white.GetComponent<AnimatedSprite>().Restart();
        } 
    }

    //Chức năng của ghost sau khi bị ăn
    private void OnEnable() {
        //tốc độ giảm 
        ghost.movement.speedMultiplier = 0.5f;
        //Reset lại trạng thái chưa bị ăn
        eaten = false;
    }

    private void OnDisable() {
        ghost.movement.speedMultiplier = 1.0f;
        eaten = false;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
         
         if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
         {
             if (enabled) {
                Eaten();
            }
         }
    }
}

            
