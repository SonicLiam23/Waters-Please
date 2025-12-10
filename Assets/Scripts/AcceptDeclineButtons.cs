using System;
using UnityEngine;

public class AcceptDeclineButtons : MonoBehaviour
{
    NPCManager manager;
    [HideInInspector] public NPCInfo NPC;
    bool canPress;
    // some sort of game manager here, deciding win/lose state and such

    private void Start()
    {
        manager = GetComponent<NPCManager>();
        canPress = true;
    }

    public async void OnAccept()
    {
        if (canPress)
        {
            canPress = false;



            NPC = await manager.SpawnAndGetNPC();
            canPress = true;
        }

    }

    public async void OnDecline()
    {
        if (canPress)
        {
            canPress = false;



            NPC = await manager.SpawnAndGetNPC();
            canPress = true;
        }
    }

}
