using UnityEngine;

public class MyObject : MonoBehaviour
{
    public CustomMath.MyTransform myTransform = new CustomMath.MyTransform();

    private void Awake()
    {
        myTransform.position = transform.position;
        myTransform.rotation = transform.rotation;
        myTransform.localScale = transform.localScale;
    }

    public void ApplyTransformations()
    {
        transform.position = myTransform.position;
        transform.rotation = myTransform.rotation;
        transform.localScale = myTransform.lossyScale;
    }
}
