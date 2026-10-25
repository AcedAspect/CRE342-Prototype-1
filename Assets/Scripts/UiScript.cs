using UnityEngine;
using UnityEngine.SceneManagement;

public class UiScript : MonoBehaviour
{
    int miniGame = 0;
    float waterLevel;
    float coal;
    float Steam;
    bool track1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        miniGame = 1;
        Steam = 10;
        coal = 50;
        waterLevel = 50;
    }

    // Update is called once per frame
    void Update()
    {
        if (miniGame = 1 && Input.anyKeyDown)
        {
            waterLevel += 5 * Time.deltaTime;
            // minigame one watervalve
        }else if (miniGame = 2 && Input.anyKeyDown)
        {
            coal += 5 * Time.deltaTime;
            waterLevel -= 1 * Time.deltaTime;
            // add coal minigame
        }else if (miniGame = 3 && Input.anyKeyDown)
        {
            if(track1)
            {
                track1 = false;
            }else
            {
                track1 = true;
            }
            //correct track game
        }else if (miniGame >= 4)
        {
            miniGame = 1;
        } else 
        {

        }

        if (steam > 10)
        {
            steam = 10;
        }

        if (steam <= 5)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
