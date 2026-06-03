using System.Collections;
using TMPro;
using UnityEngine;

public class CountdownManager : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI instructionText;
    public playermovement player;

    IEnumerator Start()
    {
        player.canMove = false;

        countdownText.text = "3";
        yield return new WaitForSeconds(1);

        countdownText.text = "2";
        yield return new WaitForSeconds(1);

        countdownText.text = "1";
        yield return new WaitForSeconds(1);

        countdownText.text = "GO!";
        yield return new WaitForSeconds(1);

        countdownText.gameObject.SetActive(false);
        instructionText.gameObject.SetActive(false);

        player.canMove = true;
        Debug.Log("canMove = true");
    }
}