using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public enum QTEType { Reaction, Hold, Mash, Sequence, Rhythm } // Enumerator for switching between different QTE types

public class QTEManager : MonoBehaviour
{
    [Header("General Manager Variables")]
    public UIPromptManager uiManager;
    public QTEType currentType = QTEType.Reaction; // Enum Variable for referencing the desired QTE type
    public bool isActive = false;
    public float timeLimit = 2f;        // For setting the timer length 
    public float timer = 0f;

    [Header("Input Prompt Variables")]
    public KeyCode currentKey;
   // public Text promptText;
   // public Text feedbackText;

    private KeyCode[] possibleKeys = { KeyCode.E, KeyCode.Q, KeyCode.F };

    [Header("Reaction-Type Variables")]
    public bool hasSucceeded = false;

    [Header("Hold-Type Variables")]
    public bool isHolding = false;
    public float holdDuration = 2f;     // For setting the required hold duration
    public float holdTimer = 0f;        // For tracking how long player has been holding

    [Header("Mash-Type Variables")]
    public float mashProgress = 0f;     // Value for current progress toward success
    public float mashTarget = 100f;     // Required value for success
    public float mashIncrement = 10f;   // How much each tap during mash increases progress
    public float mashDecayRate = 15f;   // How quickly progress will decay

    void Start()
    {
        //StartQTE();
        //Debug.Log("QTE START - Prompt Key" + currentKey);
        //feedbackText.text = "Feedback!";
    }

    void Update()
    {
        if (!isActive)
        {
            return;
        }

        switch (currentType)
        {
            case QTEType.Reaction:
                CheckReaction();
                break;

            case QTEType.Hold:
                CheckHold();
                break;

            case QTEType.Mash:
                CheckMash();
                break;

            case QTEType.Sequence:
                CheckSequence();
                break;

            case QTEType.Rhythm:
                CheckRhythm();
                break;
        }

        void CheckReaction()
        {
            timer -= Time.deltaTime;

            if (Input.GetKeyDown(currentKey))
            {
                WinQTE();
            }

            else if (timer <= 0f)
            {
                FailQTE();
            }
        }
        
        void CheckHold()
        {
            timer -= Time.deltaTime;
            uiManager.UpdateHoldBar(holdTimer / holdDuration);

            // Tracking how long player holds. Call WinQTE() once reaching required hold time //
            if (Input.GetKey(currentKey))
            {
                holdTimer += Time.deltaTime;

                if (holdTimer >= holdDuration)
                {
                    WinQTE();
                }
            }

            // Hold time resets to 0 if input is released //
            else
            {
                holdTimer = 0f;
            }

            if (timer <= 0f && !hasSucceeded)
            {
                FailQTE();
            }
        }

        void CheckMash()
        {
            timer -= Time.deltaTime;
            uiManager.UpdateMashBar(mashProgress / mashTarget);

            // Decay Progress Over Time //
            mashProgress -= mashDecayRate * Time.deltaTime;
            mashProgress = Mathf.Clamp(mashProgress, 0f, mashTarget);

            // Increase Progress With Input Taps //
            if (Input.GetKeyDown(currentKey))
            {
                mashProgress += mashIncrement;
                mashProgress = Mathf.Clamp(mashProgress, 0f, mashTarget);
            }

            // Win & Fail Conditions //
            if (mashProgress >= mashTarget)
            {
                WinQTE();
            }

            if (timer <= 0f && !hasSucceeded)
            {
                FailQTE();
            }
        }

        void CheckSequence()
        {

        }

        void CheckRhythm()
        {

        }

    }

    public void StartQTE(QTEType type)
    {
        isActive = true;
        hasSucceeded = false;
        currentType = type;
        timer = timeLimit;
        holdTimer = 0f;
        mashProgress = 0f;

        currentKey = possibleKeys[Random.Range(0, possibleKeys.Length)];
        uiManager.ShowPrompt(currentKey.ToString());

    }

    void WinQTE()
    {
        isActive = false;
        uiManager.HidePrompt();
        //feedbackText.text = "QTE Passed!";
    }

    void FailQTE()
    {
        isActive = false;
        //feedbackText.text = "QTE Failed!";
        uiManager.HidePrompt();
    }
}




#region // -- First iteration of QTEManager. Reaction-type only -- //

//public class QTEManager : MonoBehaviour
//{

//    public bool isActive = false;
//    public bool hasSucceeded = false;

//    public float timer = 0f;
//    public float timeLimit = 2f;

//    public KeyCode currentKey;
//    public Text promptText;
//    public Text feedbackText;

//    private KeyCode[] possibleKeys = { KeyCode.E, KeyCode.Q, KeyCode.Space };

//    void Start()
//    {
//        StartQTE();
//        Debug.Log("QTE START - Prompt Key" + currentKey);
//        feedbackText.text = "Feedback!";
//    }

//    void Update()
//    {
//        // -- QTE Reset testing -- //
//        if (Input.GetKeyDown(KeyCode.R))
//        {
//            feedbackText.text = "Feedback";
//            promptText.text = "Prompt";
//            StartQTE();
//        }

//        if (!isActive)
//        {
//            return;
//        }

//        timer -= Time.deltaTime;

//        if (timer <= 0f)
//        {
//            FailQTE();
//        }

//        if (Input.GetKeyDown(currentKey))
//        {
//            WinQTE();
//        }

//    }

//    void StartQTE()
//    {
//        isActive = true;
//        hasSucceeded = false;
//        timer = timeLimit;

//        currentKey = possibleKeys[Random.Range(0, possibleKeys.Length)];
//        promptText.text = "[" + currentKey.ToString() + "]";
//    }

//    void WinQTE()
//    {
//        isActive = false;
//        feedbackText.text = "QTE Passed!";
//    }

//    void FailQTE()
//    {
//        isActive = false;
//        feedbackText.text = "QTE Failed!";
//    }
//}

#endregion