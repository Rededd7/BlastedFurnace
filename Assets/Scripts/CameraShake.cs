using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private bool shaking = false;

    [SerializeField] public static float shakeAmount;
    private void Start()
    {
        shakeAmount = 0.4f;
    }
    public void ShakeMe()
    {
        StartCoroutine("ShakeNow");
    }
    public void ShakeCont()
    {
        StartCoroutine("ShakeContinuous");
        /*Vector3 originalPos = transform.position;
        Vector3 newPos = (Random.insideUnitSphere * shakeAmount) + transform.position;
        newPos.y = transform.position.y;
        newPos.z = transform.position.z;
        transform.position = newPos;
        transform.position = originalPos;*/
    }
    IEnumerator ShakeNow()
    {
        Vector3 originalPos = transform.position;
        if(shaking == false)
        {
            shaking = true;
        }
        yield return new WaitForSeconds(0.25f);
        shaking = false;
        transform.position = originalPos;
    }
    IEnumerator ShakeContinuous()
    {
        Vector3 originalPos = transform.position;
        Vector3 newPos = (Random.insideUnitSphere * shakeAmount) + transform.position;
        newPos.y = transform.position.y;
        newPos.z = transform.position.x;
        transform.position = newPos;
        yield return new WaitForSeconds(0.25f);
        transform.position = originalPos;
    }
    void Update()
    {
        if (shaking)
        {
            Vector3 newPos = (Random.insideUnitSphere * shakeAmount) + transform.position;
            newPos.y = transform.position.y;
            newPos.z = transform.position.z;
            transform.position = newPos;
        }
    }
}
