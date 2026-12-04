using UnityEngine;
using UnityEngine.UI;

public enum PowerUpType
{
    DoublePoints,  
    Freeze
}

public class GameManager : MonoBehaviour
{
    public GameObject schneemannTarget;
    public GameObject eisblockTarget;
    public GameObject geschenkTarget;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;
    public Text timeText; 
    public Text resultText;
    public float roundDuration = 60f;
    public int winScore = 100;
    private int score = 0;
    private float timeLeft;
    private bool isRunning = false;
    public GameObject powerUpTarget;
    public int powerUpChance = 5; 
    public PowerUpType powerUpType = PowerUpType.DoublePoints;
    public float powerUpDuration = 5f; 
    public Text powerUpText;
    private bool powerUpActive = false;
    private float powerUpTimeLeft = 0f;
    public int comboBonus = 5;
    public int comboMinHits = 3;
    public Text comboText;
    private int comboCount = 0;
    private bool hitThisFrame = false;  


    public bool IsFrozen
    {
        get { return powerUpActive && powerUpType == PowerUpType.Freeze; }
    }

    public float PowerUpTimeLeft
    {
        get { return powerUpTimeLeft; }
    }

    public bool IsRunning
    {
        get { return isRunning; }
    }

    private void Start()
    {
        StartRound();
    }

    private void Update()
    {
        if (isRunning && Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }

        if (isRunning)
        {
            timeLeft -= Time.deltaTime;

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                EndRound();
            }

            UpdateTimeText();

            if (powerUpActive)
            {
                powerUpTimeLeft -= Time.deltaTime;

                if (powerUpTimeLeft <= 0f)
                {
                    StopPowerUp();
                }
                else
                {
                    UpdatePowerUpText();
                }
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                StartRound();
            }
        }
    }

    private void LateUpdate()
    {
        if (isRunning && Input.GetMouseButtonDown(0) && !hitThisFrame)
        {
            if (comboCount > 0)
            {
                Debug.Log("Miss! Combo reset (was " + comboCount + ")");
            }
            ResetCombo();
        }

        hitThisFrame = false;
    }

    public void StartRound()
    {
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }

        StopPowerUp();
        ResetCombo();

        score = 0;
        timeLeft = roundDuration;
        isRunning = true;

        scoreText.text = score.ToString();
        UpdateTimeText();
        winSprite.SetActive(false);
        resultText.gameObject.SetActive(false);

        CancelInvoke("Spawn");
        InvokeRepeating("Spawn", 1f, 1f);
    }
    private void EndRound()
    {
        isRunning = false;
        CancelInvoke("Spawn");
        StopPowerUp();
        ResetCombo();
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }

        if (score >= winScore)
        {
            winSprite.SetActive(true);
            resultText.text = "Gewonnen! " + score + " Punkte\nR = neue Runde";
        }
        else
        {
            resultText.text = "Zeit abgelaufen! " + score + " Punkte\nR = neue Runde";
        }

        resultText.gameObject.SetActive(true);
    }

    private void UpdateTimeText()
    {
        timeText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    private void Spawn()
    {
        if (!isRunning) return;

        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        GameObject newTarget = Instantiate(ChooseTargetType(), parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    private GameObject ChooseTargetType()
    {
        if (powerUpTarget != null && !powerUpActive && Random.Range(0, 100) < powerUpChance)
        {
            return powerUpTarget;
        }

        int randomNumber = Random.Range(0, 100);

        if (randomNumber < 60)
        {
            return schneemannTarget;
        }
        else if (randomNumber < 90)
        {
            return eisblockTarget;
        }
        else
        {
            return geschenkTarget;
        }
    }

    
    public void PlayHitSound(AudioClip clip)
    {
        if (clip != null)
        {
            gameObject.GetComponent<AudioSource>().PlayOneShot(clip);
        }
    }

    public void AddScore(int points)
    {
        if (!isRunning) return;

        if (powerUpActive && powerUpType == PowerUpType.DoublePoints)
        {
            points *= 2;
        }

        score += points;
        scoreText.text = score.ToString();
    }

    public void RegisterHit(int points)
    {
        if (!isRunning) return;

        hitThisFrame = true;

        if (points < 0)
        {
            ResetCombo();
            AddScore(points);
            return;
        }

        comboCount++;

        int bonus = 0;
        if (comboCount >= comboMinHits)
        {
            bonus = comboBonus;
        }

        AddScore(points + bonus);
        UpdateComboText(bonus);
    }

    private void ResetCombo()
    {
        comboCount = 0;
        UpdateComboText(0);
    }

    private void UpdateComboText(int bonus)
    {
        if (comboText == null) return;

        if (comboCount < 2)
        {
            comboText.gameObject.SetActive(false);
            return;
        }

        comboText.text = "Combo x" + comboCount;
        if (bonus > 0)
        {
            comboText.text += "  +" + bonus + " Bonus!";
        }
        comboText.gameObject.SetActive(true);
    }

    public void ActivatePowerUp()
    {
        if (!isRunning) return;
        hitThisFrame = true;

        powerUpActive = true;
        powerUpTimeLeft = powerUpDuration;
        UpdatePowerUpText();
        Debug.Log("Power-up started: " + powerUpType + " for " + powerUpDuration + " s");
    }

    private void StopPowerUp()
    {
        if (powerUpActive)
        {
            Debug.Log("Power-up ended: " + powerUpType);
        }

        powerUpActive = false;
        powerUpTimeLeft = 0f;

        if (powerUpText != null)
        {
            powerUpText.gameObject.SetActive(false);
        }
    }

    private void UpdatePowerUpText()
    {
        if (powerUpText == null) return;

        string effect = powerUpType == PowerUpType.DoublePoints ? "Doppelte Punkte" : "Freeze";
        powerUpText.text = effect + ": " + Mathf.CeilToInt(powerUpTimeLeft) + " s";
        powerUpText.gameObject.SetActive(true);
    }
}