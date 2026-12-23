using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddHealth : MonoBehaviour, IHealthModifier
{
    // Start is called before the first frame update
    public float addValue = 10f;
    public AudioClip AHAudio;
    public float GetValue()
    {
        return addValue;
    }
    public bool IsHeal()
    {
        return true;
    }
    public AudioClip Audio()
    {
        return AHAudio;
    }
}
