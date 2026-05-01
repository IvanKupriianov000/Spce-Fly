using UnityEngine;

public class MeteorThrower : MonoBehaviour
{
    public GameObject meteor;

    private void Start()
    {
        InvokeRepeating("createObject", 0f, 1f);
    }

    private void createObject()
    {
        float pos = Random.Range(-2f, 2f);
        Instantiate(meteor, new Vector2(pos, 5.7f),Quaternion.identity);
    }


    
}
