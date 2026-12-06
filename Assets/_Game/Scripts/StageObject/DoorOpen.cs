using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    [SerializeField] private Transform _doorTransform;
    [SerializeField] private float _doorOpenHeight;

    void Reset()
    {
        _doorTransform = transform;
    }
    public void doorOpen()
    {
        Vector3 currentPosition = _doorTransform.localPosition;
        currentPosition.y = _doorOpenHeight;
        _doorTransform.localPosition = currentPosition;
    }
}
