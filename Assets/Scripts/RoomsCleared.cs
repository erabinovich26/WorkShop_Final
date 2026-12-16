using UnityEngine;
using TMPro;

public class RoomsCleared : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<TMP_Text>().text = "Rooms cleared: " + PlayerStatsHolder.roomsClearedReal;   
    }
}
