using System;
using UnityEngine;

public class UIHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject fill;
    [SerializeField] private GameObject character;
    private Camera _cam;
    private RectTransform _rectTransform;
    private float _hp;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _cam = Camera.main;
        _rectTransform = fill.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(_cam.transform);
        float min = _rectTransform.anchorMin.x;
        _hp = character.GetComponent<Character>().Hp;
        min = 1 - _hp / 100f;
        _rectTransform.anchorMin = new Vector2(min, 0);
    }
}
