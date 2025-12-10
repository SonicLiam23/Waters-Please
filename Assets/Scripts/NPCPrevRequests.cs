using UnityEngine;
[System.Serializable]
public struct PrevReq
{
    public Date date;
    public int amount;
    public bool accepted;
    public string reason;

}



[System.Serializable]
public class NPCPrevRequests
{
    public PrevReq[] PreviousRequests;

}
