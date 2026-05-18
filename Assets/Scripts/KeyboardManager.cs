using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    public Key[] keys;
    // Start is called before the first frame update
    void Start()
    {
        keys = GameObject.FindObjectsOfType<Key>();
         DestroyRandomKey();
        //destruir una tecla al azar al clickear
    }

    // Update is called once per frame
    void Update()
    {
        
    }


void DestroyRandomKey()
    {
        if (keys.Length == 0) return;

        int randomIndex = Random.Range(0, keys.Length);

        Destroy(keys[randomIndex].gameObject);
    }
}
