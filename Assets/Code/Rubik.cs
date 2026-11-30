using CustomMath;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rubik : MonoBehaviour
{
    [Header("Cube parts")]
    [SerializeField] private MyObject root;
    [SerializeField] private MyObject[] axis;
    [SerializeField] private MyObject[] axisCubes;
    [SerializeField] private MyObject[] cubes;
    [Header("Properties")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float scaleSpeed;
    [SerializeField] private float sideSpeed;

    private bool _isRotating = false;

    private void Start()
    {
        foreach (MyObject a in axis)
        {
            a.myTransform.parent = root.myTransform;
        }
        for (int i = 0; i < axisCubes.Length; i++)
        {
            axisCubes[i].myTransform.parent = axis[i].myTransform;
        }
        foreach (MyObject cube in cubes)
        {
            cube.myTransform.parent = root.myTransform;
        }
    }

    private void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.myTransform.Rotate(new Vec3(0, 0, 1) * rotateSpeed * Time.deltaTime);
            else
                root.myTransform.Translate(new Vec3(-1, 0, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.myTransform.Rotate(new Vec3(-1, 0, 0) * rotateSpeed * Time.deltaTime);
            else
                root.myTransform.Translate(new Vec3(0, 0, -1) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.myTransform.Rotate(new Vec3(0, 0, -1) * rotateSpeed * Time.deltaTime);
            else
                root.myTransform.Translate(new Vec3(1, 0, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.myTransform.Rotate(new Vec3(1, 0, 0) * rotateSpeed * Time.deltaTime);
            else
                root.myTransform.Translate(new Vec3(0, 0, 1) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.eKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.myTransform.Rotate(new Vec3(0, 1, 0) * rotateSpeed * Time.deltaTime);
            else
                root.myTransform.Translate(new Vec3(0, 1, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.qKey.isPressed)
        {
            if (Keyboard.current.shiftKey.isPressed)
                root.myTransform.Rotate(new Vec3(0, -1, 0) * rotateSpeed * Time.deltaTime);
            else
                root.myTransform.Translate(new Vec3(0, -1, 0) * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Keyboard.current.zKey.isPressed)
            root.myTransform.localScale += Vec3.One * scaleSpeed * Time.deltaTime;
        if (Keyboard.current.xKey.isPressed)
            root.myTransform.localScale -= Vec3.One * scaleSpeed * Time.deltaTime;

        if (Keyboard.current.digit1Key.isPressed)
            RotateAxis(0);
        if (Keyboard.current.digit2Key.isPressed)
            RotateAxis(1);
        if (Keyboard.current.digit3Key.isPressed)
            RotateAxis(2);
        if (Keyboard.current.digit4Key.isPressed)
            RotateAxis(3);
        if (Keyboard.current.digit5Key.isPressed)
            RotateAxis(4);
        if (Keyboard.current.digit6Key.isPressed)
            RotateAxis(5);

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
    
    private async void RotateAxis(int index)
    {
        CancellationToken ct = destroyCancellationToken;

        if (_isRotating)
            return;

        _isRotating = true;

        Vec3 rotVector = Vec3.Zero;
        switch (index)
        {
            case 0:
                rotVector = new Vec3(1, 0, 0);
                break;
            case 1:
                rotVector = new Vec3(-1, 0, 0);
                break;
            case 2:
                rotVector = new Vec3(0, 1, 0);
                break;
            case 3:
                rotVector = new Vec3(0, -1, 0);
                break;
            case 4:
                rotVector = new Vec3(0, 0, 1);
                break;
            case 5:
                rotVector = new Vec3(0, 0, -1);
                break;
        }

        ParentFaces(axis[index]);

        Quat initialRotation = axis[index].myTransform.localRotation;
        Quat endRotation = initialRotation * Quat.Euler(rotVector * 90f);
        float relativeAngle = 0f;

        while (relativeAngle < 90f)
        {
            float delta = sideSpeed * Time.deltaTime;
            if (relativeAngle + delta >= 90f)
            {
                axis[index].myTransform.localRotation = endRotation;
                break;
            }

            axis[index].myTransform.Rotate(rotVector * delta);
            relativeAngle += delta;

            await Awaitable.NextFrameAsync(ct);
        }
        UnparentFaces();
        _isRotating = false;
    }

    private void ParentFaces(MyObject axis)
    {
        Vec3 axisDir = axis.myTransform.localPosition.normalized;
        float layerDist = axis.myTransform.localPosition.magnitude;

        foreach (MyObject cube in cubes)
        {
            if (Vec3.Dot(axisDir, cube.myTransform.localPosition) > layerDist * 0.5f)
            {
                cube.myTransform.SetParent(axis.myTransform);
            }
        }
    }

    private void UnparentFaces()
    {
        foreach (MyObject cube in cubes)
        {
            cube.myTransform.SetParent(root.myTransform);
        }
    }
}
