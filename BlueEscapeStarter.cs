using UnityEngine;

namespace BlueEscape
{
    /// <summary>
    /// Escena de respaldo lista para Play. Si se abre la escena de inicio,
    /// construye todo en memoria sin importar texturas ni materiales desde Assets.
    /// Los objetos generados solo existen en modo Play.
    /// Para guardar objetos editables, usa Tools > Pathfinding 2D > Generar escena completa.
    /// </summary>
    public sealed class BlueEscapeStarter : MonoBehaviour
    {
        private void Awake()
        {
            BlueEscapeSceneFactory.Build(
                BlueEscapeSceneFactory.MakeTemporarySprite(),
                BlueEscapeSceneFactory.MakeTemporaryMaterial());
        }
    }
}
