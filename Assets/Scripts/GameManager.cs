using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TMP_Text statusText;
    GameObject selectedEnemy;
    Enemy enemyDot;

    void Start()
    {
        selectedEnemy = GameObject.FindGameObjectWithTag("Enemy");
        enemyDot = selectedEnemy.GetComponent<Enemy>();
    }

    // Update is called once per frame
    void Update()
    {
        if(enemyDot.dot > 0.5f)
        {
            statusText.text = "Player is: Front";
        }
        if(enemyDot.dot < -0.5f)
        {
            statusText.text = "Player is: Back";
        }
        if(enemyDot.sidesDot > 0.5f)
        {
            statusText.text = "Player is: Right";
        }
        if (enemyDot.sidesDot < -0.5f)
        {
            statusText.text = "Player is: Left" ;
        }

        if(enemyDot.suspicion == true)
        {
            statusText.text = statusText.text + "\nEnemy is suspicious!";
        }
    }
}
