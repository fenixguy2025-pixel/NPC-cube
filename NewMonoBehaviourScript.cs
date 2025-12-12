using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    
      public int health = 5;

      public int level = 2; 

      public float speed = 2.2f;
     void Start()
    {
         //health = health + level;
        health += level;
        print("Lives:"+ health);
    }

    // Update is called once per frame
    void Update()
    {
         Vector3 newPosition = transform.position;
         newPosition.z += speed * Time.deltaTime;
         transform.position = newPosition;
    }
}




