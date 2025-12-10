using UnityEngine;

public class NPCInfo : MonoBehaviour
{
    public bool ShouldDecline;
    public uint WaterRequirement;
    public NPCID IDCard;
    public NPCRequestForm RequestForm;
    public NPCPrevRequests PrevRequests;


    private void OnValidate()
    {
        if (PrevRequests.PreviousRequests.Length > 5)
        {
            System.Array.Resize(ref PrevRequests.PreviousRequests, 5);
        }
    }
}
