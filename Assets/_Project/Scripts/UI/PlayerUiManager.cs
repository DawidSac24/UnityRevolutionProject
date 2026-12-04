using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUiManager : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private List<GameObject> dashCharges;

    private DashCharges playerDashCharges;

    void Awake()
    {
        playerDashCharges = player.GetComponent<DashCharges>();
        if (playerDashCharges == null)
        {
            throw new Exception("DashChargesUIController: playerDashCharges == null");
        }
    }

    private void OnDashChargesChanged(int dashChargesCount)
    {
        for (int i = 0; i < dashCharges.Count; i++)
        {
            if (i < dashChargesCount)
            {
                dashCharges[i].SetActive(true);
            }
            else
            {
                dashCharges[i].SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        playerDashCharges.OnChargesChanged += OnDashChargesChanged;
    }

    private void OnDisable()
    {
        playerDashCharges.OnChargesChanged -= OnDashChargesChanged;
    }
}