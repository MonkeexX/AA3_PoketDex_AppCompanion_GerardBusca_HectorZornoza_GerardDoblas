using System;
using Unity.Services.Core;
using UnityEngine;

public class ServiceManager : MonoBehaviour
{
    public static ServiceManager _SERVICE_MANAGER;

    //public AnalyticsService Analytics { get; private set; }

    private async void Awake()
    {
        if (_SERVICE_MANAGER != null && _SERVICE_MANAGER != this)
        {
            Destroy(this.gameObject);
        }

        else
        {
            _SERVICE_MANAGER = this;
            DontDestroyOnLoad(gameObject);

            try
            {
                Debug.Log("[Services] Inicializando Unity Services...");
                await UnityServices.InitializeAsync();
                Debug.Log($"[Services] Unity Services inicilizado. Estado: {UnityServices.State}");

                //Analytics = new AnalyticsService();
            }
            catch (Exception e)
            {
                Debug.LogError("Error inicilizando Unity Services");
                Debug.LogException(e);
            }
        }
    }
}
