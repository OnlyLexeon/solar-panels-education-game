using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum WeatherState { Sun, Cloud, Rain, Night }
public class WeatherSimulation : MonoBehaviour
{
    public WeatherState currentWeather = WeatherState.Sun;
    public List<WeatherState> forecast = new List<WeatherState>(); // Upcoming

    public GameObject sunny, cloudy, rainy, night;    
    public List<Image> arrows; 

    private float slotDuration = 15f; // 1 minute per weather slot
    public int currentSlot = 0;
    public float nextChangeTime = 0f;

    public void UpdateWeather(float gameTime)
    {
        
        // First day setup
        if (forecast.Count == 0) {
            GenerateForecast();
            currentSlot = 0;
            currentWeather = forecast[currentSlot]; // initialize
            nextChangeTime = gameTime + slotDuration;
            ActiveCurrentWeather();
            return;
        }
            
        
        // Change weather when slot time passes
        if (gameTime >= nextChangeTime)
        {
            currentSlot++;
            TutorialScript.Instance.ShowWeatherTip();

            // If finished all slots -> new day, regenerate forecast
            if (currentSlot >= forecast.Count)
            {
                GenerateForecast();
                currentSlot = 0;
            }
            currentWeather = forecast[currentSlot];
            ActiveCurrentWeather();
            Debug.Log($"Weather changed to: {currentWeather} in slot {currentSlot}");
            nextChangeTime += slotDuration;
        }

        for (int i = 0; i < arrows.Count; i++)
        {
            // Only show arrow for the active weather slot
            arrows[i].enabled = (i == currentSlot);
        }
    }

    void GenerateForecast()
    {
        forecast.Clear();

        //first slot = random
        forecast.Add((WeatherState)Random.Range(0, 3));

        //real-life weather
        forecast.Add(WeatherAPIManager.Instance.realWeather);
        Debug.Log($"Real-life Weather is {WeatherAPIManager.Instance.realWeather.ToString()}");

        //random again
        forecast.Add((WeatherState)Random.Range(0, 3));

        //always night
        forecast.Add(WeatherState.Night);
    }

    public void ActiveCurrentWeather()
    {
        AudioManager.Instance.StopLoopSFX();
        switch (currentWeather)
        {
            case WeatherState.Sun: 
                sunny.SetActive(true);
                cloudy.SetActive(false);
                rainy.SetActive(false);
                night.SetActive(false);
                break;
            case WeatherState.Cloud: 
                sunny.SetActive(false);
                cloudy.SetActive(true);
                rainy.SetActive(false);
                night.SetActive(false);
                break;
            case WeatherState.Rain: 
                sunny.SetActive(false);
                cloudy.SetActive(false);
                rainy.SetActive(true);
                night.SetActive(false);
                AudioManager.Instance.PlayLoopSFX("rain");
                break;
            case WeatherState.Night: 
                sunny.SetActive(false);
                cloudy.SetActive(false);
                rainy.SetActive(false);
                night.SetActive(true);
                break;
        }
    }
}
