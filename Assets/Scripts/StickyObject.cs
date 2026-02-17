using UnityEngine;

public class StickyObject : MonoBehaviour
{
    public int winCount = 5;

    private void OnCollisionEnter2D(Collision2D other)
    {
        GameObject instigator = other.contacts[0].otherCollider.gameObject;

        int stateA = other.gameObject.GetComponent<CyclingObjects>().state;
        int stateB = instigator.GetComponent<CyclingObjects>().state;

        if (stateA == stateB)
        {
            other.gameObject.GetComponent<CyclingObjects>().StopCycle();
            other.gameObject.transform.SetParent(this.transform);

            // check win
            if (instigator.transform.childCount >= winCount)
            {
                Debug.Log("You Win!");
                GameController gc = FindObjectOfType<GameController>();
                if (gc != null) gc.StopCountdown();
            }
        }
        else
        {
            // penalty
            for (int i = instigator.transform.childCount - 1; i >= 0; i--)
            {
                instigator.transform.GetChild(i).parent = null;
            }
            Debug.Log("Penalty! All children detached.");
        }
    }
}
