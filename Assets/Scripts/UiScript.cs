using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using Unity.VisualScripting;
using UnityEngine.UI;

public class UiScript : MonoBehaviour
{
    InputAction click;
    
    public int miniGame = 0;
    public TextMeshProUGUI MiniGame;
    public float waterLevel;
    float roundedWaterLevel;
    public int fillSpeed;
    public TextMeshProUGUI fillSpeedValue;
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
    public int rateOfBurn;
    public TextMeshProUGUI rateOfBurnValue;
    public int speedLimit;
    public TextMeshProUGUI gearValue;
    public int gear;
    public Transform TrackSwitchRotate;
    public GameObject TrackSwitchImage;
    public RectTransform waterWheel;
    float waterValveRotation = 0;
    int lossScore = 0;
    int Randomint = 0;
    int count = 0;
    public bool desiredTrack = true;
    bool trackCalled = false;
    public TextMeshProUGUI trackSwitchTime;
    public Animator an;
    public GameObject arrow1;
    public GameObject arrow2;
    public GameObject arrow3;
    public GameObject arrow4;
    float maxDistance;
    int stationary;
    bool StartDelay;
    int Delay;

    //int click = 0;
    public bool track1 = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        click = InputSystem.actions.FindAction("Click");
        click.performed += OnClick;
        tempture = 100f;
        miniGame = 1;
        steam = 20;
        coal = 50;
        waterLevel = 50;
        fillSpeed = 0;
        speed = 1;
        rateOfBurn = 1;
        speedLimit = 200;
        gear = 2;
        maxDistance = 0;
        stationary = 0;
        StartDelay = false;
    }

    void Update()
    {
        waterValveRotation = waterWheel.transform.rotation.z;
        if (waterValveRotation != fillSpeed * 45)
        {   
            waterWheel.transform.localEulerAngles =new Vector3(0,180,Mathf.LerpAngle(waterWheel.transform.localEulerAngles.z,fillSpeed * 45, 0.5f * Time.deltaTime));
        }
        /*if (Input.anyKeyDown)
        {
            click += 1;
        }*/


    }

    void OnClick(InputAction.CallbackContext cc)
    {
        if (cc.interaction is MultiTapInteraction)
        {Debug.Log("Multi Click");
            miniGame +=1;
            if (miniGame >= 5)
            {
                miniGame = 1;
            }

            if (miniGame == 1)
            {
                arrow1.SetActive(true);
                arrow2.SetActive(false);
                arrow3.SetActive(false);
                arrow4.SetActive(false);
            }else if (miniGame == 2 )
            {
                arrow1.SetActive(false);
                arrow2.SetActive(true);
                arrow3.SetActive(false);
                arrow4.SetActive(false);
            }else if (miniGame == 3)
            {
                arrow1.SetActive(false);
                arrow2.SetActive(false);
                arrow3.SetActive(true);
                arrow4.SetActive(false);
            }else if (miniGame == 4)
            {
                arrow1.SetActive(false);
                arrow2.SetActive(false);
                arrow3.SetActive(false);
                arrow4.SetActive(true);
            }else {}
        }

        
        if (cc.interaction is TapInteraction || cc.interaction is HoldInteraction || cc.interaction is PressInteraction)
        {Debug.Log("Single Click");
            if (miniGame == 1)
            {
                fillSpeed += 1;
                if (fillSpeed >= 5)
                {
                    fillSpeed = 0;
                }
                // minigame one watervalve
            }else if (miniGame == 2 )
            {
                coal += 5f ;
                waterLevel -= 1f ;
                // add coal minigame
            }else if (miniGame == 3)
            {
                rateOfBurn += 1;
                if (rateOfBurn >= 6)
                {
                    rateOfBurn = 1;
                }
                //rate of burn
                if (rateOfBurn >= 2)
                {
                    an?.SetBool("1",true);
                    an?.SetBool("5",false);
                }
                if (rateOfBurn >= 3)
                {
                    an?.SetBool("2",true);
                }
                if (rateOfBurn >= 4)
                {
                    an?.SetBool("3",true);
                }
                if (rateOfBurn >= 5)
                {
                    an?.SetBool("4",true);
                }if (rateOfBurn == 1)
                {
                    an?.SetBool("1",false);
                    an?.SetBool("2",false);
                    an?.SetBool("3",false);
                    an?.SetBool("4",false);
                    an?.SetBool("5",true);
                }
            }else if (miniGame == 4)
            {
                if(track1)
                {
                    track1 = false;
                    TrackSwitchRotate.Rotate(0,0,-50);
                }else
                {
                    track1 = true;
                    TrackSwitchRotate.Rotate(0,0,50);
                }
                //correct track game
            }else 
            {

            }
        }
    }

    void FixedUpdate()
    {
        //parasidic loss 
        steam -= 1f * Time.deltaTime * 0.1f;
        tempture -= 1f * Time.deltaTime * 0.1f;
        speed -= 1f * Time.deltaTime * 0.01f;
        

        if (tempture > 100f && waterLevel > 1f && steam <= 199f)
        {
            waterLevel -= 4f * Time.deltaTime * 0.01f;
            steam += 1f * Time.deltaTime;
        } else if (tempture > 100f && waterLevel > 1f)
        {
            
            waterLevel -= 4f * Time.deltaTime;
            steam += 1f * Time.deltaTime;
        } else if (tempture <= 99f)
        {
            steam -= 0.5f * Time.deltaTime;
        }

        if (coal > 30f && tempture > 110f)
        {
            tempture += rateOfBurn*0.01f * Time.deltaTime;
            coal -= rateOfBurn * Time.deltaTime;
        } else if (coal > 30f)
        {
            tempture += rateOfBurn*2f * Time.deltaTime;
            coal -= rateOfBurn * Time.deltaTime;
        } else {
        coal -= 1f * Time.deltaTime;
        tempture -= 1f * Time.deltaTime;
        //speed -= 0.5f * Time.deltaTime;
        }

        waterLevel += fillSpeed * Time.deltaTime * 2;
        

        // clamps
        if (coal <= 0)
        {
            coal = 0;
        }if (steam > 200f)
        {
            steam = 200f;
            //game end
        }if (waterLevel > 200f)
        {
            waterLevel = 200f;
            //game end 
        }if (speed < 0f)
        {
            speed = 0;
            // if for greator than 10 seconds
        }

        if (steam > 60)
        {
            speed += gear - Time.deltaTime * gear;
            steam -= 1f * Time.deltaTime;
        } else if (steam > 30)
        {
            speed += 1f - Time.deltaTime;
        }

        if (speed <= -5f)
        {
            SceneManager.LoadScene("MainMenuScene");
        }

        //Game loss
        if (speed <= 0)
        {
            lossScore += 1;
        }
        if (lossScore >= 360)
        {//loose game if stationary for a setamount of time
            SceneManager.LoadScene("MainMenuScene");
        }else if (lossScore > 0 && speed > 1)
        {
            lossScore = 0;
        }

        count += 1;
        if (count >= 300)
        {
            if (trackCalled)
            {
                if (track1 == desiredTrack)
                {
                    trackCalled = false;
                } else {SceneManager.LoadScene("MainMenuScene");}
            } else
            {
                TrackSwitch();
            }
            
            count = 0;
        }
        if (desiredTrack == track1)
        {
            TrackSwitchImage.SetActive(false);
        } else 
        {
            TrackSwitchImage.SetActive(true);
        }

        if (trackCalled == true)
        {
            trackSwitchTime.text = $"Track Switch Time: " + -(count-300);
        } else
        {
            trackSwitchTime.text = $"Track Switch Time: ";
        }
        /*if (waterLevel > 200f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        } if (coal > 200f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }*/

        /*else if (waterLevel >= 20f && coal >= 20f)
        {
            waterLevel -= 4f * Time.deltaTime;
            coal -= 2f * Time.deltaTime;
            steam += 1f;
        }else {steam -= 1f * Time.deltaTime; speed += 1f * Time.deltaTime;}
        */
        

        //click = 0;
        if (StartDelay)
        {
            if (maxDistance < speed)
            {
                maxDistance = speed;
                stationary = 0;
            } else if (maxDistance > speed)
            {
                stationary += 1;
                if (stationary >= 300)
                {
                    SceneManager.LoadScene("MainMenuScene");
                }
            }
        } else if (!StartDelay)
        {
            Delay +=1;
            if (Delay >= 300)
            {
                StartDelay = true;
            }
        }
        

        roundedWaterLevel = Mathf.Round(waterLevel * 100f) / 100f;
        waterLevelValue.text = $"Water Level: " + roundedWaterLevel;
        fillSpeedValue.text = $"Fill Speed " + fillSpeed;

        roundedCoal = Mathf.Round(coal * 100f) / 100f;
        coalValue.text = $"Coal: " + roundedCoal;

        roundedSteam = Mathf.Round(steam * 100f) / 100f;
        SteamValue.text = $"Steam: " + roundedSteam;

        roundedSpeed = Mathf.Round(speed * 100f) / 100f;
        speedValue.text = $"Distance: " + roundedSpeed;
        
        roundedTempture = Mathf.Round(tempture * 100f) / 100f;
        temptureValue.text = $"Tempture: " + roundedTempture;

        rateOfBurnValue.text = $"Rate of Burn: " + rateOfBurn;

        MiniGame.text = $"In Mini Game: " + miniGame;

        if (speed >= 50000f)
        {
            SceneManager.LoadScene("VictoryScene");
        }
    }

    void TrackSwitch()
    {
        Randomint = Random.Range(1,40);
        if (Randomint <= 5)
        {
            if (track1)
            {
                desiredTrack = false;
            } else if (!track1)
            {
                desiredTrack = true;
            }
            trackCalled = true;
        }
        if (Randomint >= 35)
        {
            if (fillSpeed >= 3) {fillSpeed -= 2;}
        } else if (Randomint >= 30) 
        {
            rateOfBurn += 1;
            if (rateOfBurn >= 6)
            {
                rateOfBurn = 1;
            }
        }

    }
}
