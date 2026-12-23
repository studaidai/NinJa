using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class HPBarControl : MonoBehaviour
{
    public Image Bar;
    
    public static HPBarControl instance { get ; set; }

    private void Awake()
    {
        instance = this;
    }
    public void UpdateBar(float curAmount,float maxAmount)
    {
        Bar.fillAmount = curAmount / maxAmount;
    }
}
