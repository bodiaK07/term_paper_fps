using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    public bool IsActive()
    {
        return this.gameObject.activeSelf;
    }

    public Vector3 GetPosition()
    {
        var position = transform.position;
        position.y = 0;
        return position;
    }
}
