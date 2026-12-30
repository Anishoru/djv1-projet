using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] GameObject explosion;
    [SerializeField] float bulletSpeed = 20f;
    [SerializeField] int damage = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate( bulletSpeed * Time.deltaTime * Vector3.forward);
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        var character = collision.gameObject;
        character.TryGetComponent<Character>(out var charac);
        if (charac != false)
        {
            charac.ApplyDamage(damage);
        }
        GameObject expl = Instantiate(explosion, transform.position, transform.rotation);
        expl.SetActive(true);
        Destroy(gameObject);
    }
}
