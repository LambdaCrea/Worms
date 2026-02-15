using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.CrashReportHandler;

public class Turns : MonoBehaviour
{
    public int SPP = 1; //SPP : Soldier Per Player

    public GameObject T1Prefab;
    public GameObject T2Prefab;

    public Vector3 PosT1;
    public Vector3 PosT2;

    public Queue<GameObject> team1 = new Queue<GameObject>();
    public Queue<GameObject> team2 = new Queue<GameObject>();

    GameObject currentPlayer;

    int teamPlaying;
    public int turnTime = 20;
    int leftTime = 0;

    bool shot;

    void Start()
    {
        for(int i = 0; i < SPP; i++)
        {
            Instantiate(T1Prefab, new Vector3(PosT1.x-i*2, PosT1.y, PosT1.z), T1Prefab.transform.rotation);
            team1.Enqueue(T1Prefab);
        }
        for (int j = 0; j < SPP; j++)
        {
            Instantiate(T2Prefab, new Vector3(PosT2.x-j*2, PosT2.y, PosT2.z), T2Prefab.transform.rotation);
            team2.Enqueue(T2Prefab);
        }

        teamPlaying = UnityEngine.Random.Range(0, 2);

        StartCoroutine(StartTurn());
    }

    IEnumerator StartTurn()
    {
        Debug.Log(teamPlaying);
        leftTime = turnTime;

        if (teamPlaying == 1) currentPlayer = team1.Dequeue();

        else if (teamPlaying == 0) currentPlayer = team2.Dequeue();

        else Debug.LogError("Invalid argument ?!");

        currentPlayer.GetComponent<Tank>().isActive = true;
        
        //...

        while (leftTime > 0)
        {
            Debug.Log(leftTime);
            shot = currentPlayer.GetComponentInChildren<Shoot>().shot;

            if (shot)
            {
                Debug.Log("SHOT!");
                leftTime = 10;
            }
            yield return new WaitForSeconds(1);

            leftTime--;
        }

        FinishTurn();
    }

    void FinishTurn()
    {
        currentPlayer.GetComponent<Tank>().isActive = false;
        currentPlayer.GetComponentInChildren<Shoot>().shot = false;

        KillTest(currentPlayer);
        
        if (teamPlaying == 1 && currentPlayer != null)
        {
            team1.Enqueue(currentPlayer);
            teamPlaying = 0;
        }
        else if (teamPlaying == 0 && currentPlayer != null)
        {
            team2.Enqueue(currentPlayer);
            teamPlaying = 1;
        }
        StartCoroutine(StartTurn());
    }


    public void KillTest(GameObject entity)
    {
        if (entity.GetComponent<Tank>().health <= 0)
        {
            Debug.Log("Player Death");
            Destroy(entity);
        }
        if (entity.GetComponentInChildren<Shoot>().health <= 0)
        {
            Debug.Log("Ammo Death");
            Destroy(entity.GetComponent<Shoot>().newGrenade);
        }
    }

    /*
    IEnumerator PlayerTurn( int playerPlaying  , int roundTime , int timeRemaining)
    {
        Debug.Log(playerPlaying);
        timeRemaining = roundTime;
        if (playerPlaying == 1)
        {
            currentBear = player1Bear.Dequeue();
        }
        if (playerPlaying == 2)
        {
            currentBear = player2Bear.Dequeue();
        }
        ActivatePlayer();
        CameraMovement.Instance.CurrentCameraMode = CameraMovement.CameraMode.Player;
        while (timeRemaining > 0)
        {
            if (shot)
            {
                timeRemaining = 5;
                shot = false;
            }
            UIManager.Instance.SetTime(timeRemaining); //USEFUL, I think ?
            yield return new WaitForSeconds(1);
            timeRemaining -= 1;
            Debug.Log(timeRemaining);
        }
        if (currentBear != null)
        {
            
            if (playerPlaying == 1)
            {
                player1Bear.Enqueue(currentBear);
            }
            if (playerPlaying == 2)
            {
                player2Bear.Enqueue(currentBear);
            }
        }
        else
        {
            Debug.Log("No");
        }
        
        EndOfTurn();
    }*/

}
