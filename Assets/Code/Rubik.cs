using CustomMath;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rubik : MonoBehaviour
{
    [Header("Cube parts")]
    [SerializeField] private MyObject root;
    [SerializeField] private MyObject[] axis;
    [SerializeField] private MyObject[] axisCubes;
    [SerializeField] private MyObject[] cubes;
    [Header("Cube parts")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float scaleSpeed;

    private void Start()
    {
        foreach (MyObject a in axis)
        {
            a.trans.parent = root.trans;
        }
        for (int i = 0; i < axisCubes.Length; i++)
        {
            axisCubes[i].trans.parent = axis[i].trans;
            axisCubes[i].trans.localPosition = Vec3.Zero;
            axisCubes[i].ApplyTransformations();
        }
    }

    private void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.trans.Rotate(new Vec3(0, 0, 1) * rotateSpeed * Time.deltaTime);
            else
                root.trans.Translate(new Vec3(-1, 0, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.trans.Rotate(new Vec3(-1, 0, 0) * rotateSpeed * Time.deltaTime);
            else
                root.trans.Translate(new Vec3(0, 0, -1) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.trans.Rotate(new Vec3(0, 0, -1) * rotateSpeed * Time.deltaTime);
            else
                root.trans.Translate(new Vec3(1, 0, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.trans.Rotate(new Vec3(1, 0, 0) * rotateSpeed * Time.deltaTime);
            else
                root.trans.Translate(new Vec3(0, 0, 1) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.eKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.trans.Rotate(new Vec3(0, 1, 0) * rotateSpeed * Time.deltaTime);
            else
                root.trans.Translate(new Vec3(0, 1, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.qKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.trans.Rotate(new Vec3(0, -1, 0) * rotateSpeed * Time.deltaTime);
            else
                root.trans.Translate(new Vec3(0, -1, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.zKey.isPressed)
            root.trans.localScale += Vec3.One * scaleSpeed * Time.deltaTime;
        if (Keyboard.current.xKey.isPressed)
            root.trans.localScale -= Vec3.One * scaleSpeed * Time.deltaTime;

        root.ApplyTransformations();
        foreach (MyObject a in axis)
        {
            a.ApplyTransformations();
        }
        foreach (MyObject a in axisCubes)
        {
            a.ApplyTransformations();
        }
        foreach (MyObject a in cubes)
        {
            a.ApplyTransformations();
        }
    }
}
