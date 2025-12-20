using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class npc : MonoBehaviour
{
    //Здоровье NPC
   public int health = 10;

    //уровень NPC
   public int Level = 10;

    //Скорость NPC
   public float speed = 1.5f;

   void Start()
    {
     //прибавляет  жизни  npc
     health +=Level ;

        print(health);
   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
