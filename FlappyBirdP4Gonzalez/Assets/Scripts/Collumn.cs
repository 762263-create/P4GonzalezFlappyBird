using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collumn : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //check if the bird has passed through the collumn, if so, call the BirdScored function of the GameControl script
        if (other.GetComponent<bird>() != null)
        {
           GameControl.instance.BirdScored();
        }
    }
}