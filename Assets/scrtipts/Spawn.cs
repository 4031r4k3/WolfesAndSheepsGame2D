using System.Collections;
using UnityEngine;

public class spawn : MonoBehaviour
{
    [SerializeField] private GameObject _sheep;
    [SerializeField] private GameObject _wolf;
    [SerializeField] private float _periodicity;
    IEnumerator Spawn()
    {
        Instantiate(_sheep, new Vector3(-778, 80, 0), Quaternion.identity);
        yield return _periodicity;
    }
}