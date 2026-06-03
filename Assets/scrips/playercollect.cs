using UnityEngine;

public class playercollect : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            GameManager.Instance.AddCoin();

            Destroy(other.gameObject);
        }
    }
}
