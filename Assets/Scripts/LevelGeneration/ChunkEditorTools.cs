// ============================================================================
// ФАЙЛ: ChunkEditorTools.cs
// ПАПКА: Assets/Scripts/LevelGeneration/
// НАЗНАЧЕНИЕ: Инструменты редактора Unity для создания чанков визуально
//             Добавляет окно "Monster Runner > Chunk Creator" и улучшенный Inspector
// ============================================================================

#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using System.Collections.Generic;
using System.Linq;

namespace MonsterRunner.LevelGeneration.Editor
{
    // Инструмент для создания чанков в сцене
    public class ChunkCreatorWindow : EditorWindow
    {
        private LevelChunk currentChunk;
        private ChunkDatabase database;
        private Vector2 scrollPosition;
        private bool showPlatforms = true;
        private bool showEnemies = true;
        private bool showCollectibles = true;
        
        // Временные данные для создания
        private List<PlatformData> tempPlatforms = new List<PlatformData>();
        private List<SpawnPoint> tempEnemySpawns = new List<SpawnPoint>();
        private List<Vector2> tempCoinPositions = new List<Vector2>();
        private List<Vector2> tempPowerUpPositions = new List<Vector2>();
        
        // Настройки создания
        private ChunkDifficulty selectedDifficulty = ChunkDifficulty.Easy;
        private string selectedWorld = "ZombieMetropolis";
        private string chunkName = "NewChunk";
        private float chunkLength = 300f;
        
        [MenuItem("Monster Runner/Chunk Creator")]
        public static void ShowWindow()
        {
            GetWindow<ChunkCreatorWindow>("Chunk Creator");
        }
        
        private void OnGUI()
        {
            EditorGUILayout.LabelField("🏗️ Создатель чанков", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            DrawChunkSettings();
            EditorGUILayout.Space();
            
            DrawDatabaseSection();
            EditorGUILayout.Space();
            
            DrawSceneTools();
            EditorGUILayout.Space();
            
            DrawChunkContent();
            EditorGUILayout.Space();
            
            DrawSaveSection();
            
            EditorGUILayout.EndScrollView();
        }
        
        private void DrawChunkSettings()
        {
            EditorGUILayout.LabelField("⚙️ Настройки чанка", EditorStyles.boldLabel);
            
            chunkName = EditorGUILayout.TextField("Название чанка:", chunkName);
            selectedDifficulty = (ChunkDifficulty)EditorGUILayout.EnumPopup("Сложность:", selectedDifficulty);
            selectedWorld = EditorGUILayout.TextField("Мир:", selectedWorld);
            chunkLength = EditorGUILayout.FloatField("Длина чанка:", chunkLength);
        }
        
        private void DrawDatabaseSection()
        {
            EditorGUILayout.LabelField("📚 База данных чанков", EditorStyles.boldLabel);
            
            database = (ChunkDatabase)EditorGUILayout.ObjectField("База данных:", database, typeof(ChunkDatabase), false);
            
            if (database != null)
            {
                EditorGUILayout.LabelField($"Всего чанков: {database.name}");
                
                if (GUILayout.Button("🔍 Показать все чанки"))
                {
                    ShowAllChunks();
                }
            }
        }
        
        private void DrawSceneTools()
        {
            EditorGUILayout.LabelField("🎯 Инструменты сцены", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("📊 Сканировать сцену"))
            {
                ScanScene();
            }
            if (GUILayout.Button("🧹 Очистить временные данные"))
            {
                ClearTempData();
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("📐 Показать сетку"))
            {
                ShowGrid();
            }
            if (GUILayout.Button("🎨 Предпросмотр чанка"))
            {
                PreviewChunk();
            }
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawChunkContent()
        {
            // Платформы
            showPlatforms = EditorGUILayout.Foldout(showPlatforms, $"🏗️ Платформы ({tempPlatforms.Count})");
            if (showPlatforms)
            {
                EditorGUI.indentLevel++;
                for (int i = 0; i < tempPlatforms.Count; i++)
                {
                    DrawPlatformData(i);
                }
                
                if (GUILayout.Button("➕ Добавить платформу"))
                {
                    tempPlatforms.Add(new PlatformData(Vector2.zero, Vector2.one, "solid"));
                }
                EditorGUI.indentLevel--;
            }
            
            // Враги
            showEnemies = EditorGUILayout.Foldout(showEnemies, $"👹 Враги ({tempEnemySpawns.Count})");
            if (showEnemies)
            {
                EditorGUI.indentLevel++;
                for (int i = 0; i < tempEnemySpawns.Count; i++)
                {
                    DrawEnemySpawn(i);
                }
                
                if (GUILayout.Button("➕ Добавить врага"))
                {
                    tempEnemySpawns.Add(new SpawnPoint(Vector2.zero, "zombie"));
                }
                EditorGUI.indentLevel--;
            }
            
            // Собираемые предметы
            showCollectibles = EditorGUILayout.Foldout(showCollectibles, $"💰 Предметы ({tempCoinPositions.Count + tempPowerUpPositions.Count})");
            if (showCollectibles)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.LabelField("Монеты:");
                for (int i = 0; i < tempCoinPositions.Count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    tempCoinPositions[i] = EditorGUILayout.Vector2Field($"Монета {i}:", tempCoinPositions[i]);
                    if (GUILayout.Button("❌", GUILayout.Width(30)))
                    {
                        tempCoinPositions.RemoveAt(i);
                        break;
                    }
                    EditorGUILayout.EndHorizontal();
                }
                
                if (GUILayout.Button("➕ Добавить монету"))
                {
                    tempCoinPositions.Add(Vector2.zero);
                }
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Power-ups:");
                for (int i = 0; i < tempPowerUpPositions.Count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    tempPowerUpPositions[i] = EditorGUILayout.Vector2Field($"Power-up {i}:", tempPowerUpPositions[i]);
                    if (GUILayout.Button("❌", GUILayout.Width(30)))
                    {
                        tempPowerUpPositions.RemoveAt(i);
                        break;
                    }
                    EditorGUILayout.EndHorizontal();
                }
                
                if (GUILayout.Button("➕ Добавить power-up"))
                {
                    tempPowerUpPositions.Add(Vector2.zero);
                }
                
                EditorGUI.indentLevel--;
            }
        }
        
        private void DrawPlatformData(int index)
        {
            EditorGUILayout.BeginVertical(GUI.skin.box);
            
            var platform = tempPlatforms[index];
            EditorGUILayout.LabelField($"Платформа {index}:");
            
            platform.position = EditorGUILayout.Vector2Field("Позиция:", platform.position);
            platform.size = EditorGUILayout.Vector2Field("Размер:", platform.size);
            platform.platformType = EditorGUILayout.TextField("Тип:", platform.platformType);
            platform.isMoving = EditorGUILayout.Toggle("Движущаяся:", platform.isMoving);
            
            if (platform.isMoving)
            {
                platform.movementPattern = EditorGUILayout.Vector2Field("Паттерн движения:", platform.movementPattern);
            }
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("🎯 Выбрать из сцены"))
            {
                SelectPlatformFromScene(index);
            }
            if (GUILayout.Button("❌ Удалить"))
            {
                tempPlatforms.RemoveAt(index);
                return;
            }
            EditorGUILayout.EndHorizontal();
            
            tempPlatforms[index] = platform;
            EditorGUILayout.EndVertical();
        }
        
        private void DrawEnemySpawn(int index)
        {
            EditorGUILayout.BeginVertical(GUI.skin.box);
            
            var spawn = tempEnemySpawns[index];
            EditorGUILayout.LabelField($"Враг {index}:");
            
            spawn.position = EditorGUILayout.Vector2Field("Позиция:", spawn.position);
            spawn.enemyType = EditorGUILayout.TextField("Тип врага:", spawn.enemyType);
            spawn.isPatrolling = EditorGUILayout.Toggle("Патрулирует:", spawn.isPatrolling);
            
            if (spawn.isPatrolling)
            {
                spawn.patrolDistance = EditorGUILayout.FloatField("Дистанция патруля:", spawn.patrolDistance);
            }
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("🎯 Выбрать из сцены"))
            {
                SelectEnemyFromScene(index);
            }
            if (GUILayout.Button("❌ Удалить"))
            {
                tempEnemySpawns.RemoveAt(index);
                return;
            }
            EditorGUILayout.EndHorizontal();
            
            tempEnemySpawns[index] = spawn;
            EditorGUILayout.EndVertical();
        }
        
        private void DrawSaveSection()
        {
            EditorGUILayout.LabelField("💾 Сохранение", EditorStyles.boldLabel);
            
            currentChunk = (LevelChunk)EditorGUILayout.ObjectField("Текущий чанк:", currentChunk, typeof(LevelChunk), false);
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("💾 Создать новый чанк"))
            {
                CreateNewChunk();
            }
            if (GUILayout.Button("📝 Обновить существующий"))
            {
                UpdateExistingChunk();
            }
            EditorGUILayout.EndHorizontal();
            
            if (GUILayout.Button("🔄 Загрузить чанк"))
            {
                LoadChunk();
            }
        }
        
        private void ScanScene()
        {
            ClearTempData();
            
            // Сканируем платформы
            var platforms = FindObjectsOfType<GameObject>()
                .Where(go => go.name.ToLower().Contains("platform") || go.CompareTag("Ground"))
                .ToArray();
                
            foreach (var platform in platforms)
            {
                var platformData = new PlatformData(
                    platform.transform.position,
                    platform.transform.localScale,
                    platform.name.ToLower().Contains("moving") ? "moving" : "solid",
                    platform.name.ToLower().Contains("moving")
                );
                tempPlatforms.Add(platformData);
            }
            
            // Сканируем врагов
            var enemies = FindObjectsOfType<GameObject>()
                .Where(go => go.CompareTag("Enemy"))
                .ToArray();
                
            foreach (var enemy in enemies)
            {
                var hasPatrol = enemy.GetComponent<EnemyPatrol>() != null;
                var spawnPoint = new SpawnPoint(
                    enemy.transform.position,
                    enemy.name.ToLower(),
                    hasPatrol,
                    hasPatrol ? 3f : 0f
                );
                tempEnemySpawns.Add(spawnPoint);
            }
            
            // Сканируем монеты
            var coins = FindObjectsOfType<GameObject>()
                .Where(go => go.CompareTag("Collectible") && go.name.ToLower().Contains("coin"))
                .ToArray();
                
            foreach (var coin in coins)
            {
                tempCoinPositions.Add(coin.transform.position);
            }
            
            // Сканируем power-ups
            var powerUps = FindObjectsOfType<GameObject>()
                .Where(go => go.CompareTag("Collectible") && !go.name.ToLower().Contains("coin"))
                .ToArray();
                
            foreach (var powerUp in powerUps)
            {
                tempPowerUpPositions.Add(powerUp.transform.position);
            }
            
            Debug.Log($"Отсканировано: {tempPlatforms.Count} платформ, {tempEnemySpawns.Count} врагов, {tempCoinPositions.Count} монет, {tempPowerUpPositions.Count} power-ups");
        }
        
        private void ClearTempData()
        {
            tempPlatforms.Clear();
            tempEnemySpawns.Clear();
            tempCoinPositions.Clear();
            tempPowerUpPositions.Clear();
        }
        
        private void SelectPlatformFromScene(int index)
        {
            if (Selection.activeGameObject != null)
            {
                var go = Selection.activeGameObject;
                var platform = tempPlatforms[index];
                platform.position = go.transform.position;
                platform.size = go.transform.localScale;
                platform.platformType = go.name.ToLower();
                tempPlatforms[index] = platform;
            }
        }
        
        private void SelectEnemyFromScene(int index)
        {
            if (Selection.activeGameObject != null)
            {
                var go = Selection.activeGameObject;
                var spawn = tempEnemySpawns[index];
                spawn.position = go.transform.position;
                spawn.enemyType = go.name.ToLower();
                
                var patrol = go.GetComponent<EnemyPatrol>();
                if (patrol != null)
                {
                    spawn.isPatrolling = true;
                    spawn.patrolDistance = 3f; // Default value
                }
                
                tempEnemySpawns[index] = spawn;
            }
        }
        
        private void ShowGrid()
        {
            // Создаем визуальную сетку в Scene View
            SceneView.duringSceneGui += DrawSceneGrid;
            SceneView.RepaintAll();
        }
        
        private void DrawSceneGrid(SceneView sceneView)
        {
            Handles.color = Color.gray;
            
            // Рисуем сетку
            for (int x = -50; x <= 50; x += 5)
            {
                Handles.DrawLine(new Vector3(x, -20, 0), new Vector3(x, 20, 0));
            }
            
            for (int y = -20; y <= 20; y += 5)
            {
                Handles.DrawLine(new Vector3(-50, y, 0), new Vector3(50, y, 0));
            }
            
            Handles.color = Color.white;
        }
        
        private void PreviewChunk()
        {
            // Создаем временный предпросмотр чанка в сцене
            var previewParent = new GameObject($"PREVIEW_{chunkName}");
            previewParent.transform.position = Vector3.zero;
            
            // Создаем примитивы для предпросмотра
            foreach (var platform in tempPlatforms)
            {
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(previewParent.transform);
                cube.transform.localPosition = platform.position;
                cube.transform.localScale = platform.size;
                cube.GetComponent<Renderer>().material.color = Color.green;
                cube.name = $"Platform_{platform.platformType}";
            }
            
            foreach (var enemy in tempEnemySpawns)
            {
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.transform.SetParent(previewParent.transform);
                sphere.transform.localPosition = enemy.position;
                sphere.GetComponent<Renderer>().material.color = Color.red;
                sphere.name = $"Enemy_{enemy.enemyType}";
            }
            
            foreach (var coin in tempCoinPositions)
            {
                var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cylinder.transform.SetParent(previewParent.transform);
                cylinder.transform.localPosition = coin;
                cylinder.transform.localScale = Vector3.one * 0.5f;
                cylinder.GetComponent<Renderer>().material.color = Color.yellow;
                cylinder.name = "Coin";
            }
            
            Selection.activeGameObject = previewParent;
            SceneView.FrameLastActiveSceneView();
        }
        
        private void CreateNewChunk()
        {
            if (string.IsNullOrEmpty(chunkName))
            {
                EditorUtility.DisplayDialog("Ошибка", "Введите название чанка!", "OK");
                return;
            }
            
            var chunk = CreateInstance<LevelChunk>();
            
            // Используем рефлексию для установки приватных полей
            var chunkType = typeof(LevelChunk);
            
            SetPrivateField(chunk, "chunkId", chunkName);
            SetPrivateField(chunk, "difficulty", selectedDifficulty);
            SetPrivateField(chunk, "worldTheme", selectedWorld);
            SetPrivateField(chunk, "chunkLength", chunkLength);
            SetPrivateField(chunk, "platforms", tempPlatforms.ToArray());
            SetPrivateField(chunk, "enemySpawns", tempEnemySpawns.ToArray());
            SetPrivateField(chunk, "coinPositions", tempCoinPositions.ToArray());
            SetPrivateField(chunk, "powerUpPositions", tempPowerUpPositions.ToArray());
            SetPrivateField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Smooth });
            SetPrivateField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Smooth });
            SetPrivateField(chunk, "weight", 1f);
            
            string path = $"Assets/ScriptableObjects/Chunks/{selectedWorld}_{chunkName}.asset";
            AssetDatabase.CreateAsset(chunk, path);
            AssetDatabase.SaveAssets();
            
            currentChunk = chunk;
            Selection.activeObject = chunk;
            
            EditorUtility.DisplayDialog("Успех", $"Чанк '{chunkName}' создан по пути:\n{path}", "OK");
        }
        
        private void UpdateExistingChunk()
        {
            if (currentChunk == null)
            {
                EditorUtility.DisplayDialog("Ошибка", "Выберите чанк для обновления!", "OK");
                return;
            }
            
            SetPrivateField(currentChunk, "platforms", tempPlatforms.ToArray());
            SetPrivateField(currentChunk, "enemySpawns", tempEnemySpawns.ToArray());
            SetPrivateField(currentChunk, "coinPositions", tempCoinPositions.ToArray());
            SetPrivateField(currentChunk, "powerUpPositions", tempPowerUpPositions.ToArray());
            
            EditorUtility.SetDirty(currentChunk);
            AssetDatabase.SaveAssets();
            
            EditorUtility.DisplayDialog("Успех", "Чанк обновлен!", "OK");
        }
        
        private void LoadChunk()
        {
            if (currentChunk == null)
            {
                EditorUtility.DisplayDialog("Ошибка", "Выберите чанк для загрузки!", "OK");
                return;
            }
            
            chunkName = currentChunk.ChunkId;
            selectedDifficulty = currentChunk.Difficulty;
            selectedWorld = currentChunk.WorldTheme;
            chunkLength = currentChunk.ChunkLength;
            
            tempPlatforms = new List<PlatformData>(currentChunk.Platforms);
            tempEnemySpawns = new List<SpawnPoint>(currentChunk.EnemySpawns);
            tempCoinPositions = new List<Vector2>(currentChunk.CoinPositions);
            tempPowerUpPositions = new List<Vector2>(currentChunk.PowerUpPositions);
            
            Debug.Log($"Чанк '{chunkName}' загружен!");
        }
        
        private void ShowAllChunks()
        {
            if (database == null) return;
            
            ChunkViewerWindow.ShowWindow(database);
        }
        
        private void SetPrivateField(object obj, string fieldName, object value)
        {
            var field = obj.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(obj, value);
            }
        }
    }
    
    // Окно просмотра всех чанков
    public class ChunkViewerWindow : EditorWindow
    {
        private ChunkDatabase database;
        private Vector2 scrollPosition;
        private string searchFilter = "";
        private ChunkDifficulty difficultyFilter = ChunkDifficulty.Easy;
        private bool useFilter = false;
        
        public static void ShowWindow(ChunkDatabase db)
        {
            var window = GetWindow<ChunkViewerWindow>("Chunk Viewer");
            window.database = db;
        }
        
        private void OnGUI()
        {
            if (database == null)
            {
                EditorGUILayout.LabelField("База данных не выбрана");
                return;
            }
            
            EditorGUILayout.LabelField("🔍 Просмотр чанков", EditorStyles.boldLabel);
            
            // Фильтры
            EditorGUILayout.BeginHorizontal();
            searchFilter = EditorGUILayout.TextField("Поиск:", searchFilter);
            useFilter = EditorGUILayout.Toggle("Фильтр по сложности:", useFilter);
            if (useFilter)
            {
                difficultyFilter = (ChunkDifficulty)EditorGUILayout.EnumPopup(difficultyFilter);
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField($"База данных: {database.name}");
            EditorGUILayout.LabelField("Для просмотра чанков используйте Inspector базы данных");
            
            if (GUILayout.Button("📝 Открыть в Inspector"))
            {
                Selection.activeObject = database;
            }
            
            EditorGUILayout.EndScrollView();
        }
    }
    
    // Custom Inspector для LevelChunk
    [CustomEditor(typeof(LevelChunk))]
    public class LevelChunkEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("🛠️ Инструменты чанка", EditorStyles.boldLabel);
            
            var chunk = (LevelChunk)target;
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("🎨 Предпросмотр"))
            {
                PreviewChunkInScene(chunk);
            }
            if (GUILayout.Button("📋 Копировать данные"))
            {
                CopyChunkData(chunk);
            }
            EditorGUILayout.EndHorizontal();
            
            if (GUILayout.Button("📊 Показать статистику"))
            {
                ShowChunkStats(chunk);
            }
        }
        
        private void PreviewChunkInScene(LevelChunk chunk)
        {
            var previewParent = new GameObject($"PREVIEW_{chunk.ChunkId}");
            
            foreach (var platform in chunk.Platforms)
            {
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(previewParent.transform);
                cube.transform.localPosition = platform.position;
                cube.transform.localScale = platform.size;
                cube.GetComponent<Renderer>().material.color = Color.green;
            }
            
            Selection.activeGameObject = previewParent;
            SceneView.FrameLastActiveSceneView();
        }
        
        private void CopyChunkData(LevelChunk chunk)
        {
            string data = $"Чанк: {chunk.ChunkId}\n";
            data += $"Сложность: {chunk.Difficulty}\n";
            data += $"Мир: {chunk.WorldTheme}\n";
            data += $"Платформы: {chunk.Platforms.Length}\n";
            data += $"Враги: {chunk.EnemySpawns.Length}\n";
            data += $"Монеты: {chunk.CoinPositions.Length}\n";
            data += $"Power-ups: {chunk.PowerUpPositions.Length}";
            
            GUIUtility.systemCopyBuffer = data;
            Debug.Log("Данные чанка скопированы в буфер обмена");
        }
        
        private void ShowChunkStats(LevelChunk chunk)
        {
            string stats = $"📊 Статистика чанка '{chunk.ChunkId}':\n\n";
            stats += $"🏗️ Платформы: {chunk.Platforms.Length}\n";
            stats += $"👹 Враги: {chunk.EnemySpawns.Length}\n";
            stats += $"💰 Монеты: {chunk.CoinPositions.Length}\n";
            stats += $"⭐ Power-ups: {chunk.PowerUpPositions.Length}\n";
            stats += $"📏 Длина: {chunk.ChunkLength}м\n";
            stats += $"🎯 Сложность: {chunk.Difficulty}\n";
            stats += $"🌍 Мир: {chunk.WorldTheme}";
            
            EditorUtility.DisplayDialog("Статистика чанка", stats, "OK");
        }
    }

    // Быстрая настройка проекта
    public static class QuickSetupUtility
    {
        [MenuItem("Monster Runner/🚀 Быстрая настройка генерации")]
        public static void QuickSetup()
        {
            // Проверяем, не происходит ли сейчас компиляция
            if (EditorApplication.isCompiling)
            {
                Debug.LogWarning("⏳ Подождите окончания компиляции и попробуйте снова");
                return;
            }

            // Ждем когда Unity закончит обновление ассетов
            EditorApplication.delayCall += () =>
            {
                EditorApplication.delayCall += () => // Двойная задержка для надежности
                {
                    PerformQuickSetup();
                };
            };
        }

        private static void PerformQuickSetup()
        {
            try
            {
                Debug.Log("🚀 Начинаем быструю настройку...");
                
                // Создаем папки
                CreateFolders();
                Debug.Log("📁 Папки созданы");
                
                // Создаем настройки с базовыми кривыми
                var settings = CreateDefaultSettings();
                string settingsPath = "Assets/ScriptableObjects/LevelGenerationSettings.asset";
                
                // Проверяем существует ли уже файл
                if (AssetDatabase.LoadAssetAtPath(settingsPath, typeof(LevelGenerationSettings)) == null)
                {
                    AssetDatabase.CreateAsset(settings, settingsPath);
                    Debug.Log("⚙️ Настройки созданы");
                }
                else
                {
                    Debug.Log("⚙️ Настройки уже существуют, пропускаем");
                }
                
                // Создаем пустую базу данных
                var database = ScriptableObject.CreateInstance<ChunkDatabase>();
                string databasePath = "Assets/ScriptableObjects/ChunkDatabase.asset";
                
                if (AssetDatabase.LoadAssetAtPath(databasePath, typeof(ChunkDatabase)) == null)
                {
                    AssetDatabase.CreateAsset(database, databasePath);
                    Debug.Log("📚 База данных создана");
                }
                else
                {
                    Debug.Log("📚 База данных уже существует, пропускаем");
                }
                
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                
                Debug.Log("🎉 Быстрая настройка завершена успешно!");
                Debug.Log("📁 Файлы находятся в Assets/ScriptableObjects/");
                Debug.Log("🔧 Теперь создайте префабы и чанки через Chunk Creator!");
                
                // Выделяем созданную папку
                var folder = AssetDatabase.LoadAssetAtPath<Object>("Assets/ScriptableObjects");
                if (folder != null)
                {
                    Selection.activeObject = folder;
                    EditorGUIUtility.PingObject(folder);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ Ошибка при быстрой настройке: {e.Message}");
                Debug.LogError("Попробуйте перезапустить Unity или создать файлы вручную");
            }
        }
        
        private static void CreateFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
                AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
                
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Chunks"))
                AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Chunks");
        }
        
        private static LevelGenerationSettings CreateDefaultSettings()
        {
            var settings = ScriptableObject.CreateInstance<LevelGenerationSettings>();
            
            // Создаем базовые кривые через рефлексию
            var difficultyByDistance = new AnimationCurve();
            difficultyByDistance.AddKey(0f, 0f);      // Начало - легко
            difficultyByDistance.AddKey(0.5f, 0.3f);  // 500м - легко-средне
            difficultyByDistance.AddKey(1f, 0.6f);    // 1000м - средне
            difficultyByDistance.AddKey(2f, 0.8f);    // 2000м - сложно
            difficultyByDistance.AddKey(5f, 1f);      // 5000м+ - максимум
            
            var enemyDensityByDistance = new AnimationCurve();
            enemyDensityByDistance.AddKey(0f, 0.5f);   // Начало - мало врагов
            enemyDensityByDistance.AddKey(1f, 0.8f);   // 1000м - больше врагов
            enemyDensityByDistance.AddKey(3f, 1f);     // 3000м+ - максимум врагов
            
            SetPrivateField(settings, "basePlayerSpeed", 5f);
            SetPrivateField(settings, "speedIncreaseRate", 0.1f);
            SetPrivateField(settings, "maxSpeed", 15f);
            SetPrivateField(settings, "chunkLength", 300f);
            SetPrivateField(settings, "minSafeSpawnDistance", 2f);
            SetPrivateField(settings, "worldChangeDistance", 1000f);
            SetPrivateField(settings, "portalWarningDistance", 50f);
            SetPrivateField(settings, "baseEnemySpawnRate", 1f);
            SetPrivateField(settings, "difficultyByDistance", difficultyByDistance);
            SetPrivateField(settings, "enemyDensityByDistance", enemyDensityByDistance);
            
            return settings;
        }
        
        private static void SetPrivateField(object obj, string fieldName, object value)
        {
            var field = obj.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(obj, value);
            }
        }
    }
}
#endif