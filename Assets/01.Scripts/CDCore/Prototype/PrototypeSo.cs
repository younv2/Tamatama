using System;
using UnityEngine;

[CreateAssetMenu(fileName = "So", menuName = "ProtoData")]
public class PrototypeSo : ScriptableObject
{
    [Header("Camera")]

    //zip

    public CameraSetContainer Enter;
    public CameraSetContainer Battle;
    public CameraSetContainer NonBattle;


    



    


    [Header("Field")]
    public Vector2 BasePosition = Vector2.zero;
    public Vector2[] CharacterPos = new Vector2[]
   {
    new Vector2(0, 0),
    new Vector2(-1, 2),
    new Vector2(-2, 0),
    new Vector2(-3, 2),
    new Vector2(-4, 0),
   };
    public float PlayerSpeed=10;
    public float MonsterSpeed=10;

    public float MonsterAttackRange = 2;
    public float BattleEnterDistance=5;

    public float MonsterSpawnDistance = 10;

    public float MonsterYMaxPosition = 0.93f;
    public float MonsterYMinPosition = -2f;


    public bool isUnlocked = true;
}
[Serializable]
public class CameraSetContainer
{
    public Vector2 TargetGap;
    public float TargetSize = 0;
    public float TargetSlapValue = 0;
    public float DeltaGapTime = 0;  //Gap이 바뀌는 시간임
    public float DeltaSizeTime = 0; //사이즈가 바뀌는시간임
    public float DeltaSlapTime = 0;
}