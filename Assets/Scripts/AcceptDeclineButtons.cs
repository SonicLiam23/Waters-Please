using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class AcceptDeclineButtons : MonoBehaviour
{
    NPCManager manager;
    [HideInInspector] public NPCInfo NPC;
    bool canPress;
    // some sort of game manager here, deciding win/lose state and such
    [Header("ID")]
    [SerializeField] TextMeshProUGUI IDCompanyName;
    [SerializeField] TextMeshProUGUI IDName;
    [SerializeField] TextMeshProUGUI IDBirthDate;
    [SerializeField] TextMeshProUGUI IDExpireDate;
    [Header("Request form")]
    [SerializeField] TextMeshProUGUI RequestDate;
    [SerializeField] TextMeshProUGUI RequestedBy;
    [SerializeField] TextMeshProUGUI PhoneNumber;
    [SerializeField] TextMeshProUGUI Email;
    [SerializeField] TextMeshProUGUI AccNumber;
    [SerializeField] TextMeshProUGUI AgencyName;
    [SerializeField] TextMeshProUGUI Reason;
    [SerializeField] TextMeshProUGUI SignedBy;
    [SerializeField] TextMeshProUGUI SignedDate;
    [Header("Previous Requests form")]
    [SerializeField] TextMeshProUGUI[] PrevReqDates;
    [SerializeField] TextMeshProUGUI[] PrevReqReasons;



    private void Start()
    {
        manager = GetComponent<NPCManager>();
        StartCoroutine(NextNPC());
    }

    #region BUTTON FUNCTIONALITY
    public void OnAccept()
    {
        if (!canPress) return;

        if (NPC.ShouldDecline)
        {
            // do bad stuff
        }


        StartCoroutine(NextNPC());

    }

    public void OnDecline()
    {
        if (!canPress) return;
        StartCoroutine(NextNPC());
    }
    #endregion
    private IEnumerator NextNPC()
    {
        canPress = false;
        NPCInfo npcTemp = null;
        yield return StartCoroutine(manager.SpawnAndGetNPC(result => npcTemp = result));
        NPC = npcTemp;

        IDCompanyName.text = NPC.IDCard.CompanyName;
        IDName.text = NPC.IDCard.Name;
        IDBirthDate.text = NPC.IDCard.BirthDate.ToString();
        IDExpireDate.text = NPC.IDCard.ExpireDate.ToString();

        RequestDate.text = NPC.RequestForm.RequestDate.ToString();
        RequestedBy.text = NPC.RequestForm.RequestedBy;
        PhoneNumber.text = NPC.RequestForm.PhoneNumber;
        Email.text = NPC.RequestForm.Email;
        AccNumber.text = NPC.RequestForm.AccountNumber;
        AgencyName.text = NPC.RequestForm.AgencyName;
        Reason.text = NPC.RequestForm.RequestReason;
        SignedBy.text = NPC.RequestForm.SignedBy;
        SignedDate.text = NPC.RequestForm.SignedDate.ToString();

        for (int i = 0; i < NPC.PrevRequests.PreviousRequests.Length; ++i)
        {
            if (i < NPC.PrevRequests.PreviousRequests.Length)
            {
                PrevReq thisReq = NPC.PrevRequests.PreviousRequests[i];
                string infoText;
                infoText = thisReq.date.ToString() + " - " + thisReq.amount.ToString() + " - " + (thisReq.accepted ? "Accepted" : "Denied"); 
                PrevReqDates[i].text = infoText;
                PrevReqReasons[i].text = thisReq.reason;
            }
            else
            {
                PrevReqDates[i].text = "";
                PrevReqReasons[i].text = "";
            }
        }

            canPress = true;
    }
}
