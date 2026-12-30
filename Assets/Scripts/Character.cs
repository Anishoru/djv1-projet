using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Character : MonoBehaviour
{
    protected Animator _animator;
    private int _knockID;
    [SerializeField]  float hp = 100f;
    public float Hp { get { return hp; } }
    [SerializeField] GameObject characterExplosion;
    [SerializeField] protected GameObject bullet;
    [SerializeField] private GameObject healItem;
    [SerializeField] private AnimationCurve flashCurve;
    private List<Material> _materials =  new List<Material>();
    private List<Material> _origMaterials =  new List<Material>();
    
    
    public void Start()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            _materials.AddRange(r.materials);
            _origMaterials.AddRange(r.materials);
            
        }
        
    }

    public void ApplyDamage(int damage)
    {
        hp -= damage;
        StartCoroutine(Flash());
        if (hp <= 0)
        {
            _knockID = Animator.StringToHash("Knockdown");
            StartCoroutine(Knockdown());
        }
    }

    IEnumerator Knockdown()
    {
        _animator.SetTrigger(_knockID);
        yield return new WaitForSeconds(1f);
        GameObject heal = Instantiate(healItem, transform.position, transform.rotation);
        heal.SetActive(true);
        GameObject expl = Instantiate(characterExplosion,transform.position,transform.rotation);
        expl.SetActive(true);
        Destroy(gameObject);
    }

    IEnumerator Flash()
    {
        float t = 0;
        while (t < 0.5)
        {
            for (int i = 0; i < _origMaterials.Count; i++)
            {
                _materials[i].SetColor("_Color",Color.Lerp(_origMaterials[i].color, Color.white, 1f));
                Debug.Log(_materials[i].color);
            }
            Debug.Log("Coroutine");
            yield return null;
            t += Time.deltaTime;
        }
        for (int i = 0; i < _origMaterials.Count; i++)
        {
            _materials[i].color = _origMaterials[i].color;
        }
        yield return null;
    }
}
