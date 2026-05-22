using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Ghosts[] ghost;
    public Pacman pacman;
    public Transform pellets;
    public int ghostMultiplier { get; private set; } = 1;
    // get; private set = they can access and read the current score, but won't able to set it themselves.
    public int score { get; private set; }
    public int lives { get; private set; }
    private void Start()
    {
        NewGame();
    }

    // Update() = called every frame the game is running
    private void Update()
    {
        //Input.anyKeyDown = press any keys on keyboard it will start again
        if (lives <= 0 && Input.anyKeyDown)
        {
            NewGame();
        }
    }

    private void NewGame()
    {
        SetScore(0);
        SetLives(3);
        NewRound();
    }

    private void NewRound()
    {
        foreach (Transform pellet in this.pellets)
        {
            pellet.gameObject.SetActive(true);
        }

        ResetState();
    }

    // if Pacman DIED
    private void ResetState()
    {

        for (int i = 0; i < this.ghost.Length; i++)
        {
            this.ghost[i].ResetState(); 
        }

        pacman.ResetState();
    }

    private void GameOver()
    {
        for (int i = 0; i < this.ghost.Length; i++)
        {
            this.ghost[i].ResetState();
        }

        this.pacman.ResetState();
    }

    private void SetScore(int score)
    {
        this.score = score;
    }

    private void SetLives(int lives)
    {
        this.lives = lives;
    }

    public void GhostEaten(Ghosts ghost)
    {
        int points = ghost.points * this.ghostMultiplier;
        SetScore(this.score + points);
        this.ghostMultiplier++;
    }

    public void PacmanEaten()
    {
        pacman.gameObject.SetActive(false);

        SetLives(lives - 1);

        if (lives > 0) {
            Invoke(nameof(ResetState), 3f);
        } else {
            GameOver();
        }
    }

    public void PelletEaten(Pellet pellet)
    {
        pellet.gameObject.SetActive(false);
        SetScore(this.score + pellet.points);

        if (!HasRemainingPellets())
        {
            //this way the ghosts can't come and eat pacman
            this.pacman.gameObject.SetActive(false);
            Invoke(nameof(NewRound), 3.0f);
        }
    }

    public void PowerPelletEaten(PowerPellet pellet)
    {
        for(int i = 0; i < ghost.Length; i++) {
            ghost[i].frightened.Enable(pellet.duration);
        }
        //TODO: changing ghost state.
        PelletEaten(pellet);
        //Cancel all of the Invoke before it
        CancelInvoke();
        //Invoken new one
        //Turn ghosts to a normal state
        Invoke(nameof(ResetGhostMultiplier), pellet.duration);
        
    }

    private bool HasRemainingPellets()
    {
        foreach (Transform pellet in this.pellets)
        {
            if (pellet.gameObject.activeSelf)
            {
                //confirmed still remaining pellets
                return true;
            }
            // confirmed no more remaining pellets
        }

        return false;
    }

    private void ResetGhostMultiplier()
    {
        ghostMultiplier = 1;
    }
}
