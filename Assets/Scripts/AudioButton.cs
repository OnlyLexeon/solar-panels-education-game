using UnityEngine;

public class AudioButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void playSound(string audio_name)
    {
        AudioManager.Instance.PlaySFX(audio_name);
    }

}
