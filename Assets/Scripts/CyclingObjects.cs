using UnityEngine;
using System.Collections;


public class CyclingObjects : MonoBehaviour
{

    public float m_waitTime = 0.5f;
    public int state = 0;
    private SpriteRenderer sr;
    private IEnumerator m_Coroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        sr = GetComponent<SpriteRenderer>();
        sr.color = Color.cyan;

        m_Coroutine = CycleColor(m_waitTime);
        StartCoroutine(m_Coroutine);

    }

    private IEnumerator CycleColor(float waitTime)
    {
        yield return new WaitForSecondsRealtime(waitTime);

        StopCoroutine(m_Coroutine);
        m_Coroutine = CycleColor(m_waitTime);
        StartCoroutine(m_Coroutine);

        state++;

        if (state == 0)
        {
            sr.color = Color.cyan;
        }
        else if (state == 1)
        {
            sr.color = Color.green;
        }
        else if (state == 2)
        {
            sr.color = Color.red;
        }
        else
        {
            state = 0;
            sr.color = Color.cyan;
        }

    }

    public void StopCycle()
    {
        StopAllCoroutines();
    }

}
   
