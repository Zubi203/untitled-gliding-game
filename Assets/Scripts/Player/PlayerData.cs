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
    
    public void ResetEnergy()
    {
        CurrentEnergy = 0f;
    }

    public void UpdateSpeed(Vector3 velocity)
    {
        int speed = (int)velocity.magnitude;
        CurrentPlayerSpeed = speed.ToString() + " m/s";
    }

    public void ConsumeEnergy()
    {
        CurrentEnergy -= Time.deltaTime * EnergyConsumptionRate;
        CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0, MaxEnergy);
    }

    public void GainEnergy()
    {
        CurrentEnergy += Time.deltaTime * energyGainRate;
        CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0, MaxEnergy);
    }
    
}
