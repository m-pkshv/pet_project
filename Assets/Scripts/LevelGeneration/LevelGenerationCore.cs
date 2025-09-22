// ============================================================================
// ФАЙЛ: LevelGenerationCore.cs
// ПАПКА: Assets/Scripts/LevelGeneration/
// НАЗНАЧЕНИЕ: Основные классы, настройки и структуры данных для системы генерации
// ============================================================================

using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace MonsterRunner.LevelGeneration
{
    // Основные настройки генерации уровня
    [CreateAssetMenu(fileName = "LevelGenerationSettings", menuName = "Monster Runner/Level Generation Settings")]
    public class LevelGenerationSettings : ScriptableObject
    {
        [Header("🎯 Базовые параметры")]
        [SerializeField] private float basePlayerSpeed = 5f;
        [SerializeField] private float speedIncreaseRate = 0.1f;
        [SerializeField] private float maxSpeed = 15f;
        
        [Header("🏗️ Генерация платформ")]
        [SerializeField] private float chunkLength = 300f; // ~30 секунд при базовой скорости
        [SerializeField] private float minSafeSpawnDistance = 2f;
        [SerializeField] private AnimationCurve difficultyByDistance;
        
        [Header("🌍 Переходы между мирами")]
        [SerializeField] private float worldChangeDistance = 1000f;
        [SerializeField] private float portalWarningDistance = 50f;
        
        [Header("👹 Спавн врагов")]
        [SerializeField] private AnimationCurve enemyDensityByDistance;
        [SerializeField] private float baseEnemySpawnRate = 1f;
        
        public float BasePlayerSpeed => basePlayerSpeed;
        public float SpeedIncreaseRate => speedIncreaseRate;
        public float MaxSpeed => maxSpeed;
        public float ChunkLength => chunkLength;
        public float MinSafeSpawnDistance => minSafeSpawnDistance;
        public float WorldChangeDistance => worldChangeDistance;
        public float PortalWarningDistance => portalWarningDistance;
        
        public float GetDifficultyAtDistance(float distance) => difficultyByDistance.Evaluate(distance / 1000f);
        public float GetEnemyDensityAtDistance(float distance) => enemyDensityByDistance.Evaluate(distance / 1000f);
    }

    // Определение типов сложности чанков
    public enum ChunkDifficulty
    {
        Tutorial,    // 0-200m
        Easy,        // 200-500m
        Medium,      // 500-1000m  
        Hard,        // 1000-2000m
        Extreme      // 2000m+
    }

    // Типы соединений между чанками
    public enum ConnectionType
    {
        Smooth,      // Плавное соединение
        Gap,         // С пропастью
        Portal,      // Через портал
        Elevation    // Смена высоты
    }

    // Данные о точке спавна
    [System.Serializable]
    public struct SpawnPoint
    {
        public Vector2 position;
        public string enemyType;
        public bool isPatrolling;
        public float patrolDistance;
        
        public SpawnPoint(Vector2 pos, string type, bool patrol = false, float patrolDist = 0f)
        {
            position = pos;
            enemyType = type;
            isPatrolling = patrol;
            patrolDistance = patrolDist;
        }
    }

    // Данные о платформе
    [System.Serializable]
    public struct PlatformData
    {
        public Vector2 position;
        public Vector2 size;
        public string platformType;
        public bool isMoving;
        public Vector2 movementPattern;
        
        public PlatformData(Vector2 pos, Vector2 sz, string type = "solid", bool moving = false, Vector2 movement = default)
        {
            position = pos;
            size = sz;
            platformType = type;
            isMoving = moving;
            movementPattern = movement;
        }
    }

    // Описание чанка уровня
    [CreateAssetMenu(fileName = "LevelChunk", menuName = "Monster Runner/Level Chunk")]
    public class LevelChunk : ScriptableObject
    {
        [Header("📋 Основная информация")]
        [SerializeField] private string chunkId;
        [SerializeField] private ChunkDifficulty difficulty;
        [SerializeField] private string worldTheme;
        [SerializeField] private float chunkLength = 300f;
        
        [Header("🏗️ Платформы")]
        [SerializeField] private PlatformData[] platforms;
        
        [Header("👹 Враги")]
        [SerializeField] private SpawnPoint[] enemySpawns;
        
        [Header("💰 Собираемые предметы")]
        [SerializeField] private Vector2[] coinPositions;
        [SerializeField] private Vector2[] powerUpPositions;
        
        [Header("🔗 Соединения")]
        [SerializeField] private ConnectionType[] validConnections;
        [SerializeField] private ConnectionType[] validPreviousConnections;
        
        [Header("⚙️ Метаданные")]
        [SerializeField] private float minDistanceToUse = 0f;
        [SerializeField] private float maxDistanceToUse = float.MaxValue;
        [SerializeField] private float weight = 1f;
        [SerializeField] private bool requiresSpecialUnlock = false;
        
        // Свойства доступа
        public string ChunkId => chunkId;
        public ChunkDifficulty Difficulty => difficulty;
        public string WorldTheme => worldTheme;
        public float ChunkLength => chunkLength;
        public PlatformData[] Platforms => platforms;
        public SpawnPoint[] EnemySpawns => enemySpawns;
        public Vector2[] CoinPositions => coinPositions;
        public Vector2[] PowerUpPositions => powerUpPositions;
        public ConnectionType[] ValidConnections => validConnections;
        public ConnectionType[] ValidPreviousConnections => validPreviousConnections;
        public float MinDistanceToUse => minDistanceToUse;
        public float MaxDistanceToUse => maxDistanceToUse;
        public float Weight => weight;
        public bool RequiresSpecialUnlock => requiresSpecialUnlock;
        
        // Проверка совместимости с текущими условиями
        public bool IsValidForDistance(float distance)
        {
            return distance >= minDistanceToUse && distance <= maxDistanceToUse && !requiresSpecialUnlock;
        }
        
        public bool CanConnectTo(ConnectionType connectionType)
        {
            return validPreviousConnections.Contains(connectionType);
        }
    }

    // База данных всех доступных чанков
    [CreateAssetMenu(fileName = "ChunkDatabase", menuName = "Monster Runner/Chunk Database")]
    public class ChunkDatabase : ScriptableObject
    {
        [Header("📚 Чанки по мирам")]
        [SerializeField] private LevelChunk[] allChunks;
        
        [Header("🎯 Специальные чанки")]
        [SerializeField] private LevelChunk[] tutorialChunks;
        [SerializeField] private LevelChunk[] bossChunks;
        [SerializeField] private LevelChunk[] transitionChunks;
        
        private Dictionary<string, List<LevelChunk>> chunksByWorld;
        private Dictionary<ChunkDifficulty, List<LevelChunk>> chunksByDifficulty;
        
        private void OnEnable()
        {
            BuildChunkMaps();
        }
        
        private void BuildChunkMaps()
        {
            chunksByWorld = new Dictionary<string, List<LevelChunk>>();
            chunksByDifficulty = new Dictionary<ChunkDifficulty, List<LevelChunk>>();
            
            foreach (var chunk in allChunks)
            {
                if (chunk == null) continue;
                
                // Группировка по мирам
                if (!chunksByWorld.ContainsKey(chunk.WorldTheme))
                    chunksByWorld[chunk.WorldTheme] = new List<LevelChunk>();
                chunksByWorld[chunk.WorldTheme].Add(chunk);
                
                // Группировка по сложности
                if (!chunksByDifficulty.ContainsKey(chunk.Difficulty))
                    chunksByDifficulty[chunk.Difficulty] = new List<LevelChunk>();
                chunksByDifficulty[chunk.Difficulty].Add(chunk);
            }
        }
        
        public LevelChunk GetRandomChunk(string worldTheme, float currentDistance, ConnectionType requiredConnection = ConnectionType.Smooth)
        {
            if (!chunksByWorld.ContainsKey(worldTheme))
                return null;
                
            var candidates = chunksByWorld[worldTheme]
                .Where(chunk => chunk.IsValidForDistance(currentDistance) && 
                               chunk.CanConnectTo(requiredConnection))
                .ToList();
                
            if (candidates.Count == 0)
                return null;
                
            // Weighted random selection
            float totalWeight = candidates.Sum(c => c.Weight);
            float randomWeight = Random.Range(0f, totalWeight);
            float currentWeight = 0f;
            
            foreach (var chunk in candidates)
            {
                currentWeight += chunk.Weight;
                if (randomWeight <= currentWeight)
                    return chunk;
            }
            
            return candidates.LastOrDefault();
        }
        
        public LevelChunk[] GetChunksForDifficulty(ChunkDifficulty difficulty)
        {
            return chunksByDifficulty.ContainsKey(difficulty) ? 
                   chunksByDifficulty[difficulty].ToArray() : 
                   new LevelChunk[0];
        }
        
        public LevelChunk GetTutorialChunk(int index)
        {
            return index < tutorialChunks.Length ? tutorialChunks[index] : null;
        }
        
        public LevelChunk GetBossChunk(string worldTheme)
        {
            return bossChunks.FirstOrDefault(chunk => chunk.WorldTheme == worldTheme);
        }
        
        public LevelChunk GetTransitionChunk(string fromWorld, string toWorld)
        {
            return transitionChunks.FirstOrDefault(chunk => 
                chunk.ChunkId.Contains(fromWorld) && chunk.ChunkId.Contains(toWorld));
        }
    }

    // Состояние генерации уровня
    [System.Serializable]
    public class LevelGenerationState
    {
        public float currentDistance = 0f;
        public string currentWorld = "ZombieMetropolis";
        public int worldIndex = 0;
        public LevelChunk lastChunk = null;
        public ConnectionType lastConnection = ConnectionType.Smooth;
        public float nextWorldDistance = 1000f;
        public float playerSpeed = 5f;
        
        // История для избежания повторений
        public Queue<string> recentChunks = new Queue<string>();
        public const int maxRecentChunks = 5;
        
        public void AddRecentChunk(string chunkId)
        {
            recentChunks.Enqueue(chunkId);
            if (recentChunks.Count > maxRecentChunks)
                recentChunks.Dequeue();
        }
        
        public bool IsChunkRecent(string chunkId)
        {
            return recentChunks.Contains(chunkId);
        }
    }
}