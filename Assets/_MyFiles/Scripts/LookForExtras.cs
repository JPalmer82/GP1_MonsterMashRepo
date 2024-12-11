using System.Collections;
using UnityEngine;

public class LookForExtras : MonoBehaviour
{
    public GameObject extrasToDestory;

    public void Update()
    {
        StartCoroutine(CleanUp());
    }

    IEnumerator CleanUp()
    {
        GameObject[] ExtrasToDestory = GameObject.FindGameObjectsWithTag("Extras");

        yield return new WaitForSeconds(10);

        foreach (GameObject obj in ExtrasToDestory)
        {
            
            Destroy(obj);
        }

        yield return new WaitForSeconds(10);
    }
}

