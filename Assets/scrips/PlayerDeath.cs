using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public WinMenu winMenu;

    private bool isDead = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (!isDead && collision.gameObject.CompareTag("Obstacle"))
        {
            isDead = true;
            winMenu.ShowGameOver();
        }
    }

    void Update()
    {
        if (!isDead && transform.position.y < -5f)
        {
            isDead = true;
            winMenu.ShowGameOver();
        }
    }
}