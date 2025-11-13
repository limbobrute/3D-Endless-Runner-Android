using Unity.VisualScripting;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public Player player;

    //This is to be only to be used if the ramps are added back in
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        { player.Add(); }
        if(this.gameObject.name == "TopCheck")
        { player.IncreaseDistance(); }
        /*if (this.gameObject.name == "TopCheck")
        { player.rb.useGravity = true; }*/
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        { player.Minus(); }

        //This is to be only to be used if the ramps are added back in
        /*if (this.gameObject.name == "TopCheck")
        { player.rb.useGravity = false; }*/
    }
}
