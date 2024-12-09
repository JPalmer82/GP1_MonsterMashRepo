using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SDestructionProgress : MonoBehaviour
{
    [SerializeField] public List<GameObject> buildings = new List<GameObject>();

    public void Update()
    {
        Progression();
    }

    public void Progression()
    {
        if (buildings.Count == 0)
        {
            Debug.Log("Game Over. You Win!");
        }
    }
}
