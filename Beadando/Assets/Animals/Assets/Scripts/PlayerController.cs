// Szükséges Unity könyvtárak importálása
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// PlayerController osztály - kezeli a játékos mozgását és animációit
public class PlayerController : MonoBehaviour
{
    // Publikus változók, amiket az Inspector-ban lehet állítani
    public float movementSpeed = 3;       // Játékos mozgási sebessége
    public float jumpForce = 300;         // Ugrási erősség
    public float timeBeforeNextJump = 1.2f; // Következő ugrás előtti várakozási idő

    // Privát változók
    private float canJump = 0f;           // Mikor ugorhat újra a játékos
    Animator anim;                        // Animator komponens referenciája
    Rigidbody rb;                         // Rigidbody komponens referenciája

    // Start metódus - a játék indításakor fut le
    void Start()
    {
        // Megkeresi és eltárolja az Animator és Rigidbody komponenseket
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    // Update metódus - minden képkockánál lefut
    void Update()
    {
        // Meghívja a játékos vezérlésének fő metódusát
        ControllPlayer();
    }

    // A játékos vezérlésének fő metódusa
    void ControllPlayer()
    {
        // Bemenet kezelése - vízszintes és függőleges irányú mozgás
        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");

        // Mozgás vektor létrehozása (Y tengely nélkül)
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Ha van mozgásbemenet
        if (movement != Vector3.zero)
        {
            // Sima forgatás a mozgás irányába
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 0.15f);
            // Animátor állapot beállítása - sétálás
            anim.SetInteger("Walk", 1);
        }
        else
        {
            // Ha nincs mozgás, álló animáció
            anim.SetInteger("Walk", 0);
        }

        // Játékos mozgatása a kívánt irányba
        transform.Translate(movement * movementSpeed * Time.deltaTime, Space.World);

        // Ugrás kezelése
        if (Input.GetButtonDown("Jump") && Time.time > canJump)
        {
            // Erő alkalmazása az ugráshoz
            rb.AddForce(0, jumpForce, 0);
            // Következő ugrás időpontjának beállítása
            canJump = Time.time + timeBeforeNextJump;
            // Ugrás animáció indítása
            anim.SetTrigger("jump");
        }
    }
}