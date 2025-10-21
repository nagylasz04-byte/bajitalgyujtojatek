// Szükséges Unity és .NET könyvtárak importálása
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Follow nevû MonoBehaviour osztály, ami a Unity GameObject-ek követését valósítja meg
public class Follow : MonoBehaviour
{
    // Publikus változó, ami a követendõ játékost (Player) reprezentáló GameObject-re mutat
    public GameObject player;

    // Privát változó, ami tárolja az aktuális objektum és a játékos közötti távolságot (offset)
    private Vector3 offset;

    // Start metódus - a script elsõ keretében fut le
    private void Start()
    {
        // Kiszámolja a kezdeti eltolást (offset) az aktuális objektum és a játékos pozíciója között
        offset = transform.position - player.transform.position;
    }

    // LateUpdate metódus - minden keret után lefut, de a kamera frissítése elõtt
    private void LateUpdate()
    {
        // Az objektum pozícióját beállítja a játékos pozíciójához hozzáadva az eltolást
        // LateUpdate-ban történik, hogy a mozgás simább legyen (utánkövetés)
        transform.position = player.transform.position + offset;
    }
}