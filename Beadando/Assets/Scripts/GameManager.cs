using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool isStarted = false;
    public bool isOver = false;
    [SerializeField] GameObject dog;
    [SerializeField] public GameObject potionalap;
    [SerializeField] public GameObject potion;


    int potionCounter = 2, maxPotions = 5, timer = 100, difficulty=0; 
    [SerializeField] TextMeshProUGUI potionCounterText;
    [SerializeField] TextMeshProUGUI countDownText; 
    [SerializeField] TextMeshProUGUI gameOverText;    //jatek elején a felirat
    [SerializeField] TextMeshProUGUI gameDescription;
    [SerializeField] private AudioClip startSound;
    GameObject player; 
    void Start()
    {
        Debug.Log("Fontos tudnivalók: A csúnya gonosz oroszlán túszul ejtette a cicát, a legjobb barátodat és csak " +
            "5 db bájitalért cserébe adja oda neked!" +
            " Töltsd meg magad bájitalokkal! " );
        Debug.Log("Cél legyen nálad 5 bájital az idõ lejárta elõtt, másképpen a ládában lévõ robbanó anyaggal az oroszlán felrobbantja a cicát!");
        Debug.Log("(Figyelj rá! Ha 1-nél kevesebb bájitalod van " +
            "vége a játéknak ÉS A CICA FELROBBAN, illetve az idõ lejárta után is!)");
        gameDescription.gameObject.SetActive(true);
        gameDescription.SetText("Válassz nehézséget!(1-Könnyû/2-Normál/3-Nehéz)");
        StartCoroutine(CountDownRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && !isStarted)
        {
            isStarted = true;
            gameDescription.gameObject.SetActive(!isStarted);
            potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
            potionCounterText.gameObject.SetActive(isStarted);
            dog.SetActive(true);
            difficulty = 1;
            timer = 35;

        }
         else if (Input.GetKeyDown(KeyCode.Alpha2) && !isStarted)
        {
            isStarted = true;
            gameDescription.gameObject.SetActive(!isStarted);
            potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
            potionCounterText.gameObject.SetActive(isStarted);
            dog.SetActive(true);
            difficulty = 2;
            timer = 25;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && !isStarted)
        {
            isStarted = true;
            gameDescription.gameObject.SetActive(!isStarted);
            potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
            potionCounterText.gameObject.SetActive(isStarted);
            dog.SetActive(true);
            difficulty = 3;
            timer = 15;
        }
        switch (difficulty)
            {
            case 0:
                break;
            case 1:
                
                if (Input.GetKeyDown(KeyCode.U) && potionCounter >0)
                {
                    Easy();
                }
                break;

            case 2:
                
                if (Input.GetKeyDown(KeyCode.U) && potionCounter > 0)
                {
                    Normal();
                }
                break;

            case 3:
                
                if (Input.GetKeyDown(KeyCode.U) && potionCounter > 0)
                {
                    Hard();
                }
                break;
            }
        if(isOver)
        {
            dog.SetActive(!isOver);
            StopAllCoroutines();
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetGame();
            }
        }

    }
    IEnumerator CountDownRoutine()
    {
        // Amíg a timer nagyobb mint 0
        while (timer > 0)
        {
            // Várás 1 másodpercet
            yield return new WaitForSeconds(1);
            // Timer csökkentése
            timer--;
            // UI frissítése
            countDownText.SetText("Idõ: {0}", timer);
        }
        // Ha lejárt az idõ, játék vége (vesztett)
        GameOver(false);
    }
    public void ResetGame()
    {
        // Az aktuális jelenet újratöltése
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Easy()
    {
        timer += 8;
        potionCounter--;
        potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
        if (potionCounter < 1)
        {
            GameOver(false);
        }
    }
    void Normal()
    {
        timer += 6;
        potionCounter--;
        potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
        if (potionCounter < 1)
        {
            GameOver(false);
        }
    }
    void Hard()
    {
        timer += 5;
        potionCounter--;
        potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
        if (potionCounter < 1)
        {
            GameOver(false);
        }
    }
    public void OnPotionCollected()
    {
        Instantiate(potionalap, new Vector3(Random.Range(-20 ,20), 0, Random.Range(-20, 20)), Quaternion.identity);
        potionCounter++;
        potionCounterText.SetText("Potions: {0}/{1}", potionCounter, maxPotions);
        if (potionCounter == 5)
        {
            GameOver(true);
        }
    }

    public void GameOver(bool isWin)
    {
        StopAllCoroutines();
        isOver = true;
        gameOverText.gameObject.SetActive(true);
        if (isWin)
        {
            gameOverText.SetText("You Won! :)");
        }
        else if (!isWin)
        {
            
            gameOverText.SetText("You LOST, press R to restart");
            
        }
        
    }
}
