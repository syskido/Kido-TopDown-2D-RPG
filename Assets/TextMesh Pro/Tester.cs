using UnityEngine;

public class Tester : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vibrator.Vibrate();
        Vibrator.Vibrate(1000);
    }


}
