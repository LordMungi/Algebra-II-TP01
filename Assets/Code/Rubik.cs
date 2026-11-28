using UnityEngine;
using UnityEngine.Rendering;

public class Rubik : MonoBehaviour
{
    [SerializeField] MyObject root;
    [SerializeField] MyObject[] axis;
    [SerializeField] MyObject[] axisCubes;
    [SerializeField] MyObject[] cubes;

    private void Start()
    {
        foreach (MyObject a in axis)
        {
            a.trans.parent = root.trans;
        }
        for (int i = 0; i < axisCubes.Length; i++) 
        {
            axisCubes[i].trans.parent = axis[i].trans;
        }
    }
}
