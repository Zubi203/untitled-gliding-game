using SaveAndLoadSystem;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ScoreData", menuName = "Scriptable Objects/ScoreData")]
public class ScoreData : ScriptableObject, ISaveable<ScoreSaveData>
{
    public UnityEvent<int> TotalScoreChanged;
    public UnityEvent<int> ScorePoolChanged;
    private int _currentScore;
    private int _scorePool;
    public int BaseScoreGain = 10;
    public int CurrentScore => _currentScore;
    public int ScorePool => _scorePool;
    public string CurrentScoreDisplay;
    public string ScorePoolDisplay;
    public ScoreSaveData scoreRecords;
    private bool preserveScore = false;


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
