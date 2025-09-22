// ============================================================================
// ФАЙЛ: ChunkExamples.cs
// ПАПКА: Assets/Scripts/LevelGeneration/
// НАЗНАЧЕНИЕ: Готовые примеры чанков разной сложности для быстрого старта
//             Можно использовать как шаблоны или изучать принципы дизайна
// ============================================================================

using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace MonsterRunner.LevelGeneration.Examples
{
    // Статический класс с примерами конфигураций чанков
    public static class ChunkExamples
    {
        // 📋 ПРИМЕР 1: Простой туториальный чанк
        public static LevelChunk CreateTutorialChunk()
        {
            var chunk = ScriptableObject.CreateInstance<LevelChunk>();
            
            // Основная информация
            SetChunkField(chunk, "chunkId", "tutorial_basic_01");
            SetChunkField(chunk, "difficulty", ChunkDifficulty.Tutorial);
            SetChunkField(chunk, "worldTheme", "ZombieMetropolis");
            SetChunkField(chunk, "chunkLength", 200f);
            
            // Простые платформы для обучения
            var platforms = new PlatformData[]
            {
                new PlatformData(new Vector2(0, 0), new Vector2(10, 1), "solid"),      // Стартовая платформа
                new PlatformData(new Vector2(15, 0), new Vector2(8, 1), "solid"),     // Базовая платформа
                new PlatformData(new Vector2(28, 2), new Vector2(6, 1), "solid"),     // Поднятая платформа (обучение прыжкам)
                new PlatformData(new Vector2(40, 0), new Vector2(12, 1), "solid"),    // Финишная платформа
            };
            
            // Один простой враг для обучения стрельбе
            var enemies = new SpawnPoint[]
            {
                new SpawnPoint(new Vector2(20, 1), "zombie", false, 0f)
            };
            
            // Монеты для обучения сбору (расставлены безопасно)
            var coins = new Vector2[]
            {
                new Vector2(10, 2),   // Над стартовой платформой
                new Vector2(25, 1),   // Перед прыжком
                new Vector2(35, 3),   // Высоко, но достижимо
                new Vector2(45, 2)    // На финишной секции
            };
            
            SetChunkField(chunk, "platforms", platforms);
            SetChunkField(chunk, "enemySpawns", enemies);
            SetChunkField(chunk, "coinPositions", coins);
            SetChunkField(chunk, "powerUpPositions", new Vector2[0]); // Пока без power-ups
            SetChunkField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Smooth });
            SetChunkField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Smooth });
            SetChunkField(chunk, "minDistanceToUse", 0f);
            SetChunkField(chunk, "maxDistanceToUse", 500f);
            SetChunkField(chunk, "weight", 3f); // Высокий вес для туториала
            SetChunkField(chunk, "requiresSpecialUnlock", false);
            
            return chunk;
        }
        
        // 📋 ПРИМЕР 2: Средней сложности чанк с пропастями
        public static LevelChunk CreateMediumChunk()
        {
            var chunk = ScriptableObject.CreateInstance<LevelChunk>();
            
            SetChunkField(chunk, "chunkId", "zombie_medium_gaps_01");
            SetChunkField(chunk, "difficulty", ChunkDifficulty.Medium);
            SetChunkField(chunk, "worldTheme", "ZombieMetropolis");
            SetChunkField(chunk, "chunkLength", 300f);
            
            // Платформы с пропастями разной сложности
            var platforms = new PlatformData[]
            {
                new PlatformData(new Vector2(0, 0), new Vector2(8, 1), "solid"),       // Старт
                new PlatformData(new Vector2(12, 0), new Vector2(5, 1), "solid"),      // Пропасть 4м - проходимо
                new PlatformData(new Vector2(22, 1), new Vector2(4, 1), "solid"),      // Поднятая платформа
                new PlatformData(new Vector2(30, -1), new Vector2(6, 1), "solid"),     // Опущенная платформа
                new PlatformData(new Vector2(40, 0), new Vector2(8, 1), "solid"),      // Средняя платформа
                new PlatformData(new Vector2(52, 2), new Vector2(4, 1), "moving", true, new Vector2(0, 2)), // Движущаяся вертикально
                new PlatformData(new Vector2(62, 0), new Vector2(10, 1), "solid")      // Финиш
            };
            
            // Враги разных типов
            var enemies = new SpawnPoint[]
            {
                new SpawnPoint(new Vector2(8, 1), "zombie", false),           // Простой враг
                new SpawnPoint(new Vector2(25, 2), "zombie", true, 3f),       // Патрулирующий
                new SpawnPoint(new Vector2(45, 1), "zombiedog", false),       // Быстрый враг (если есть)
                new SpawnPoint(new Vector2(55, 3), "bat", false)              // Летающий враг
            };
            
            // Монеты в рискованных, но достижимых местах
            var coins = new Vector2[]
            {
                new Vector2(10, 2),      // Над пропастью (но безопасно)
                new Vector2(18, 1),      // Перед сложным прыжком
                new Vector2(35, 2),      // Высоко, требует прыжка
                new Vector2(48, 1),      // Обычное место
                new Vector2(58, 3)       // На движущейся платформе
            };
            
            // Первый power-up для помощи
            var powerUps = new Vector2[]
            {
                new Vector2(35, 1)       // Щит или дополнительное здоровье
            };
            
            SetChunkField(chunk, "platforms", platforms);
            SetChunkField(chunk, "enemySpawns", enemies);
            SetChunkField(chunk, "coinPositions", coins);
            SetChunkField(chunk, "powerUpPositions", powerUps);
            SetChunkField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Smooth, ConnectionType.Gap });
            SetChunkField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Smooth, ConnectionType.Gap });
            SetChunkField(chunk, "minDistanceToUse", 500f);
            SetChunkField(chunk, "maxDistanceToUse", 1500f);
            SetChunkField(chunk, "weight", 1f);
            SetChunkField(chunk, "requiresSpecialUnlock", false);
            
            return chunk;
        }
        
        // 📋 ПРИМЕР 3: Сложный чанк с множеством препятствий
        public static LevelChunk CreateHardChunk()
        {
            var chunk = ScriptableObject.CreateInstance<LevelChunk>();
            
            SetChunkField(chunk, "chunkId", "vampire_hard_gauntlet_01");
            SetChunkField(chunk, "difficulty", ChunkDifficulty.Hard);
            SetChunkField(chunk, "worldTheme", "VampireKingdom");
            SetChunkField(chunk, "chunkLength", 350f);
            
            // Сложная конфигурация платформ - "полоса препятствий"
            var platforms = new PlatformData[]
            {
                new PlatformData(new Vector2(0, 0), new Vector2(6, 1), "solid"),       // Старт
                // Серия точных прыжков
                new PlatformData(new Vector2(10, 1), new Vector2(3, 1), "solid"),      // Маленькая платформа
                new PlatformData(new Vector2(16, 2), new Vector2(3, 1), "solid"),      // Выше
                new PlatformData(new Vector2(22, 1), new Vector2(3, 1), "solid"),      // Вниз
                new PlatformData(new Vector2(28, 0), new Vector2(4, 1), "solid"),      // На уровне
                // Движущиеся платформы
                new PlatformData(new Vector2(35, 1), new Vector2(3, 1), "moving", true, new Vector2(4, 0)), // Горизонтально
                new PlatformData(new Vector2(42, 2), new Vector2(3, 1), "moving", true, new Vector2(0, 3)), // Вертикально
                // Финальная сложная секция
                new PlatformData(new Vector2(50, 0), new Vector2(8, 1), "solid"),      // Отдых перед финалом
                new PlatformData(new Vector2(62, 2), new Vector2(5, 1), "breakable"),  // Разрушающаяся (если реализовано)
                new PlatformData(new Vector2(70, 0), new Vector2(10, 1), "solid")      // Финиш
            };
            
            // Много разнообразных врагов для создания хаоса
            var enemies = new SpawnPoint[]
            {
                new SpawnPoint(new Vector2(5, 1), "skeleton", true, 2f),       // Патрулирующий скелет
                new SpawnPoint(new Vector2(15, 3), "bat", false),              // Летучая мышь
                new SpawnPoint(new Vector2(25, 2), "vampire", false),          // Вампир
                new SpawnPoint(new Vector2(32, 1), "skeleton", false),         // Еще скелет
                new SpawnPoint(new Vector2(45, 4), "bat", false),              // Еще летучая мышь
                new SpawnPoint(new Vector2(55, 1), "vampirelord", true, 4f),   // Мини-босс с патрулем
                new SpawnPoint(new Vector2(65, 3), "ghost", false)             // Призрак
            };
            
            // Монеты в очень рискованных местах (высокая награда за навык)
            var coins = new Vector2[]
            {
                new Vector2(8, 2),    // Над пропастью
                new Vector2(14, 3),   // Очень высоко
                new Vector2(20, 2),   // Между врагами
                new Vector2(26, 2),   // Рискованное место
                new Vector2(38, 3),   // На движущейся платформе
                new Vector2(48, 3),   // Высоко
                new Vector2(58, 2),   // Перед мини-боссом
                new Vector2(67, 4)    // На разрушающейся платформе
            };
            
            // Мощные power-up'ы для помощи в сложной секции
            var powerUps = new Vector2[]
            {
                new Vector2(18, 1),   // Щит перед сложной секцией
                new Vector2(52, 2)    // Сильное оружие перед мини-боссом
            };
            
            SetChunkField(chunk, "platforms", platforms);
            SetChunkField(chunk, "enemySpawns", enemies);
            SetChunkField(chunk, "coinPositions", coins);
            SetChunkField(chunk, "powerUpPositions", powerUps);
            SetChunkField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Gap, ConnectionType.Elevation });
            SetChunkField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Smooth, ConnectionType.Gap, ConnectionType.Elevation });
            SetChunkField(chunk, "minDistanceToUse", 1000f);
            SetChunkField(chunk, "maxDistanceToUse", float.MaxValue);
            SetChunkField(chunk, "weight", 0.8f); // Немного реже
            SetChunkField(chunk, "requiresSpecialUnlock", false);
            
            return chunk;
        }
        
        // 📋 ПРИМЕР 4: Переходный чанк между мирами
        public static LevelChunk CreateTransitionChunk()
        {
            var chunk = ScriptableObject.CreateInstance<LevelChunk>();
            
            SetChunkField(chunk, "chunkId", "transition_zombie_to_vampire");
            SetChunkField(chunk, "difficulty", ChunkDifficulty.Medium);
            SetChunkField(chunk, "worldTheme", "Transition");
            SetChunkField(chunk, "chunkLength", 250f);
            
            // Простые платформы для безопасного перехода
            var platforms = new PlatformData[]
            {
                new PlatformData(new Vector2(0, 0), new Vector2(12, 1), "solid"),        // Подход к порталу
                new PlatformData(new Vector2(15, 0), new Vector2(8, 1), "portal"),       // Платформа с порталом
                new PlatformData(new Vector2(28, 0), new Vector2(15, 1), "solid")        // После портала
            };
            
            // Минимум врагов - это передышка между мирами
            var enemies = new SpawnPoint[]
            {
                new SpawnPoint(new Vector2(10, 1), "portalguardian", false) // Особый враг-страж портала
            };
            
            // Бонусные монеты за успешный переход
            var coins = new Vector2[]
            {
                new Vector2(8, 2),    // Перед порталом
                new Vector2(20, 2),   // У портала
                new Vector2(35, 2)    // После портала
            };
            
            // Гарантированный power-up для подготовки к новому миру
            var powerUps = new Vector2[]
            {
                new Vector2(20, 1)    // Восстановление здоровья или щит
            };
            
            SetChunkField(chunk, "platforms", platforms);
            SetChunkField(chunk, "enemySpawns", enemies);
            SetChunkField(chunk, "coinPositions", coins);
            SetChunkField(chunk, "powerUpPositions", powerUps);
            SetChunkField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Portal });
            SetChunkField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Smooth, ConnectionType.Gap });
            SetChunkField(chunk, "minDistanceToUse", 0f);
            SetChunkField(chunk, "maxDistanceToUse", float.MaxValue);
            SetChunkField(chunk, "weight", 1f);
            SetChunkField(chunk, "requiresSpecialUnlock", false);
            
            return chunk;
        }
        
        // 📋 ПРИМЕР 5: Экстремальный чанк для поздней игры
        public static LevelChunk CreateExtremeChunk()
        {
            var chunk = ScriptableObject.CreateInstance<LevelChunk>();
            
            SetChunkField(chunk, "chunkId", "yeti_extreme_blizzard_01");
            SetChunkField(chunk, "difficulty", ChunkDifficulty.Extreme);
            SetChunkField(chunk, "worldTheme", "YetiHeights");
            SetChunkField(chunk, "chunkLength", 400f);
            
            // Экстремально сложная конфигурация - для мастеров игры
            var platforms = new PlatformData[]
            {
                new PlatformData(new Vector2(0, 0), new Vector2(4, 1), "ice"),         // Скользкий старт
                // Серия экстремальных прыжков
                new PlatformData(new Vector2(8, 2), new Vector2(2, 1), "ice"),         // Маленькая ледяная
                new PlatformData(new Vector2(14, 1), new Vector2(2, 1), "moving", true, new Vector2(3, 2)), // Движущаяся сложно
                new PlatformData(new Vector2(20, 3), new Vector2(2, 1), "ice"),        // Очень высоко
                new PlatformData(new Vector2(26, 0), new Vector2(3, 1), "breakable"),  // Разрушающаяся
                new PlatformData(new Vector2(33, 2), new Vector2(2, 1), "moving", true, new Vector2(0, 4)), // Движущаяся вертикально быстро
                new PlatformData(new Vector2(39, 1), new Vector2(2, 1), "ice"),        // Скользкая
                // Финальная экстремальная секция
                new PlatformData(new Vector2(45, 3), new Vector2(3, 1), "moving", true, new Vector2(5, 0)), // Движущаяся горизонтально
                new PlatformData(new Vector2(52, 0), new Vector2(4, 1), "ice"),        // Ледяная
                new PlatformData(new Vector2(60, 2), new Vector2(3, 1), "breakable"),  // Разрушающаяся высоко
                new PlatformData(new Vector2(68, 1), new Vector2(8, 1), "solid")       // Финиш (наконец нормальная!)
            };
            
            // Армия врагов разных типов
            var enemies = new SpawnPoint[]
            {
                new SpawnPoint(new Vector2(6, 1), "icezombie", false),          // Ледяной зомби
                new SpawnPoint(new Vector2(12, 3), "yetiSmall", true, 2f),      // Маленький йети
                new SpawnPoint(new Vector2(18, 4), "icebat", false),            // Ледяная летучая мышь  
                new SpawnPoint(new Vector2(24, 2), "frostArcher", false),       // Стрелок льдом
                new SpawnPoint(new Vector2(31, 1), "iceSpitter", false),        // Плюющий льдом
                new SpawnPoint(new Vector2(37, 3), "icebat", false),            // Еще летучая мышь
                new SpawnPoint(new Vector2(43, 4), "frostMage", false),         // Ледяной маг
                new SpawnPoint(new Vector2(50, 2), "yetiLarge", true, 5f),      // БОЛЬШОЙ йети (мини-босс)
                new SpawnPoint(new Vector2(58, 3), "iceElemental", false),      // Ледяной элементаль
                new SpawnPoint(new Vector2(65, 2), "blizzardSpirit", false)     // Дух метели
            };
            
            // Множество монет в экстремально опасных местах
            var coins = new Vector2[]
            {
                new Vector2(6, 3),    // Над врагом
                new Vector2(12, 4),   // На движущейся платформе
                new Vector2(18, 5),   // Очень высоко
                new Vector2(24, 1),   // На разрушающейся
                new Vector2(35, 5),   // На движущейся очень высоко
                new Vector2(41, 2),   // Между врагами
                new Vector2(48, 4),   // Возле большого йети
                new Vector2(62, 4),   // На разрушающейся высоко
                new Vector2(72, 3)    // Награда за прохождение
            };
            
            // Мощные power-up'ы для выживания
            var powerUps = new Vector2[]
            {
                new Vector2(15, 2),   // Временная неуязвимость
                new Vector2(54, 1),   // Мощное оружие против большого йети
                new Vector2(70, 2)    // Дополнительная жизнь - заслуженная награда!
            };
            
            SetChunkField(chunk, "platforms", platforms);
            SetChunkField(chunk, "enemySpawns", enemies);
            SetChunkField(chunk, "coinPositions", coins);
            SetChunkField(chunk, "powerUpPositions", powerUps);
            SetChunkField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Gap, ConnectionType.Elevation });
            SetChunkField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Gap, ConnectionType.Elevation });
            SetChunkField(chunk, "minDistanceToUse", 2000f); // Только после 2км!
            SetChunkField(chunk, "maxDistanceToUse", float.MaxValue);
            SetChunkField(chunk, "weight", 0.3f); // Очень редко появляется
            SetChunkField(chunk, "requiresSpecialUnlock", false);
            
            return chunk;
        }
        
        // 📋 ПРИМЕР 6: Бонусный чанк с множеством монет
        public static LevelChunk CreateBonusChunk()
        {
            var chunk = ScriptableObject.CreateInstance<LevelChunk>();
            
            SetChunkField(chunk, "chunkId", "bonus_coin_rain");
            SetChunkField(chunk, "difficulty", ChunkDifficulty.Easy);
            SetChunkField(chunk, "worldTheme", "ZombieMetropolis");
            SetChunkField(chunk, "chunkLength", 200f);
            
            // Простые платформы - фокус на сборе монет, а не на сложности
            var platforms = new PlatformData[]
            {
                new PlatformData(new Vector2(0, 0), new Vector2(8, 1), "solid"),
                new PlatformData(new Vector2(12, 1), new Vector2(6, 1), "solid"),
                new PlatformData(new Vector2(22, 0), new Vector2(8, 1), "solid"),
                new PlatformData(new Vector2(34, 2), new Vector2(6, 1), "solid"),
                new PlatformData(new Vector2(44, 0), new Vector2(10, 1), "solid")
            };
            
            // Минимум врагов - это бонус-зона!
            var enemies = new SpawnPoint[]
            {
                new SpawnPoint(new Vector2(30, 1), "zombie", false) // Один враг для острастки
            };
            
            // МНОГО монет - "дождь монет"
            var coins = new Vector2[]
            {
                // Первая секция
                new Vector2(5, 2), new Vector2(7, 3), new Vector2(9, 2),
                // Вторая секция  
                new Vector2(15, 3), new Vector2(17, 2), new Vector2(19, 4),
                // Третья секция
                new Vector2(25, 2), new Vector2(27, 3), new Vector2(29, 1),
                // Четвертая секция (высоко)
                new Vector2(37, 4), new Vector2(39, 5), new Vector2(41, 3),
                // Финальная секция
                new Vector2(47, 2), new Vector2(49, 3), new Vector2(51, 1)
            };
            
            // Бонусный power-up
            var powerUps = new Vector2[]
            {
                new Vector2(25, 3) // Магнит монет или удвоение монет
            };
            
            SetChunkField(chunk, "platforms", platforms);
            SetChunkField(chunk, "enemySpawns", enemies);
            SetChunkField(chunk, "coinPositions", coins);
            SetChunkField(chunk, "powerUpPositions", powerUps);
            SetChunkField(chunk, "validConnections", new ConnectionType[] { ConnectionType.Smooth });
            SetChunkField(chunk, "validPreviousConnections", new ConnectionType[] { ConnectionType.Smooth });
            SetChunkField(chunk, "minDistanceToUse", 200f);
            SetChunkField(chunk, "maxDistanceToUse", float.MaxValue);
            SetChunkField(chunk, "weight", 0.2f); // Редкий, но приятный сюрприз
            SetChunkField(chunk, "requiresSpecialUnlock", false);
            
            return chunk;
        }
        
        // Вспомогательный метод для установки приватных полей через рефлексию
        private static void SetChunkField(LevelChunk chunk, string fieldName, object value)
        {
            var field = typeof(LevelChunk).GetField(fieldName, 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(chunk, value);
            }
            else
            {
                Debug.LogWarning($"Поле '{fieldName}' не найдено в LevelChunk");
            }
        }
        
        // 🛠️ Метод для создания полного набора примеров
        public static LevelChunk[] CreateAllExamples()
        {
            return new LevelChunk[]
            {
                CreateTutorialChunk(),
                CreateMediumChunk(),
                CreateHardChunk(),
                CreateTransitionChunk(),
                CreateExtremeChunk(),
                CreateBonusChunk()
            };
        }

#if UNITY_EDITOR
        // 🚀 Кнопка для создания примеров в проекте
        [MenuItem("Monster Runner/📦 Создать примеры чанков")]
        public static void CreateExampleChunks()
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
                EditorApplication.delayCall += () => // Двойная задержка
                {
                    PerformCreateExamples();
                };
            };
        }

        private static void PerformCreateExamples()
        {
            try
            {
                Debug.Log("📦 Начинаем создание примеров чанков...");
                
                // Убеждаемся что папки существуют
                CreateFoldersForExamples();
                
                // Создаем все примеры
                var examples = CreateAllExamples();
                
                for (int i = 0; i < examples.Length; i++)
                {
                    var chunk = examples[i];
                    string path = $"Assets/ScriptableObjects/Chunks/Examples/Example_{chunk.ChunkId}.asset";
                    
                    // Проверяем не существует ли уже
                    if (AssetDatabase.LoadAssetAtPath(path, typeof(LevelChunk)) == null)
                    {
                        AssetDatabase.CreateAsset(chunk, path);
                        Debug.Log($"✅ Создан: {chunk.ChunkId}");
                    }
                    else
                    {
                        Debug.Log($"⏭️ Уже существует: {chunk.ChunkId}");
                    }
                }
                
                // Создаем также базу данных с примерами
                string dbPath = "Assets/ScriptableObjects/ExampleChunkDatabase.asset";
                if (AssetDatabase.LoadAssetAtPath(dbPath, typeof(ChunkDatabase)) == null)
                {
                    var database = CreateExampleDatabase();
                    AssetDatabase.CreateAsset(database, dbPath);
                    Debug.Log("📚 Создана ExampleChunkDatabase.asset");
                }
                else
                {
                    Debug.Log("📚 ExampleChunkDatabase уже существует");
                }
                
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                
                Debug.Log("🎉 Создание примеров завершено!");
                Debug.Log("📁 Файлы находятся в: Assets/ScriptableObjects/Chunks/Examples/");
                Debug.Log("💡 Используйте эти чанки как шаблоны для создания своих!");
                
                // Выделяем папку с примерами
                var folder = AssetDatabase.LoadAssetAtPath<Object>("Assets/ScriptableObjects/Chunks/Examples");
                if (folder != null)
                {
                    Selection.activeObject = folder;
                    EditorGUIUtility.PingObject(folder);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ Ошибка при создании примеров: {e.Message}");
            }
        }

        private static void CreateFoldersForExamples()
        {
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
                AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
                
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Chunks"))
                AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Chunks");
                
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Chunks/Examples"))
                AssetDatabase.CreateFolder("Assets/ScriptableObjects/Chunks", "Examples");
        }
        
        // 📦 Метод для создания базы данных чанков с примерами
        public static ChunkDatabase CreateExampleDatabase()
        {
            var database = ScriptableObject.CreateInstance<ChunkDatabase>();
            
            var allChunks = CreateAllExamples();
            
            // Используем рефлексию для установки приватных полей
            SetDatabaseField(database, "allChunks", allChunks);
            SetDatabaseField(database, "tutorialChunks", new LevelChunk[] { allChunks[0] }); // Tutorial
            SetDatabaseField(database, "bossChunks", new LevelChunk[0]); // Пока нет boss чанков
            SetDatabaseField(database, "transitionChunks", new LevelChunk[] { allChunks[3] }); // Transition
            
            return database;
        }
        
        private static void SetDatabaseField(ChunkDatabase database, string fieldName, object value)
        {
            var field = typeof(ChunkDatabase).GetField(fieldName, 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(database, value);
            }
        }
#endif
    }
}