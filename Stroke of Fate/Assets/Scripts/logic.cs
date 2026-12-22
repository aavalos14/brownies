using UnityEngine;
using TMPro;
public class logic : MonoBehaviour
{
    [Header("Assets")]
    public LevelManager levelManager;

    [Header("Score")]
    public int score;
    [SerializeField] private TMP_Text scoreText;

    [Header("Stroke")]
    public int stroke = 1;

    [SerializeField] private TMP_Text strokeText;

    [Header("Hole")]
    public int hole = 1;
    [SerializeField] private TMP_Text holeText;

    [Header("Bird")]
    [SerializeField] private TMP_Text BirdText;
    [SerializeField] private TMP_Text BirdScoreText;
    [SerializeField] private GameObject BirdTextObject;

    [Header("Gold")]
    public int gold = 0;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text IncomeText;

    [Header("Stat")]
    [SerializeField] private TMP_Text PowerText;
    [SerializeField] private TMP_Text MulliganText;
    [SerializeField] private TMP_Text TractionText;
    [SerializeField] private TMP_Text BouncinessText;
    [SerializeField] private TMP_Text MagnetismText;
    [SerializeField] private TMP_Text ResistsText;

    void Start()
    {
        score = 0;
        UpdateScoreText();
    }
    public void AddScore(int scoreToAdd)
    {
        score += scoreToAdd;
        UpdateScoreText();
    }
    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
    public int GetScore()
    {
        return score;
    }
    // Call this every time the ball is hit
    public void AddStroke()
    {
        stroke++;
        UpdateStrokeText();
    }

    // Call this when the ball reaches the hole
    public void ResetStrokes()
    {
        stroke = 1;
        UpdateStrokeText();
    }

    // Update the number shown on screen
    private void UpdateStrokeText()
    {
        if (strokeText != null)
        {
            if (levelManager.par - stroke == 1)
            {
                strokeText.color = Color.yellow;
                strokeText.text = "Stroke: " + stroke;
            }
            else if (levelManager.par - stroke == 0)
            {
                strokeText.color = Color.red;
                strokeText.text = "Stroke: 5";
            }
            else if (levelManager.par - stroke < 0)
            {
                strokeText.color = Color.red;
                strokeText.text = "Stroke: 5+";
            }
            else
            {
                strokeText.color = Color.white;
                strokeText.text = "Stroke: " + stroke;
            }
        }
    }
    public void AddHole()
    {
        hole++;
        UpdateHoleText();
    }
    private void UpdateHoleText()
    {
        if (holeText != null)
        {
            holeText.text = "Hole #" + hole;
        }
    }
    public void UpdateBirdText()
    {
        BirdTextObject.SetActive(true);
        if (levelManager.par - stroke == 0)
        {
            BirdText.text = "Par";
            BirdScoreText.text = "+1000";
            BirdText.color = Color.green;
            BirdScoreText.color = Color.green;
        }
        else if (levelManager.par - stroke == 1)
        {
            BirdText.text = "Birdie!";
            BirdScoreText.text = "+2000";
            BirdText.color = Color.yellow;
            BirdScoreText.color = Color.yellow;
        }
        else if (levelManager.par - stroke == 2)
        {
            BirdText.text = "Eagle!!";
            BirdScoreText.text = "+3000";
            BirdText.color = Color.orange;
            BirdScoreText.color = Color.orange;
        }
        else if (levelManager.par - stroke >= 3)
        {
            BirdText.text = "Albatross!!!";
            BirdScoreText.text = "+4000";
            BirdText.color = Color.red;
            BirdScoreText.color = Color.red;
        }
        else
        {
            BirdText.text = "Bogey";
            BirdScoreText.text = "+0";
            BirdText.color = Color.blue;
            BirdScoreText.color = Color.blue;
        }

    }
    public void RemoveBirdText()
    {
        BirdTextObject.SetActive(false);
    }

    public void AddGold(int goldToAdd)
    {
        gold += goldToAdd;
        UpdateGoldText();
    }
    public void UpdateGoldText()
    {
        if (goldText != null)
        {
            goldText.text = "Gold: " + gold;
        }
    }
    public void UpdateIncomeText(int incomeValue)
    {
        IncomeText.text = "Income: " + incomeValue;
    }
     public void UpdateBallStats(BallData ballData)
    {
        if (ballData == null)
        {
            Debug.LogError("Cannot display ball stats because the BallData is null.", this);
            return;
        }

        if (PowerText != null)
        {
            PowerText.text = "Power: " + ballData.power;
        }

        if (BouncinessText != null)
        {
            BouncinessText.text = "Bounciness: " + ballData.bounciness;
        }

        if (TractionText != null)
        {
            TractionText.text = "Traction: " + ballData.traction;
        }

        UpdateIncomeText(ballData.income);
}
}
