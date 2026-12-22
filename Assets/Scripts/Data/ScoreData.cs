using SaveAndLoadSystem;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ScoreData", menuName = "Scriptable Objects/ScoreData")]
public class ScoreData : ScriptableObject, ISaveable<ScoreSaveData>
{
    [Header("Events")]
    public UnityEvent<int> TotalScoreChanged;
    public UnityEvent<int> ScorePoolChanged;

    [Header("Score")]
    private int _currentScore;
    private int _scorePool;
    public int BaseScoreGain = 10;
    public int CurrentScore => _currentScore;
    public int ScorePool => _scorePool;
    public string CurrentScoreDisplay;
    public string ScorePoolDisplay;
    public ScoreSaveData scoreRecords;
    private bool preserveScore = false;

    [Header("Time")]
    public string CurrentTimeDisplay;
    private float timeInSeconds;

    #region Score Methods
    public void ChangeTotalScore(int amount)
    {
        _currentScore += amount;
        TotalScoreChanged?.Invoke(_currentScore);
        CurrentScoreDisplay = _currentScore.ToString();

        if (_currentScore > scoreRecords.highestScore)
        {
            scoreRecords.highestScore = _currentScore;
        }
    } 

    public void ResetTotalScore()
    {
        if (preserveScore)
        {
            preserveScore = false;
            return;
        }

        ChangeTotalScore(-_currentScore);
    } 

    public void PreserveCurrentScore()
    {
        preserveScore = true;
    }

    public void ChangeScorePool(int amount)
    {
        _scorePool += amount;
        ScorePoolChanged?.Invoke(_scorePool);
        ScorePoolDisplay = (_scorePool > 0) ? string.Format("+" + _scorePool) : "";

        if (_scorePool > scoreRecords.highestCombo)
        {
            scoreRecords.highestCombo = _scorePool;
        }
    } 

    public void ResetScorePool()
    {
        ChangeScorePool(-_scorePool);
    } 

    public void AddPoolToTotal()
    {
        ChangeTotalScore(_scorePool);
        ResetScorePool();
    }
    #endregion

    #region Time Methods
    public void IncrementTimer()
    {
        timeInSeconds += Time.deltaTime;
        UpdateTimeDisplay();
    }
    public void ResetTimer()
    {
        timeInSeconds = 0;
        UpdateTimeDisplay();
    }
    private void UpdateTimeDisplay()
    {
        int minutes = (int)Mathf.Floor(timeInSeconds / 60);
        int seconds = (int)timeInSeconds % 60;
        int milliseconds = (int)((timeInSeconds * 100) % 100);
        CurrentTimeDisplay = string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }
    #endregion

    public void Save(ref ScoreSaveData data)
    {
        data.highestScore = scoreRecords.highestScore;
        data.highestCombo = scoreRecords.highestCombo;
    }

    public void Load(ScoreSaveData data)
    {
        scoreRecords.highestScore = data.highestScore;
        scoreRecords.highestCombo = data.highestCombo;
    }

}

[System.Serializable]
public struct ScoreSaveData
{
    public int highestScore;
    public int highestCombo;
}
