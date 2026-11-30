using UnityEngine;

namespace BlueEscape
{
    /// <summary>
    /// Construye todos los objetos del escenario. El editor le pasa un Sprite persistente;
    /// el modo de respaldo crea un Sprite en memoria al iniciar Play.
    /// </summary>
    public static class BlueEscapeSceneFactory
    {
        private static readonly Vector2 ArenaSize = new Vector2(16f, 9.6f);
        private static readonly Vector2 PlayerSpawn = new Vector2(-6.6f, -3.2f);
        private static readonly Vector2[] EnemySpawns =
        {
            new Vector2(-2.5f, 3.5f),
            new Vector2(6.5f, 3.0f)
        };
        private static readonly Color Blue = new Color(0.15f, 0.48f, 1f);
        private static readonly Color Red = new Color(0.96f, 0.2f, 0.25f);
        private static readonly Color Wall = new Color(0.39f, 0.43f, 0.51f);
        private static readonly Color Border = new Color(0.22f, 0.29f, 0.40f);
        private static Material currentMaterial;

        public static void Build(Sprite sprite, Material material)
        {
            if (sprite == null)
            {
                Debug.LogError("[Blue Escape] No hay Sprite para generar el escenario.");
                return;
            }
            currentMaterial = material;
            CreateCamera();
            CreateBorders(sprite);

            Rect[] walls =
            {
                CreateWall("Obstaculo 1 - vertical izquierda", sprite, -4.4f, 1.2f, 0.65f, 4.2f),
                CreateWall("Obstaculo 2 - horizontal centro", sprite, -1.5f, -0.7f, 4.2f, 0.65f),
                CreateWall("Obstaculo 3 - vertical superior", sprite, 1.4f, 1.9f, 0.65f, 4.2f),
                CreateWall("Obstaculo 4 - vertical derecha", sprite, 4.5f, -1.4f, 0.65f, 4.8f),
                CreateWall("Obstaculo 5 - horizontal inferior", sprite, -1.6f, -3.2f, 3.7f, 0.65f)
            };

            GameObject gridObject = new GameObject("PathfindingGrid - cuadricula invisible");
            PathfindingGrid grid = gridObject.AddComponent<PathfindingGrid>();
            grid.Configure(ArenaSize, 0.4f, 0.29f, walls);
            // En modo Play, Awake se ejecuta al agregar el componente; reconstruir con
            // los obstaculos definitivos para que A* tenga datos correctos desde el inicio.
            grid.BuildGrid();

            PlayerController player = CreatePlayer(sprite, grid);
            EnemyPathfinding[] enemies =
            {
                CreateEnemy("Enemigo Rojo 1", sprite, grid, player, EnemySpawns[0], 2.65f,
                    new Color(1f, 0.45f, 0.41f, 0.8f)),
                CreateEnemy("Enemigo Rojo 2", sprite, grid, player, EnemySpawns[1], 2.35f,
                    new Color(1f, 0.68f, 0.38f, 0.8f))
            };

            GameObject managerObj = new GameObject("GameManager - controles P y R");
            PrototypeGameManager manager = managerObj.AddComponent<PrototypeGameManager>();
            manager.Configure(player, enemies, PlayerSpawn, EnemySpawns);
            Debug.Log("[Blue Escape] Escenario listo: jugador azul, 2 enemigos, 5 obstaculos, 4 limites y A*.");
        }

        public static Sprite MakeTemporarySprite()
        {
            Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            texture.name = "Blue Escape - textura temporal";
            texture.filterMode = FilterMode.Point;
            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            texture.SetPixels(pixels);
            texture.Apply();
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 16f, 16f),
                new Vector2(0.5f, 0.5f), 16f);
            sprite.name = "Blue Escape - cuadrado temporal";
            return sprite;
        }

        public static Material MakeTemporaryMaterial()
        {
            Shader shader = FindSpriteShader();
            return shader != null ? new Material(shader) : null;
        }

        public static Shader FindSpriteShader()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            return shader;
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = cameraObject.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.3f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cameraObject.AddComponent<AudioListener>();
            ArenaCamera fitter = cameraObject.AddComponent<ArenaCamera>();
            fitter.Configure(ArenaSize, 0.5f);
        }

        private static void CreateBorders(Sprite square)
        {
            float x = ArenaSize.x * 0.5f;
            float y = ArenaSize.y * 0.5f;
            CreateRectangle("Limite izquierdo", square, -x - 0.10f, 0f, 0.2f, ArenaSize.y + 0.4f, Border, 0, true);
            CreateRectangle("Limite derecho", square, x + 0.10f, 0f, 0.2f, ArenaSize.y + 0.4f, Border, 0, true);
            CreateRectangle("Limite superior", square, 0f, y + 0.10f, ArenaSize.x + 0.4f, 0.2f, Border, 0, true);
            CreateRectangle("Limite inferior", square, 0f, -y - 0.10f, ArenaSize.x + 0.4f, 0.2f, Border, 0, true);
        }

        private static Rect CreateWall(string name, Sprite square, float cx, float cy, float width, float height)
        {
            CreateRectangle(name, square, cx, cy, width, height, Wall, 2, true);
            return new Rect(cx - width * 0.5f, cy - height * 0.5f, width, height);
        }

        private static GameObject CreateRectangle(string name, Sprite sprite, float x, float y,
            float width, float height, Color color, int order, bool solid)
        {
            GameObject go = new GameObject(name);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(width, height, 1f);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            if (currentMaterial != null) renderer.sharedMaterial = currentMaterial;
            renderer.color = color;
            renderer.sortingOrder = order;
            if (solid) go.AddComponent<BoxCollider2D>();
            return go;
        }

        private static PlayerController CreatePlayer(Sprite square, PathfindingGrid grid)
        {
            GameObject go = CreateRectangle("Jugador Azul", square, PlayerSpawn.x, PlayerSpawn.y,
                0.58f, 0.58f, Blue, 5, true);
            ConfigureBody(go);
            PlayerController player = go.AddComponent<PlayerController>();
            player.Configure(grid, 4.2f);
            return player;
        }

        private static EnemyPathfinding CreateEnemy(string name, Sprite square, PathfindingGrid grid,
            PlayerController player, Vector2 spawn, float speed, Color routeColor)
        {
            GameObject go = CreateRectangle(name, square, spawn.x, spawn.y,
                0.58f, 0.58f, Red, 5, true);
            ConfigureBody(go);
            EnemyPathfinding enemy = go.AddComponent<EnemyPathfinding>();
            enemy.Configure(grid, player.transform, speed, routeColor);
            return enemy;
        }

        private static void ConfigureBody(GameObject go)
        {
            Rigidbody2D body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }
    }
}
