using UnityEngine;
using System.Collections;
public class HealingItem : MonoBehaviour
{
    private Animator _animator;

    private int _collectID;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _collectID = Animator.StringToHash("Collect");
        
    }

    void OnTriggerEnter(Collider other)
    {
        _animator.SetTrigger(_collectID);
        StartCoroutine(Coroutine());
    }

    IEnumerator Coroutine()
    {
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
