using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherAPIManager : MonoBehaviour
{
    public static WeatherAPIManager Instance;

    public WeatherState realWeather = WeatherState.Sun;

    [Header("Kuala Lumpur Coordinates:")]
    public float latitude = 3.1390f; //3.1390f
    public float longitude = 101.6869f; //101.6869f

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(GetRealWeather());
    }

    IEnumerator GetRealWeather()
    {
        string url =
            $"https://api.open-meteo.com/v1/forecast?" +
            $"latitude={latitude}&longitude={longitude}" +
            $"&current=rain,cloud_cover";

        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                Debug.Log("Open-Meteo JSON = " + json);

                OpenMeteoResponse data = JsonUtility.FromJson<OpenMeteoResponse>(json);

                float rain = data.current.rain;
                float cloud = data.current.cloud_cover;

                realWeather = ConvertWeather(rain, cloud);

                Debug.Log("Real Weather = " + realWeather);
            }
            else
            {
                Debug.Log("Weather API Error = " + www.error);
            }
        }
    }

    WeatherState ConvertWeather(float rain, float cloud)
    {
        if (rain > 0.1f) return WeatherState.Rain;
        if (cloud > 60f) return WeatherState.Cloud;
        return WeatherState.Sun;
    }
}

[System.Serializable]
public class OpenMeteoResponse
{
    public OpenMeteoCurrent current;
}

[System.Serializable]
public class OpenMeteoCurrent
{
    public float rain;
    public float cloud_cover;
}
