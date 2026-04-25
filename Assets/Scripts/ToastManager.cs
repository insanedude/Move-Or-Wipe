using System;
using UnityEngine;
using TMPro;
using System.Collections;

public class ToastManager : MonoBehaviour
{
    public static ToastManager instance;
    public GameObject toastPanel;
    public TMP_Text toastText;
    public float duration = 2f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void ShowToast(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowToastCoroutine(message));
    }

    private IEnumerator ShowToastCoroutine(string message)
    {
        toastText.text = message;
        toastPanel.SetActive(true);
        yield return new WaitForSeconds(duration);
        toastPanel.SetActive(false);
    }
}