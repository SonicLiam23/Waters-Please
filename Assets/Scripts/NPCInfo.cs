using UnityEngine;

public class NPCInfo : MonoBehaviour
{
    public bool ShouldDecline;
    public int WaterRequirement;
    public NPCID IDCard;
    public NPCRequestForm RequestForm;
    public NPCPrevRequests PrevRequests;


    private void OnValidate()
    {
        if (WaterRequirement < 0)
        {
            WaterRequirement = 0;
        }

        if (PrevRequests.PreviousRequests.Length > 5)
        {
            System.Array.Resize(ref PrevRequests.PreviousRequests, 5);
        }
    }
}
