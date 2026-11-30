using UnityEngine;

public class NPCScript : MonoBehaviour
{
    public string npcName = "Dim";

    public void Interact()
    {
        Debug.Log($"Hello traveler, I am {npcName}. Do you have any money for me?");
        
    }
}
