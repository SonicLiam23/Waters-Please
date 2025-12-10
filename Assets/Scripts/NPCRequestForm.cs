using UnityEngine;

[System.Serializable]
public class NPCRequestForm
{
    public Date RequestDate;
    public string RequestedBy;
    public string PhoneNumber;
    public string Email;
    public string AccountNumber;
    public string AgencyName;
    [TextArea(1, 3)]
    public string RequestReason;
    public string SignedBy;
    public Date SignedDate;
}
