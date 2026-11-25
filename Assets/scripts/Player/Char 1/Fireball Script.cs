using System.Collections;
using UnityEngine;

public class FireballScript : MonoBehaviour
{

    private Rigidbody rb;
    public float ForwardSpeed = 1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {

        StartCoroutine(UpdateDirection());
    }

    public void OnEnable()
    {
        StartCoroutine(UpdateDirection());
    }

    public IEnumerator UpdateDirection() {


        yield return null;
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.forward * ForwardSpeed;


    }

}