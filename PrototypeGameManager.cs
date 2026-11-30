using UnityEngine;

namespace BlueEscape
{
    /// <summary>Gestiona P/R, posiciones iniciales y ayuda en pantalla.</summary>
    public sealed class PrototypeGameManager : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private EnemyPathfinding[] enemies = new EnemyPathfinding[0];
        [SerializeField] private Vector2 playerSpawn = new Vector2(-6.6f, -3.2f);
        [SerializeField] private Vector2[] enemySpawns = new Vector2[0];
        private bool showRoutes;
        private GUIStyle headingStyle;
        private GUIStyle hintStyle;

        public void Configure(PlayerController controlled, EnemyPathfinding[] followers,
            Vector2 controlledSpawn, Vector2[] followerSpawns)
        {
            player = controlled;
            enemies = followers;
            playerSpawn = controlledSpawn;
            enemySpawns = followerSpawns;
        }

        private void Start()
        {
            // Los cuadrados pueden alcanzarse y superponerse: no hay vida ni muerte.
            Collider2D playerCollider = player.GetComponent<Collider2D>();
            for (int i = 0; i < enemies.Length; i++)
            {
                Physics2D.IgnoreCollision(playerCollider, enemies[i].GetComponent<Collider2D>(), true);
                for (int j = i + 1; j < enemies.Length; j++)
                    Physics2D.IgnoreCollision(enemies[i].GetComponent<Collider2D>(),
                        enemies[j].GetComponent<Collider2D>(), true);
            }
        }

        private void Update()
        {
            if (KeyboardControls.PathsPressed())
            {
                showRoutes = !showRoutes;
                foreach (EnemyPathfinding enemy in enemies) enemy.SetRoutesVisible(showRoutes);
            }
            if (KeyboardControls.ResetPressed()) ResetPositions();
        }

        private void ResetPositions()
        {
            player.Teleport(playerSpawn);
            for (int i = 0; i < enemies.Length; i++)
            {
                Rigidbody2D body = enemies[i].GetComponent<Rigidbody2D>();
                body.position = enemySpawns[i];
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                enemies[i].ResetPath();
            }
        }

        private void OnGUI()
        {
            if (headingStyle == null)
            {
                headingStyle = new GUIStyle(GUI.skin.label);
                headingStyle.fontSize = 16;
                headingStyle.fontStyle = FontStyle.Bold;
                headingStyle.normal.textColor = new Color(0.93f, 0.95f, 1f);
                hintStyle = new GUIStyle(GUI.skin.label);
                hintStyle.fontSize = 12;
                hintStyle.normal.textColor = new Color(0.7f, 0.76f, 0.85f);
            }
            GUI.Label(new Rect(18, 12, 380, 28), "BLUE ESCAPE | Pathfinding A*", headingStyle);
            GUI.Label(new Rect(18, 39, 520, 22),
                "WASD / Flechas: mover   |   P: rutas " + (showRoutes ? "ON" : "OFF") + "   |   R: reiniciar", hintStyle);
            GUI.Label(new Rect(18, Screen.height - 34, 550, 23),
                "Azul: jugador    Rojo: persecucion inteligente    Gris: obstaculos", hintStyle);
        }
    }
}
