using UnityEngine;
using System.Collections;
public class Ghost : MonoBehaviour
{
    [SerializeField]
    private float speed; 

    public bool isMoving;
    private void Movement()
    {
        transform.Translate(new Vector3(0, 0, speed * Time.deltaTime));
        StartCoroutine(StopMovement());
    }

    private void Update()
    {
        if(isMoving)
        {
            Movement();
        }
    }

    IEnumerator StopMovement()
    {
        yield return new WaitForSeconds(1.5f);
        speed=0;
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            StartCoroutine(GoToNextScene());
        }
    }

    IEnumerator GoToNextScene()
    {
        GameController.instance.ShowUILevelComplete(true);
        yield return new WaitForSeconds(2);
        GameController.instance.NextScene();
    }
}
