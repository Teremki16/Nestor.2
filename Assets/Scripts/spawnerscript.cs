using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class spawnerscript : MonoBehaviour 
{ 
    [ SerializeField ] GameObject platformPref;
    [SerializeField] GameObject coinPref;
    [SerializeField] int length = 20;
    [SerializeField] float gap = 3f;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < length; i++)
        {
            Vector3 pos = new Vector3(
                transform.position.x + Random.Range(-3f, 3f),
                transform.position.y + i * gap,
                transform.position.z);
            Instantiate(platformPref , pos, Quaternion.identity);
            if (i % 5 ==5)
            {
                Instantiate(coinPref , pos + Vector3.up,Quaternion.identity);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
