using System.Collections;
using System.Threading.Tasks;
using System.Transactions;
using Unity.VisualScripting;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public NPCInfo currentNPC;
    NPCInfo[] npcStorage;
    int npcTypeCount;
    [SerializeField] Transform startPosition;
    [SerializeField] Transform endPosition;
    [SerializeField] float moveSpeed = 1f;

    Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject storage = GameObject.FindGameObjectWithTag("NPCStorage");
        npcStorage = storage.GetComponentsInChildren<NPCInfo>(true);
        npcTypeCount = npcStorage.Length;
        Random.InitState(System.DateTime.Now.Millisecond);

        // just set the end position to be right above the start
        endPosition.position.Set(startPosition.position.x, endPosition.position.y, 0);

        // and now get the first npc
        currentNPC = npcStorage[Random.Range(0, npcTypeCount - 1)];
        currentNPC.transform.position = startPosition.position;

        GetComponent<AcceptDeclineButtons>().NPC = currentNPC;

        currentNPC.gameObject.SetActive(true);
        Vector3 newPosition = currentNPC.transform.position;
        newPosition = currentNPC.transform.position;
        while (currentNPC.transform.position.y <= endPosition.position.y)
        {
            newPosition.y += Time.deltaTime * moveSpeed;
            currentNPC.transform.position = newPosition;
        }
    }

    private void Update()
    {
        
    }

    public IEnumerator SpawnAndGetNPC(System.Action<NPCInfo> onComplete)
    {
        yield return StartCoroutine(MoveToStart());

        currentNPC.gameObject.SetActive(false);

        currentNPC = npcStorage[Random.Range(0, npcTypeCount)];
        currentNPC.transform.position = startPosition.position;

        currentNPC.gameObject.SetActive(true);

        yield return StartCoroutine(MoveToEnd());

        onComplete?.Invoke(currentNPC);
    }

    IEnumerator MoveToStart()
    {
        if (currentNPC != null)
        {
            Vector3 newPosition = currentNPC.transform.position;
            while (currentNPC.transform.position.y >= startPosition.position.y)
            {
                newPosition.y -= Time.deltaTime * moveSpeed;
                currentNPC.transform.position = newPosition;
                yield return null;
            }
        }
    }



    IEnumerator MoveToEnd()
    {
        Vector3 newPosition = currentNPC.transform.position;
        while (currentNPC.transform.position.y <= endPosition.position.y)
        {
            newPosition.y += Time.deltaTime * moveSpeed;
            currentNPC.transform.position = newPosition;
            yield return null;
        }
    }

}
