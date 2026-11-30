using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField]
    private PlayerHealth playerHealth;
    void OnTriggerEnter(Collider collision)
    {
        if(collision.CompareTag("star"))
        {
            GameController.instance.AddCoins(10);
            SoundController.instance.PlaySound(SoundController.instance.soundList[1]);
            Destroy(collision.transform.parent.gameObject);
        }

        if (collision.CompareTag("heal"))
        {
            
            if (playerHealth.Life < 100)
            {
                Destroy(collision.transform.parent.gameObject);
            }
            playerHealth.FillHealth(10);
            
               
        }
    } 
   
}
