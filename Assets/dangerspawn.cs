/*using UnityEngine;
public class Dangerspawn : MonoBehaviour
{
    public move player;
    public Blockspawn block;
    float remaintimer = 0;
    float dangercooldown = 2;
    public GameObject dangerobj;
    void FixedUpdate()
    {
        
        if(dangercooldown >= 0)
        {
            dangercooldown -= 0.02f;
        }
        if (dangercooldown <= 0)
        {
            block.Spawnrandom(dangerobj,player);
            dangercooldown = 2;
        }
        remaintimer += 0.02f;
        if(remaintimer > 4)
        {
            Destroy(dangerobj);
        }
    }

}*/