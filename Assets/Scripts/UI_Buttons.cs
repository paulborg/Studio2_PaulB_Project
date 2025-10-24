using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Buttons : MonoBehaviour
{
    public QTEManager qteManager;

    public void RunReaction()
    {
        StartCoroutine(DelayedReactionStart());
    }

    IEnumerator DelayedReactionStart()
    {
        yield return new WaitForSeconds(Random.Range(1f, 3f));

        qteManager.StartQTE(QTEType.Reaction);
    }

    public void RunHold()
    {
        qteManager.StartQTE(QTEType.Hold);
    }

    public void RunMash()
    {
        qteManager.StartQTE(QTEType.Mash);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
