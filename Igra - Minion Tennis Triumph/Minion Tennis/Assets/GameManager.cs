using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static string playerName;

    void Awake()
    {
        DontDestroyOnLoad(gameObject); // Prevent this object from being destroyed on scene load
    }
}
