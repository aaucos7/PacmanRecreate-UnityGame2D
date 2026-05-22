using UnityEngine;

//Unity will automatically added Ghosts into the game object that attached GhostBehaviout script.
[RequireComponent(typeof(Ghosts))]
//"abstract" means this class cannot be attached in Inspector or instantiated directly.
//It only serves as a base class for specific ghost behaviors (like Chase or Frightened).
public abstract class GhostBehavior : MonoBehaviour
{
    //Declare a place to store the Ghosts component.
    //Each ghost behaviour needs a reference to the actual ghost that it is part of.
    public Ghosts ghost { get; private set; }
    //default duration
    public float duration;

    private void Awake()
    {
        //Find and assign that component to the variable.
        ghost = GetComponent<Ghosts>();
        //Not to enable any of the behaviours immediately
        //this.enabled = false;
    }

    //Short-cut method (hàm rút gọn) of Enable(float duration).
    //We use this.duration = default duration if we don't change the time value
    //If we got short-cut method we can change the time directly in inspector without needed to override time everytime in the method
    //this.duration sẽ truyền thời gian đã chỉnh trong Inspector vào hàm Enable(float duration).
    public void Enable()
    {
        Enable(duration);
    }

    //If we want to change the time value -> we made this method.
    // virtual = this method can be overrided
    public virtual void Enable(float duration)
    {
        enabled = true;
        
        //() là gọi hàm, còn ko có thì chỉ là nhắc tên hàm.
        //If another PowerPellet be eaten while the first one still hasn't finished -> restart the timer again.
        CancelInvoke();
        Invoke(nameof(Disable), duration);
    }

    public virtual void Disable()
    {
        enabled = false;
        CancelInvoke();
    }       

}
