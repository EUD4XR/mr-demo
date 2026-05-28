using System;
using System.Collections;
using System.Collections.Generic;
using ECARules4All_DLL;
using ECARules4All_DLL.Logger;
using ECARules4All_DLL.SmartHomeHubClients;
using ECARules4All_DLL.SmartHomeHubClients.Clients;
using ECARules4All_DLL.Utils;
using Newtonsoft.Json;
using Serilog;
using UnityEngine;
using UnityEngine.Networking;


[RequireComponent(typeof(IotDeviceManager))]
public class HomeAssistantUnityIntegration : Singleton<HomeAssistantUnityIntegration>
{
    // public string filename = "HASS-Settings.json";

    public APIServer apiServer;

    private HASS_Settings settings;

    private AbstractClient<HomeAssistantClient> hassClient;
    
    private string path;

    private bool isStarted = false;
    public bool IsStarted => isStarted;

    public Dictionary<string, string> automations = new Dictionary<string, string>();

    protected override void OnAwake()
    {
        Debug.Log("[HomeAssistantUnityIntegration OnAwake] start");
        base.OnAwake();

        StartCoroutine(OnSettingsAvailable());
        Debug.Log("[HomeAssistantUnityIntegration OnAwake] end");
    }

    IEnumerator OnSettingsAvailable()
    {
        yield return new WaitUntil(() => DualChatbotServerSettings.Instance.IsInitialized);

        // seq settings
        var seqSettings = DualChatbotServerSettings.Instance.GetSettings_SEQ();
        LoggingOptions opt = new LoggingOptions
        {
            LogFilePath = "logs/ecarules4all-logs.txt",
            SeqUrlToken = new SeqUrlToken(seqSettings.url, seqSettings.apiKey)
        };
        RuleEngine.ApplyLoggingOptions(opt);

        // hass settings
        this.settings = DualChatbotServerSettings.Instance.GetSettings_HASS();

        if (this.settings == null)
            throw new Exception("Home Assistant settings are null.");

        if (string.IsNullOrEmpty(this.settings.token))
            throw new Exception("Home Assistant URL or token are not set in the settings.");

        if (string.IsNullOrEmpty(this.settings.url))
            throw new Exception("Home Assistant URL or token are not set in the settings.");


        if (!this.settings.url.EndsWith("/"))
        {
            this.settings.url += "/";
        }

        Debug.unityLogger.logEnabled = settings.doLog;
        Log.Information($"[HomeAssistantUnityIntegration - OnSettingsAvailable] HASS URL from settings: {settings.url}");
        
        hassClient = AbstractClient<HomeAssistantClient>.GetInstance();
        hassClient.url = settings.url;
        hassClient.token = settings.token;
        RuleEngine.GetInstance().AddClient(hassClient);
        
        apiServer = new APIServer(8080);
        
        apiServer.ActionUpdate += ((HomeAssistantClient)hassClient).ReceivedUpdateHandler;
        this.isStarted = true;
    }
    
    public AbstractClient<HomeAssistantClient> GetHassClient() => hassClient;
    
    private string GetTokenSafe()
    {
        var serverToken = HomeAssistantUnityIntegration.Instance.settings.token;
        if (string.IsNullOrEmpty(serverToken))
        {
            throw new Exception("Home Assistant URL is not set in the settings.");
        }

        return serverToken;
    }

    private void OnDisable()
    {
        if (isStarted)
        {
            CloseServer();
            isStarted = false;
        }
    }

    private void OnDestroy()
    {
        CloseServer();
    }

    private void CloseServer()
    {
        if (apiServer != null)
        {
            apiServer.Stop();
        }
    }
    
    //region Endpoints
    public IEnumerator EndpointUtils_Update_IotDevice_Visibility(
        (string sensor_name, (float x, float y, float z) position, bool isInsideCamera) payload,
        System.Action onErrorCallback, System.Action onSuccessCallback)
    {
        const string endpoint = "api/eud4xr/update_iotdevice_visibility_from_unity";
        string url = this.settings.url + endpoint;

        // Create the JSON payload
        var jsonPayload = new
        {
            sensor_name = payload.sensor_name,
            position = new
            {
                x = payload.position.x,
                y = payload.position.y,
                z = payload.position.z
            },
            isInsideCamera = payload.isInsideCamera
        };
        string jsonString = JsonConvert.SerializeObject(jsonPayload, Formatting.Indented, new JsonSerializerSettings()
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        });

        // Create the UnityWebRequest
        UnityWebRequest uwr = new UnityWebRequest(url, "POST");
        byte[] jsonToSend = System.Text.Encoding.UTF8.GetBytes(jsonString);

        // Use UploadHandlerRaw for sending the JSON payload
        uwr.uploadHandler = new UploadHandlerRaw(jsonToSend);
        uwr.SetRequestHeader("Content-Type", "application/json");
        uwr.SetRequestHeader("Authorization", "Bearer " + this.GetTokenSafe());

        // Send the request
        yield return uwr.SendWebRequest();

        if (uwr.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[IotDevice] Error in Updating {gameObject.name}: {uwr.error}");
            onErrorCallback?.Invoke();
        }
        else
        {
            onSuccessCallback?.Invoke();
        }
    }

    public IEnumerator EndpointUtils_Get_IotDevices_Capabilities(System.Action<string> onSuccessCallback)
    {
        yield return new WaitUntil(() => this.isStarted);
        const string endpoint = "api/eud4xr/list_real_objects_capabilities";
        string url = this.settings.url + endpoint;

        yield return UnityWebRequestUtils.GET_JSON(url, this.GetTokenSafe(), onSuccessCallback);
    }
}
