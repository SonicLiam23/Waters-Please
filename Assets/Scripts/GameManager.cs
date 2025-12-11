using NUnit.Framework.Internal.Filters;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Start values")]
    [Tooltip("Starting and max happiness")]
    [SerializeField] int maxHappiness;
    [Tooltip("Personally I dont want a 'max water level', so this is just the starting")]
    [SerializeField] int startWaterLevel;

    [Header("Current values! (cant edit outside play mode)")]
    [SerializeField] int happiness;
    [SerializeField] public int waterlevel;

    
    private void OnValidate()
    {
#if UNITY_EDITOR
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (maxHappiness <= 0)
        {
            maxHappiness = 1;
        }
        if (startWaterLevel <= 0)
        {
            startWaterLevel = 1;
        }
        happiness = maxHappiness;
        waterlevel = startWaterLevel;
#endif 
    }

    public void AddHappiness(int value)
    {
        happiness = Mathf.Min(happiness + value, maxHappiness);

        if (happiness <= 0)
        {
            Debug.Log("YOU LOST BECAUSE OF HAPPINESS");
        }
    }

    public void AddWater(int value)
    {
        waterlevel += value;

        if (waterlevel <= 0)
        {
            Debug.Log("YOU LOST BECAUSE OF WATER");
        }
    }

}
