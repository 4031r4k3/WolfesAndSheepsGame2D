using UnityEngine;

public class ClickOnSheep : MonoBehaviour
{
    [SerializeField] private ParticleSystem _deathParticle;
    [SerializeField] private float _effectLifeTime = 0.3f;


    private void OnMouseDown()
    {
        if (!GameManager.Instance.gameIsOn) { return; }
        Die();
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
    private void Die()
    {
        ParticleSystem fx = Instantiate(_deathParticle, transform.position, Quaternion.identity);
        Destroy(fx.gameObject, _effectLifeTime);
    }
}