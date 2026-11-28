using UnityEngine;

public class MyObject : MonoBehaviour
{
    public CustomMath.Trans trans = new CustomMath.Trans();

    private void Awake()
    {
        trans.position = transform.position;
        trans.rotation = transform.rotation;
        trans.localScale = transform.localScale;
    }

    public void ApplyTransformations()
    {
        transform.position = trans.position;
        transform.rotation = trans.rotation;
        transform.localScale = trans.localScale;
    }
}
