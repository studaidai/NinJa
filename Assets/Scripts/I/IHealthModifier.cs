using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHealthModifier
{
    float GetValue();
    bool IsHeal();
    AudioClip Audio();
}
