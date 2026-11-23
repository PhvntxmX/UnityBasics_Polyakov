using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public TMP_Text statusText;
    public Slider healthSlider;
    public Toggle invincibleToggle;
    public GameObject player;

    private int clickCount = 0;

    public void OnButtonClick()
    {
        clickCount++;
        statusText.text = "Кнопка нажата " + clickCount + " раз";
        // Меняем цвет куба при каждом третьем нажатии
        if (clickCount % 3 == 0)
        {
            Renderer rend = player.GetComponent<Renderer>();
            rend.material.color = Color.yellow;
        }
    }

    public void OnSliderChanged(float value)
    {
        statusText.text = "Здоровье: " + value;
    }

    public void OnToggleChanged(bool isOn)
    {
        if (isOn)
            statusText.text = "Режим неуязвимости ВКЛЮЧЁН";
        else
            statusText.text = "Режим неуязвимости ВЫКЛЮЧЕН";
    }
}