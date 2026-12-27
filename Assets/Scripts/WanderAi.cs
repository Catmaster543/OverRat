using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.AI;

public class WanderAi : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotSpeed = 100f;

    private bool isWandering = false;
    private bool isRotatingLeft = false;
    private bool isRotatingRight = false;
    private bool isWalking = false;

    private bool freeze = false;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!freeze)
        {
            if (isWandering == false)
            {
                StartCoroutine(Wander());
            }
            if (isRotatingRight == true)
            {
                //gameObject.GetComponent<Animator>().Play("idle");
                transform.Rotate(transform.up * Time.deltaTime * rotSpeed);
            }
            if (isRotatingLeft == true)
            {
                //gameObject.GetComponent<Animator>().Play("idle");
                transform.Rotate(transform.up * Time.deltaTime * - rotSpeed);
            }
            if (isWalking == true)
            {
                rb.linearVelocity = transform.forward * moveSpeed * Time.deltaTime * 100;
            }
        }
        else
        {
            StopCoroutine(Wander());
            isWandering = false;
        }
    }

    IEnumerator Wander()
    {
        int rotTime = Random.Range(1, 3);
        int rotateWait = Random.Range(1, 4);
        int rotateLorR = Random.Range(1, 3);
        int walkWait = Random.Range(1, 5);
        int walkTime = Random.Range(1, 6);

        isWandering = true;

        yield return new WaitForSeconds(walkWait);
        isWalking = true;
        yield return new WaitForSeconds(walkTime);
        isWalking = false;
        rb.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(rotateWait);
        if (rotateLorR == 1)
        {
            isRotatingRight = true;
            yield return new WaitForSeconds(rotTime);
            isRotatingRight = false;
        }
        if (rotateLorR == 2)
        {
            isRotatingLeft = true;
            yield return new WaitForSeconds(rotTime);
            isRotatingLeft = false;
        }
        isWandering = false;
    }

    public void Freeze(float duration)
    {
        StartCoroutine(FreezeCoro(duration));
    }

    public IEnumerator FreezeCoro(float duration)
    {
        freeze = true;
        yield return new WaitForSeconds(duration);
        freeze = false;
        isWalking = false;
        isRotatingLeft = false;
        isRotatingRight = false;
        isWandering = false;
        StartCoroutine(Wander());
        Debug.Log("Starting the coroutine");
    }
}
