using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Blackhole_HotKey_Controller : MonoBehaviour
{
    private SpriteRenderer sr;
    private KeyCode myHotKey;
    private TextMeshProUGUI myText;

    private Transform myEnemy;
    private BlackHole_Skill_Controller blackHole;

    public void SetupHotKey(KeyCode _myNewHotKey,Transform _myEnemy,BlackHole_Skill_Controller _myBlackHole)
    {   
        sr = GetComponent<SpriteRenderer>();
        myText = GetComponentInChildren<TextMeshProUGUI>();

        myEnemy = _myEnemy;
        blackHole = _myBlackHole;
        myHotKey = _myNewHotKey;
        myText.text = _myNewHotKey.ToString();
    }

    //private void Update()
    //{
    //    if (Input.GetKeyDown(myHotKey))
    //    {
    //        Debug.Log("111");
    //        Debug.Log($"myEnemy是否为空：{myEnemy == null}，敌人名称：{(myEnemy != null ? myEnemy.name : "空")}");
    //        if (myEnemy != null)
    //        {
    //            blackHole.targets.Add(myEnemy);
    //            Debug.Log($"添加后列表数量：{blackHole.targets.Count}");
    //        }
    //        myText.color = Color.clear;
    //        sr.color = Color.clear;
    //    }
    //}
    private void Update()
    {
        if (Input.GetKeyDown(myHotKey))
        {
            //Debug.Log("111");
            //blackHole.targets.Add(myEnemy);
            blackHole.AddEnemyToList(myEnemy);

            myText.color = Color.clear;
            sr.color = Color.clear;
        }

    }

}
