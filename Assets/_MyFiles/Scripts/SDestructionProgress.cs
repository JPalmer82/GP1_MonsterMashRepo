using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SDestructionProgress : MonoBehaviour
{
    [SerializeField] public List<GameObject> buildings = new List<GameObject>();

    public GameObject WinScreen;
    public bool hasWon = false;


    private void Start()
    {
        WinScreen.SetActive(false);
        hasWon = false;
    }
    public void Update()
    {
        Progression();
    }

    public void Progression()
    {
        buildings.RemoveAll(x => x.gameObject == null);
        
        if (buildings.Count == 0)
        {
            Debug.Log("Game Over. You Win!");
            WinScreen.SetActive(true);
            hasWon = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
