using UnityEngine;
using UnityEngine.UI;

public class WireNode : MonoBehaviour
{
    public string wireID;
    public Image wireImage;
    public bool isRightSide;

    [HideInInspector] public bool isConnected = false;
}
