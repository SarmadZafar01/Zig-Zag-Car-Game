using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManger : MonoBehaviour
{
  public static GameManger Instance;


    public bool isGameStarted;

    public GameObject platformSpawner;
    [Header("Score")]
    public Text scoreText;
   public Text BestText;
         public Text DimondText;
         public Text StarText;


    int score = 0;
    int bestscore, totalDimond, TotalStar;
    bool countScore;

    [Header("GameOver")]
    public GameObject GameOverpane;
    public GameObject newhighscoreimage;
    public Text lastscore;
    


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        totalDimond = PlayerPrefs.GetInt("totalDimond");
        DimondText.text= totalDimond.ToString();


        TotalStar = PlayerPrefs.GetInt("totalStar");
        StarText.text= TotalStar.ToString();



        bestscore =  PlayerPrefs.GetInt("PlayerScore");
        BestText.text = bestscore.ToString();
       
    }


    private void Update()
    {
        if (!isGameStarted)
        {
            if (Input.GetMouseButton(0))
            {
                GameStarted();
            }
        }
    }

    void GameStarted()
    {
        isGameStarted = true;
        countScore = true;
        StartCoroutine(UpdateScore());
        platformSpawner.SetActive(true);
      
    }

   public void GameEnd()
    {
        GameOverpane.SetActive(true);
        lastscore.text= score.ToString();
        platformSpawner.SetActive(false);
        countScore = false;

        if (score > bestscore)
        {
            PlayerPrefs.SetInt("PlayerScore", score);
            newhighscoreimage.SetActive(true);

        }

       
    }

    IEnumerator UpdateScore()
    {
        while (countScore)
        {
            yield return new WaitForSeconds(1f);
            score++;

            if (score > bestscore)
            {
                BestText.text = score.ToString();

            }
         
           
                scoreText.text= score.ToString();
            
           
        }
    }


    public void  replaygame()
    {
        SceneManager.LoadScene("Level");
    }


    public void getStar()
    {
        int newStar = TotalStar++;
        PlayerPrefs.SetInt("totalStar", newStar);
        StarText.text= TotalStar.ToString();
    }

    public void getDiamon()
    {
        int newDiamon = totalDimond++;
        PlayerPrefs.SetInt("totalDimond", newDiamon);
        DimondText.text = totalDimond.ToString();
    }
}
