using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class UIPromptManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject qteUI;
    public Text promptText;
    public Image timerBar;
    public Text feedbackText;
    public Image holdProgressBar;
    public Image mashProgressBar;


    public void ShowPrompt(string keyText)
    {
        qteUI.SetActive(true);
        promptText.text = keyText;
    }

    public void SetPromptText(string text)
    {
        if (promptText != null)
        {
            promptText.text = text;
        }
    }


    public void HidePrompt()
    {
        qteUI.SetActive(false);
    }

    public void UpdateHoldBar(float progress)
    {
        if (holdProgressBar != null)
        {
            holdProgressBar.fillAmount = Mathf.Clamp01(progress);
        }
    }

    public void UpdateMashBar(float progress)
    {
        if (holdProgressBar != null)
        {
            holdProgressBar.fillAmount = Mathf.Clamp01(progress);
        }
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
