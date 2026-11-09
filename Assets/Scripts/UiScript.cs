using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UiScript : MonoBehaviour
{
    public int miniGame = 0;
    public TextMeshProUGUI MiniGame;
    public float waterLevel;
    float roundedWaterLevel;
    public TextMeshProUGUI waterLevelValue;
    public float coal;
    float roundedCoal;
    public TextMeshProUGUI coalValue;
    public float steam;
    float roundedSteam;
    public TextMeshProUGUI SteamValue;
    public float speed;
    float roundedSpeed;
    public TextMeshProUGUI speedValue;
    public float tempture;
    float roundedTempture;
    public TextMeshProUGUI temptureValue;


    int click = 0;
    public bool track1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tempture = 100f;
        miniGame = 1;
        steam = 10;
        coal = 50;
        waterLevel = 50;
        speed = 1;
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            click += 1;
        }
    }


    void FixedUpdate()
    {
        if (click >=2)
        {
            miniGame +=1;
        }

        
        if (Input.anyKeyDown)
        {
            if (miniGame == 1)
            {
                waterLevel += 5f ;
                // minigame one watervalve
            }else if (miniGame == 2 )
            {
                coal += 5f ;
                waterLevel -= 1f ;
                // add coal minigame
            }else if (miniGame == 3)
            {
                if(track1)
                {
                    track1 = false;
                }else
                {
                    track1 = true;
                }
                //correct track game
            }else if (miniGame >= 3)
            {
                miniGame = 1;
            }else 
            {

            }
        }
        
        if (waterLevel > 200f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        } if (coal > 200f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (steam > 10f)
        {
            steam = 10f;
        }else if (waterLevel >= 20f && coal >= 20f)
        {
            waterLevel -= 4f * Time.deltaTime;
            coal -= 2f * Time.deltaTime;
            steam += 1f;
        }else {steam -= 1f * Time.deltaTime; speed += 1f * Time.deltaTime;}

        if (speed <= -5f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        click = 0;

        roundedWaterLevel = Mathf.Round(waterLevel * 100f) / 100f;
        waterLevelValue.text = $"Water Level: " + roundedWaterLevel;

        roundedCoal = Mathf.Round(coal * 100f) / 100f;
        coalValue.text = $"Coal: " + roundedCoal;

        roundedSteam = Mathf.Round(steam * 100f) / 100f;
        SteamValue.text = $"Steam: " + roundedSteam;

        roundedSpeed = Mathf.Round(speed * 100f) / 100f;
        speedValue.text = $"Steam: " + roundedSpeed;

        MiniGame.text = $"In Mini Game: " + miniGame;
    }
}
