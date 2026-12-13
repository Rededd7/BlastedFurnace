using System.Collections;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private float speedgo = 1f;
    [SerializeField] private float speedback = 0.2f;
    private bool IsCrushing, IsBacking;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void CrushFull()
    {
        StartCoroutine("CrushTime");
        StartCoroutine("BackTime");
    }
    IEnumerator CrushTime()
    {
        IsCrushing = true;
        yield return new WaitForSeconds(0.1f);
        IsCrushing = false;
    }
    IEnumerator BackTime()
    {
        IsBacking = true;
        yield return new WaitForSeconds(0.5f);
        IsBacking = false;
    }
    private void Start()
    {
        IsCrushing = false;
        IsBacking = false;
    }
    private void Update()
    {
        if (IsCrushing)
        {
            transform.position -= new Vector3(0f, speedgo, 0f);
        }
        if (IsBacking)
        {
            transform.position += new Vector3(0f, speedback, 0f);
        }
    }
}
