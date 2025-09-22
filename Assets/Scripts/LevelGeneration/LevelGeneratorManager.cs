// ============================================================================
// ФАЙЛ: LevelGeneratorManager.cs
// ПАПКА: Assets/Scripts/LevelGeneration/
// НАЗНАЧЕНИЕ: Основной менеджер генерации - создает чанки в реальном времени,
//             управляет сменой миров, оптимизирует производительность
// ============================================================================

using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace MonsterRunner.LevelGeneration
{
    // Основной менеджер генерации уровней
    public class LevelGeneratorManager : MonoBehaviour
    {
        [Header("📋 Настройки")]
        [SerializeField] private LevelGenerationSettings settings;
        [SerializeField] private ChunkDatabase chunkDatabase;
        
        [Header("🌍 Порядок миров")]
        [SerializeField] private string[] worldOrder = {
            "ZombieMetropolis",
            "VampireKingdom", 
            "YetiHeights",
            "DemonDynasty",
            "TombTown"
        };
        
        [Header("🎯 Текущее состояние")]
        [SerializeField] private LevelGenerationState state = new LevelGenerationState();
        
        [Header("🏗️ Генерируемые объекты")]
        [SerializeField] private Transform levelParent;
        [SerializeField] private float chunkPreloadDistance = 1000f;
        [SerializeField] private float chunkUnloadDistance = 500f;
        
        // Префабы для спавна
        [Header("🎨 Префабы")]
        [SerializeField] private GameObject[] platformPrefabs;
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject[] powerUpPrefabs;
        [SerializeField] private GameObject portalPrefab;
        
        // Внутреннее состояние
        private Dictionary<string, GameObject> platformPrefabMap;
        private Dictionary<string, GameObject> enemyPrefabMap;
        private List<GeneratedChunk> activeChunks = new List<GeneratedChunk>();
        private float lastGeneratedDistance = 0f;
        
        // События
        public System.Action<string> OnWorldChanged;
        public System.Action<LevelChunk> OnChunkGenerated;
        public System.Action<float> OnDifficultyChanged;
        
        private void Awake()
        {
            BuildPrefabMaps();
            InitializeGeneration();
        }
        
        private void BuildPrefabMaps()
        {
            platformPrefabMap = new Dictionary<string, GameObject>();
            enemyPrefabMap = new Dictionary<string, GameObject>();
            
            // Маппинг префабов платформ по имени
            foreach (var prefab in platformPrefabs)
            {
                if (prefab != null)
                    platformPrefabMap[prefab.name.ToLower()] = prefab;
            }
            
            // Маппинг префабов врагов по имени
            foreach (var prefab in enemyPrefabs)
            {
                if (prefab != null)
                    enemyPrefabMap[prefab.name.ToLower()] = prefab;
            }
        }
        
        private void InitializeGeneration()
        {
            state.currentWorld = worldOrder[0];
            state.nextWorldDistance = settings.WorldChangeDistance;
            state.playerSpeed = settings.BasePlayerSpeed;
            
            // Генерируем начальные чанки
            GenerateInitialChunks();
        }
        
        private void GenerateInitialChunks()
        {
            // Генерируем несколько чанков вперед
            for (int i = 0; i < 3; i++)
            {
                GenerateNextChunk();
            }
        }
        
        public void UpdateGeneration(Vector3 playerPosition)
        {
            float playerDistance = playerPosition.x;
            
            // Обновляем скорость игрока
            UpdatePlayerSpeed(playerDistance);
            
            // Генерируем новые чанки если нужно
            if (playerDistance + chunkPreloadDistance > lastGeneratedDistance)
            {
                GenerateNextChunk();
            }
            
            // Удаляем старые чанки
            UnloadDistantChunks(playerDistance);
            
            // Проверяем смену мира
            CheckWorldTransition(playerDistance);
        }
        
        private void UpdatePlayerSpeed(float distance)
        {
            float newSpeed = settings.BasePlayerSpeed + (distance / 1000f) * settings.SpeedIncreaseRate;
            state.playerSpeed = Mathf.Min(newSpeed, settings.MaxSpeed);
        }
        
        private void GenerateNextChunk()
        {
            // Выбираем подходящий чанк
            LevelChunk chunkToGenerate = SelectNextChunk();
            
            if (chunkToGenerate == null)
            {
                Debug.LogWarning($"Не удалось найти подходящий чанк для дистанции {state.currentDistance}");
                return;
            }
            
            // Создаем чанк в мире
            GeneratedChunk generatedChunk = InstantiateChunk(chunkToGenerate, lastGeneratedDistance);
            activeChunks.Add(generatedChunk);
            
            // Обновляем состояние
            state.lastChunk = chunkToGenerate;
            state.currentDistance = lastGeneratedDistance;
            state.AddRecentChunk(chunkToGenerate.ChunkId);
            lastGeneratedDistance += chunkToGenerate.ChunkLength;
            
            OnChunkGenerated?.Invoke(chunkToGenerate);
        }
        
        private LevelChunk SelectNextChunk()
        {
            // Проверяем нужен ли переход между мирами
            if (ShouldGenerateWorldTransition())
            {
                return GenerateWorldTransition();
            }
            
            // Определяем текущую сложность
            ChunkDifficulty targetDifficulty = GetCurrentDifficulty();
            
            // Определяем тип соединения
            ConnectionType requiredConnection = GetRequiredConnection();
            
            // Получаем случайный чанк с учетом всех ограничений
            LevelChunk selectedChunk = null;
            int attempts = 0;
            
            while (selectedChunk == null && attempts < 10)
            {
                var candidate = chunkDatabase.GetRandomChunk(state.currentWorld, state.currentDistance, requiredConnection);
                
                if (candidate != null && !state.IsChunkRecent(candidate.ChunkId))
                {
                    selectedChunk = candidate;
                }
                
                attempts++;
            }
            
            // Если не нашли с учетом истории, берем любой подходящий
            if (selectedChunk == null)
            {
                selectedChunk = chunkDatabase.GetRandomChunk(state.currentWorld, state.currentDistance, requiredConnection);
            }
            
            return selectedChunk;
        }
        
        private bool ShouldGenerateWorldTransition()
        {
            return state.currentDistance >= state.nextWorldDistance - settings.PortalWarningDistance;
        }
        
        private LevelChunk GenerateWorldTransition()
        {
            string nextWorld = GetNextWorld();
            var transitionChunk = chunkDatabase.GetTransitionChunk(state.currentWorld, nextWorld);
            
            if (transitionChunk != null)
            {
                // Планируем смену мира
                StartCoroutine(DelayedWorldChange(nextWorld));
                return transitionChunk;
            }
            
            // Если нет специального перехода, используем обычный чанк
            return chunkDatabase.GetRandomChunk(state.currentWorld, state.currentDistance);
        }
        
        private IEnumerator DelayedWorldChange(string nextWorld)
        {
            yield return new WaitForSeconds(2f); // Задержка для эффекта портала
            
            state.currentWorld = nextWorld;
            state.worldIndex = (state.worldIndex + 1) % worldOrder.Length;
            state.nextWorldDistance += settings.WorldChangeDistance;
            
            OnWorldChanged?.Invoke(nextWorld);
        }
        
        private string GetNextWorld()
        {
            int nextIndex = (state.worldIndex + 1) % worldOrder.Length;
            return worldOrder[nextIndex];
        }
        
        private ChunkDifficulty GetCurrentDifficulty()
        {
            float distance = state.currentDistance;
            
            if (distance < 200f) return ChunkDifficulty.Tutorial;
            if (distance < 500f) return ChunkDifficulty.Easy;
            if (distance < 1000f) return ChunkDifficulty.Medium;
            if (distance < 2000f) return ChunkDifficulty.Hard;
            return ChunkDifficulty.Extreme;
        }
        
        private ConnectionType GetRequiredConnection()
        {
            if (state.lastChunk == null)
                return ConnectionType.Smooth;
                
            var validConnections = state.lastChunk.ValidConnections;
            if (validConnections.Length == 0)
                return ConnectionType.Smooth;
                
            return validConnections[Random.Range(0, validConnections.Length)];
        }
        
        private GeneratedChunk InstantiateChunk(LevelChunk chunkData, float startX)
        {
            var chunkObject = new GameObject($"Chunk_{chunkData.ChunkId}_{startX:F0}");
            chunkObject.transform.SetParent(levelParent);
            chunkObject.transform.position = new Vector3(startX, 0, 0);
            
            var generatedChunk = new GeneratedChunk
            {
                chunkObject = chunkObject,
                chunkData = chunkData,
                startPosition = startX,
                endPosition = startX + chunkData.ChunkLength,
                spawnedObjects = new List<GameObject>()
            };
            
            // Создаем платформы
            CreatePlatforms(generatedChunk);
            
            // Спавним врагов
            SpawnEnemies(generatedChunk);
            
            // Размещаем собираемые предметы
            PlaceCollectibles(generatedChunk);
            
            return generatedChunk;
        }
        
        private void CreatePlatforms(GeneratedChunk chunk)
        {
            foreach (var platformData in chunk.chunkData.Platforms)
            {
                if (platformPrefabMap.TryGetValue(platformData.platformType.ToLower(), out GameObject prefab))
                {
                    var platform = Instantiate(prefab, chunk.chunkObject.transform);
                    platform.transform.localPosition = platformData.position;
                    platform.transform.localScale = platformData.size;
                    
                    // Настройка движущихся платформ
                    if (platformData.isMoving)
                    {
                        var movingPlatform = platform.GetComponent<MovingPlatform>();
                        if (movingPlatform != null)
                        {
                            movingPlatform.SetMovementPattern(platformData.movementPattern);
                        }
                    }
                    
                    chunk.spawnedObjects.Add(platform);
                }
            }
        }
        
        private void SpawnEnemies(GeneratedChunk chunk)
        {
            float enemyDensityMultiplier = settings.GetEnemyDensityAtDistance(state.currentDistance);
            
            foreach (var spawnPoint in chunk.chunkData.EnemySpawns)
            {
                // Проверяем плотность врагов
                if (Random.value > enemyDensityMultiplier)
                    continue;
                    
                if (enemyPrefabMap.TryGetValue(spawnPoint.enemyType.ToLower(), out GameObject prefab))
                {
                    var enemy = Instantiate(prefab, chunk.chunkObject.transform);
                    enemy.transform.localPosition = spawnPoint.position;
                    
                    // Настройка патрулирования
                    if (spawnPoint.isPatrolling)
                    {
                        var patrolComponent = enemy.GetComponent<EnemyPatrol>();
                        if (patrolComponent != null)
                        {
                            patrolComponent.SetPatrolDistance(spawnPoint.patrolDistance);
                        }
                    }
                    
                    chunk.spawnedObjects.Add(enemy);
                }
            }
        }
        
        private void PlaceCollectibles(GeneratedChunk chunk)
        {
            // Размещаем монеты
            foreach (var coinPos in chunk.chunkData.CoinPositions)
            {
                if (coinPrefab != null)
                {
                    var coin = Instantiate(coinPrefab, chunk.chunkObject.transform);
                    coin.transform.localPosition = coinPos;
                    chunk.spawnedObjects.Add(coin);
                }
            }
            
            // Размещаем power-up'ы
            foreach (var powerUpPos in chunk.chunkData.PowerUpPositions)
            {
                if (powerUpPrefabs.Length > 0)
                {
                    var randomPowerUp = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
                    if (randomPowerUp != null)
                    {
                        var powerUp = Instantiate(randomPowerUp, chunk.chunkObject.transform);
                        powerUp.transform.localPosition = powerUpPos;
                        chunk.spawnedObjects.Add(powerUp);
                    }
                }
            }
        }
        
        private void UnloadDistantChunks(float playerPosition)
        {
            for (int i = activeChunks.Count - 1; i >= 0; i--)
            {
                var chunk = activeChunks[i];
                if (chunk.endPosition < playerPosition - chunkUnloadDistance)
                {
                    if (chunk.chunkObject != null)
                        DestroyImmediate(chunk.chunkObject);
                    activeChunks.RemoveAt(i);
                }
            }
        }
        
        private void CheckWorldTransition(float playerDistance)
        {
            float currentDifficulty = settings.GetDifficultyAtDistance(playerDistance);
            OnDifficultyChanged?.Invoke(currentDifficulty);
        }
        
        // Публичные методы для отладки и редактора
        [ContextMenu("Regenerate Current Chunk")]
        public void RegenerateCurrentChunk()
        {
            GenerateNextChunk();
        }
        
        [ContextMenu("Force World Change")]
        public void ForceWorldChange()
        {
            string nextWorld = GetNextWorld();
            state.currentWorld = nextWorld;
            state.worldIndex = (state.worldIndex + 1) % worldOrder.Length;
            OnWorldChanged?.Invoke(nextWorld);
        }
        
        [ContextMenu("Clear All Chunks")]
        public void ClearAllChunks()
        {
            foreach (var chunk in activeChunks)
            {
                if (chunk.chunkObject != null)
                    DestroyImmediate(chunk.chunkObject);
            }
            activeChunks.Clear();
            lastGeneratedDistance = 0f;
        }
        
        // Геттеры для UI и отладки
        public float CurrentDistance => state.currentDistance;
        public string CurrentWorld => state.currentWorld;
        public float PlayerSpeed => state.playerSpeed;
        public int ActiveChunksCount => activeChunks.Count;
        public ChunkDifficulty CurrentDifficulty => GetCurrentDifficulty();
    }

    // Класс для хранения сгенерированного чанка
    [System.Serializable]
    public class GeneratedChunk
    {
        public GameObject chunkObject;
        public LevelChunk chunkData;
        public float startPosition;
        public float endPosition;
        public List<GameObject> spawnedObjects;
    }
}

// ============================================================================
// КОМПОНЕНТЫ ВНЕ NAMESPACE - чтобы Unity их видел в Add Component
// ============================================================================

// Компонент для движущихся платформ
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector2 movementPattern;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private AnimationCurve movementCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    private Vector2 startPosition;
    private float time = 0f;
    
    private void Start()
    {
        startPosition = transform.position;
    }
    
    private void Update()
    {
        time += Time.deltaTime * moveSpeed;
        float curveValue = movementCurve.Evaluate(Mathf.PingPong(time, 1f));
        
        Vector2 offset = movementPattern * curveValue;
        transform.position = startPosition + offset;
    }
    
    public void SetMovementPattern(Vector2 pattern)
    {
        movementPattern = pattern;
    }
}

// Компонент для патрулирующих врагов
