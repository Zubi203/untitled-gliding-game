using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public Vector3 CurrentVelocity;
    public string CurrentPlayerSpeed;
    public int MaxEnergy = 500;
    public float EnergyConsumptionRate = 40f;
    [SerializeField] private int numCellDivisons = 5;
    [SerializeField] private float energyGainRate = 5f;
    public float CurrentEnergy;
    public float minEnergyConsumed => MaxEnergy / numCellDivisons;
    private bool preserveBoost = false;
    private bool preserveVelocity = false;
    
    public void ResetEnergy()
    {
        if (preserveBoost)
        {
            preserveBoost = false;
            return;
        }

        CurrentEnergy = 0f;
    }

    public void ResetVelocity()
    {
        if (preserveVelocity)
        {
            preserveVelocity = false;
            return;
        }
        CurrentVelocity = Vector3.zero;
    }

    public void PreserveBoost()
    {
        preserveBoost = true;
    }

    public void PreserveVelocity()
    {
        preserveVelocity = true;
    }

    public void UpdateSpeed(Vector3 velocity)
    {
        CurrentVelocity = velocity;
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
