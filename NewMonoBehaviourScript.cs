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
    void OnTriggerEnter(Collider other) {
        health -= 1;
        Vector3 newPosition = other.transform.position;
        newPosition.y = 10;
        other.transform.position = newPosition;
    }
    // Update is called once per frame
    void Update()
    {
         Vector3 newPosition = transform.position;
         newPosition.z += speed * Time.deltaTime;
         transform.position = newPosition;
         if (health <= 0) {
             Destroy(gameObject);
        }
        print(health);
    }
}