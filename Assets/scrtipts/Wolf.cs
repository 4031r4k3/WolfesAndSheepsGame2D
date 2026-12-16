using UnityEngine;

public class ClickOnSheep : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (!GameManager.Instance.gameIsOn) { return; }
        Destroy(gameObject);
        GameManager.points -= 20;
        GameManager.Instance.UpdateScore();
    }
    void Update()
    {
        if (transform.position.x > 23f)
        {
            Destroy(gameObject);
        }
    }
}