using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ClickOnWolf : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (!GameManager.Instance.gameIsOn) { return; }
        Destroy(gameObject);
        GameManager.points += 10;
        GameManager.Instance.UpdateScore();
        if (GameManager.points >= 30) { GameManager.Instance.tutorial.SetActive(false); }
    }
    void Update()
    {
        if (transform.position.x > 30f)
        {
            Destroy(gameObject);

            if (GameManager.Instance.lives > 1)
            {
                GameManager.Instance.lives = GameManager.Instance.lives - 1;
                GameManager.Instance.UpdateScore();
            }
            else
            {
                GameManager.Instance.GameOver();
            }
        }
    }
}
