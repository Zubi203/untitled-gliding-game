using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

public class LoadingScreenManager : Service
{
    #region Service
    void Awake()
    {
        RegisterToServiceLocator(this);
    }

    void OnDestroy()
    {
        UnregisterFromServiceLocator<UIManager>();
    }

    #endregion
    public enum LoadingType
    {
        Fade,
        Twirl,
        SweepUp,
    }

    [SerializeField] private Dictionary<LoadingType, LoadingScreen> loadingTransitions = new Dictionary<LoadingType, LoadingScreen>
    {
        {LoadingType.Fade, null},
        {LoadingType.Twirl, null},
        {LoadingType.SweepUp, null},
    };
    private LoadingType currentLoadingType = LoadingType.Fade;

    public void SetLoadingTransition(LoadingType type)
    {
        currentLoadingType = type;
    }

    public LoadingScreen GetLoadingTransition()
    {
        return loadingTransitions[currentLoadingType];
    }
}
