using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public string CurrentPlayerSpeed;
    public int MaxEnergy = 500;
    public float EnergyConsumptionRate = 40f;
    [SerializeField] private int numCellDivisons = 5;
    [SerializeField] private float energyGainRate = 5f;
    public float CurrentEnergy;
    public float minEnergyConsumed => MaxEnergy / numCellDivisons;

    //temporary for testing purposes
    private bool infiniteBoost = false;
    
    public void ResetEnergy()
    {
        CurrentEnergy = 0.3f * MaxEnergy;
        infiniteBoost = false;
    }

    public void UpdateSpeed(Vector3 velocity)
    {
        int speed = (int)velocity.magnitude;
        CurrentPlayerSpeed = speed.ToString() + " m/s";
    }

    public void ConsumeEnergy()
    {
        if (infiniteBoost) return;
        CurrentEnergy -= Time.deltaTime * EnergyConsumptionRate;
        CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0, MaxEnergy);
    }

    public void GainEnergy(float multiplier = 1)
    {
        CurrentEnergy += Time.deltaTime * energyGainRate * multiplier;
        CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0, MaxEnergy);
    }

    public void GainEnergyPercent(float percent)
    {
        CurrentEnergy += percent * MaxEnergy;
        CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0, MaxEnergy);
    }

    public void ToggleInfiniteBoost()
    {
        if (infiniteBoost)
        {
            infiniteBoost = false;
        }
        else
        {
            infiniteBoost = true;
            CurrentEnergy = MaxEnergy;
        }
    }
    
}
