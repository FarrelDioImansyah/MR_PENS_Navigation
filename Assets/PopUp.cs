using UnityEngine;
using System.Collections;

public class popup : MonoBehaviour
{
    public GameObject X;

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "MainCamera")
        {
            X.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "MainCamera")
        {
            X.SetActive(false);
        }
    }
}
