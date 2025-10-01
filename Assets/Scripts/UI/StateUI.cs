using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StateUI : MonoBehaviour
{
   

    [SerializeField] TextMeshProUGUI state;
    [SerializeField] GameObject SpeedLeft;
    [SerializeField] GameObject SpeedRight;
    [SerializeField] GameObject SpeedUp;
    [SerializeField] GameObject SpeedDown;
    [SerializeField] Image fuelFill;

    private void Start()
    {
       
    }
    private void Update()
    {
        UpdateState();
      
    }

    
    void UpdateState()
    {
        SpeedLeft.SetActive(Lander.Ins.GetSpeedX() < 0);
        SpeedRight.SetActive(Lander.Ins.GetSpeedX() > 0);
        SpeedUp.SetActive(Lander.Ins.GetSpeedY() > 0);
        SpeedDown.SetActive(Lander.Ins.GetSpeedY() < 0);
        state.text = GameManager.Ins.GetLevel() +"\n"
                    + GameManager.Ins.Score + "\n"
                    + GameManager.Ins.GetTime().ToString("F2") + "\n"
                    + Mathf.Abs(Mathf.RoundToInt(Lander.Ins.GetSpeedX() * 10f)) + "\n"
                    + Mathf.Abs(Mathf.RoundToInt(Lander.Ins.GetSpeedY() * 10f));
        float fill = Lander.Ins.GetFuelAmountNormalize();
        fuelFill.fillAmount = fill;
        fuelFill.color = Color.Lerp(Color.red, Color.green, fill);
    }

    
}
