using UnityEngine;
using R3;
public class HelloR3 : MonoBehaviour
{
    void Start()
    {
        Observable.Range(1, 3).Subscribe(x => Debug.Log($"받음: {x}"));
    }

}
