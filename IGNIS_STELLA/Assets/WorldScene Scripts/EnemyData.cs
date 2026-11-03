using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "JRPG/Enemy")]
public class EnemyData : ScriptableObject
{
    [Header("Basic Information")]
    public string enemyName;

    [Header("Battle Stats")]
    public int maxHP = 100;
    public int attack = 10;
    public int defense = 5;
    public int experienceReward = 10;
    public int goldReward = 5;

    [Header("Visual")]
    public Sprite battleSprite;
}