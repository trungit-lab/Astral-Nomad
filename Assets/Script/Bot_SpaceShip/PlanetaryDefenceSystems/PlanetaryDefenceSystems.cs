using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlanetaryDefenceSystems : MonoBehaviour
{
    [SerializeField] Character owner;
    [SerializeField] List<AntiOrbitalTurret> lstAOT;
    [SerializeField] AntiOrbitalCannon AOC;
    [SerializeField] AntiOrbitalMissile AOM;
    [SerializeField] private GameObject UpgradePrefab;
    public Transform parent;
    bool _evolution;
    private bool vfxAppear = false;
    private int currentKill;

    private readonly int[] varint = { 11, 23, 35 };
    private readonly int[] validKillCounts = { 6, 12, 24, 36 };


    void OnEnable()
    {
        OnInit();
    }

    public void OnInit()
    {
        currentKill = -1;
        _evolution = owner.EvolutionDone;
        if (_evolution)
        {
            parent.gameObject.SetActive(true);
        } else
        {
            parent.gameObject.SetActive(false);
        }

        foreach (var aot in lstAOT)
        {
            aot.owner = owner;
            aot.shootPoint = this.transform;
        }

        AOM.OwnerCharacter = owner;
        AOM.shootPoint = this.transform;

        AOC.OwnerCharacter = owner;
        AOC.shootPoint = this.transform;

        if (!owner.isSetup)
        {
            UpdateQuantityAOT(0);
            AOM.gameObject.SetActive(false);
            AOC.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        OnChangeStateEvolution(owner.EvolutionDone);
        OnChangeKill(owner.Kill);
        AppearVFXToKill();
    }

    public void OnChangeKill(int newKill)
    {
        if (currentKill != newKill)
        {
            if (newKill < 0)
            {
                UpdateQuantityAOT(0);
                AOM.gameObject.SetActive(false);
                AOC.gameObject.SetActive(false);
                UpgradePrefab.SetActive(false);
            } else if (newKill < 6)
            {
                UpdateQuantityAOT(1);
                AOM.gameObject.SetActive(false);
                AOC.gameObject.SetActive(false);
            } else if (newKill < 12)
            {
                UpdateQuantityAOT(2);
                AOM.gameObject.SetActive(false);
                AOC.gameObject.SetActive(false);
            } else if (newKill < 24)
            {
                UpdateQuantityAOT(2);
                AOM.gameObject.SetActive(true);
                AOC.gameObject.SetActive(false);
            } else if (newKill < 36)
            {
                UpdateQuantityAOT(3);
                AOM.gameObject.SetActive(true);
                AOC.gameObject.SetActive(false);
            } else// if (newKill >= 36)
            {
                UpdateQuantityAOT(4);
                AOM.gameObject.SetActive(true);
                AOC.gameObject.SetActive(true);
            }

            currentKill = newKill;
        }
    }

    private void AppearVFXToKill()
    {

        if (varint.Contains(owner.Kill))
            vfxAppear = false;

        if (validKillCounts.Contains(owner.Kill) && !vfxAppear)
        {
            StartCoroutine(LogicActiveUpgradePrefab());
        }
    }


    private IEnumerator LogicActiveUpgradePrefab()
    {
        vfxAppear = true;
        UpgradePrefab.SetActive(true);
        yield return new WaitForSeconds(2f);
        UpgradePrefab.SetActive(false);
    }

    public void UpdateQuantityAOT(int quantity)
    {
        for (int i = 0; i < lstAOT.Count; i++)
        {
            lstAOT[i].owner = owner;
            if (i < quantity)
            {
                lstAOT[i].gameObject.SetActive(true);
            } else
            {
                lstAOT[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnChangeStateEvolution(bool state)
    {
        if (_evolution != state)
        {
            _evolution = state;
            if (_evolution)
            {
                parent.gameObject.SetActive(true);
            } else
            {
                parent.gameObject.SetActive(false);
            }
        }
    }
}