using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Ice and Fire effect", menuName = "Data/Item effect/Ice and Fire")]
public class IceAndFire_Effect : ItemEffect
{
    [SerializeField] private  GameObject iceAndFIrePrefab;
    [SerializeField] private float xVelocity;

    public override void ExecuteEffect(Transform _respondPosition)
    {
        Player player = PlayerManager.instance.player;
        bool ThirdAttack = player.primaryAttack.comboCounter == 2;
        if (ThirdAttack)
        {
            GameObject newIceAndFire = Instantiate(iceAndFIrePrefab, _respondPosition.position,player.transform.rotation);
            newIceAndFire.GetComponent<Rigidbody2D>().velocity = new Vector2(xVelocity * player.facingDir,0);
            Destroy(newIceAndFire,10);
        }
    }
}
