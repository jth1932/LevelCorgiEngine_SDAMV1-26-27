using MoreMountains.CorgiEngine;
using UnityEngine;

/// <summary>
/// Completa el nivel cuando los dos jugadores vivos se tocan, estén donde estén.
/// Se añade al mismo objeto que el LevelManager.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(LevelManager))]
public class LevelCompleteOnMeeting : MonoBehaviour
{
    [Header("Cambio de nivel")]
    [Tooltip("Nombre exacto de la siguiente escena, incluida en Build Settings.")]
    public string nextLevelName;
    public LevelStartTimer timer;

    [Header("Encuentro")]
    [Tooltip("Margen entre los colliders para considerar que se tocan, en unidades del mundo.")]
    [Min(0f)] public float contactTolerance = 0.02f;

    private LevelManager _levelManager;
    private bool _completed;

    private void Start()
    {
        _levelManager = GetComponent<LevelManager>();

        if (string.IsNullOrWhiteSpace(nextLevelName) || !Application.CanStreamedLevelBeLoaded(nextLevelName))
        {
            Debug.LogError("LevelCompleteOnMeeting: configura una escena de destino incluida en Build Settings.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        // El temporizador resuelve la derrota en Update, antes de comprobar la victoria.
        if (_completed || Time.timeScale <= 0f || (timer != null && timer.HasFinished)) return;

        var players = _levelManager.Players;
        if (players == null || players.Count != 2) return;

        Character first = players[0];
        Character second = players[1];
        if (first == second || !IsAlive(first) || !IsAlive(second)) return;

        // Los prefabs de Corgi tienen su collider principal en la raíz.
        Collider2D firstCollider = first.GetComponent<Collider2D>();
        Collider2D secondCollider = second.GetComponent<Collider2D>();
        if (firstCollider == null || secondCollider == null ||
            !firstCollider.enabled || !secondCollider.enabled) return;

        // Corgi mueve los Transform en Update: sincroniza antes de medir el contacto.
        Physics2D.SyncTransforms();
        ColliderDistance2D contact = firstCollider.Distance(secondCollider);
        if (!contact.isValid || contact.distance > contactTolerance) return;

        _completed = true;
        if (timer != null) timer.StopTimer();
        _levelManager.GotoLevel(nextLevelName);
    }

    private static bool IsAlive(Character player)
    {
        return player != null && player.isActiveAndEnabled &&
               player.ConditionState != null &&
               player.ConditionState.CurrentState != CharacterStates.CharacterConditions.Dead;
    }
}
