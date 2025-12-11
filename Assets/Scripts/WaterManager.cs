using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaterManager : MonoBehaviour
{
    [SerializeField] GameObject m_waterUI;
    [SerializeField] TextMeshProUGUI m_waterLevelText;
    private Slider m_waterSlider;
    [SerializeField] public int WaterLevel;


    private void Awake()
    {
        m_waterSlider = m_waterUI.GetComponent<Slider>();
    }

    private void Update()
    {
        m_waterLevelText.text = m_waterSlider.value.ToString();
        WaterLevel = (int)m_waterSlider.value;
    }
}
