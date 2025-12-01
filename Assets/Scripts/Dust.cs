using UnityEngine;
using UnityEngine.EventSystems;

public class Dust : MonoBehaviour, IPointerEnterHandler
{
    public GameObject dustParticle;

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale *= 0.8f;
        Instantiate(dustParticle, transform);
        if (transform.localScale.x < 0.3f)
        {
            AudioManager.Instance.PlaySFX("wipe");
            Destroy(gameObject);
        }
    }
}
