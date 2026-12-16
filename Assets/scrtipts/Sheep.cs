using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ClickOnWolf : MonoBehaviour
{
    [SerializeField] private ParticleSystem _deathParticle;
    [SerializeField] private float _effectLifeTime = 0.3f;

    private void OnMouseDown()
    {
        if (!GameManager.Instance.gameIsOn) { return; }
        Die();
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

    private void Die()
    {
        ParticleSystem fx = Instantiate(_deathParticle, transform.position, Quaternion.identity);
        Destroy(fx.gameObject, _effectLifeTime);
    }
}
