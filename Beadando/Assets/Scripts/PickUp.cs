using System.Collections;       // IEnumerable és IEnumerator osztályok használatához
using System.Collections.Generic; // List és Dictionary adatszerkezetekhez
using UnityEngine;             // Unity alap osztályai és funkciói

// A PickUp osztály felelõs a felvenni kívánt objektumok (pl. érmék) viselkedéséért
public class PickUp : MonoBehaviour
{
    GameObject gameManager;     // Referencia a GameManager objektumra

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager");
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(this.gameObject);
        gameManager.GetComponent<GameManager>().OnPotionCollected();
    }
}
