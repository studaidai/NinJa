using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubHealth : MonoBehaviour, IHealthModifier
{
    public float subValue = 15;
    public AudioClip SUBAudio;
    public AudioClip Audio()
    {
        return SUBAudio;
    }
    public float GetValue()
    {
        return subValue;
    }
    public bool IsHeal() { return false; }
}
