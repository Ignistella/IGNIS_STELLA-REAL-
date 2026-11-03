using System.Collections.Generic;
using UnityEngine;

public class EncounterZone : MonoBehaviour
{
    [System.Serializable]
    public struct EnemyEncounter
    {
        [Tooltip("Reference to the EnemyData ScriptableObject asset")]
        public EnemyData enemyData;
        
        [Range(1, 100)] 
        public int weight; // Higher weight = higher encounter rate
    }

    [Header("Encounter Settings")]
    [Tooltip("Probability percentage (1-100) per step trigger check")]
    [Range(1, 100)] public int encounterRate = 10; 

    [Header("Possible Enemies")]
    public List<EnemyEncounter> possibleEnemies = new List<EnemyEncounter>();

    /// <summary>
    /// Weighted random selection algorithm to pick an enemy based on weights.
    /// </summary>
    public EnemyEncounter GetRandomEnemy()
    {
        int totalWeight = 0;
        foreach (var enemy in possibleEnemies)
        {
            totalWeight += enemy.weight;
        }

        int randomValue = Random.Range(0, totalWeight);
        int currentWeightSum = 0;

        foreach (var enemy in possibleEnemies)
        {
            currentWeightSum += enemy.weight;
            if (randomValue < currentWeightSum)
            {
                return enemy;
            }
        }

        return possibleEnemies[0];
    }
}