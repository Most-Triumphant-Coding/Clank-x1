using Godot;

public partial class HudController : CanvasLayer
{
    private Label _debugLabel = default!;
    private GameRoot? _gameRoot;
    private PlayerHoverBikeController? _player;
    private CombatLoadoutController? _combat;

    public override void _Ready()
    {
        _debugLabel = GetNode<Label>("DebugLabel");
        _gameRoot = GetNodeOrNull<GameRoot>("..");
        _player = GetNodeOrNull<PlayerHoverBikeController>("../World/Player1");
        _combat = _player?.GetNodeOrNull<CombatLoadoutController>("Combat");
    }

    public void Configure(GameRoot gameRoot, PlayerHoverBikeController player)
    {
        _gameRoot = gameRoot;
        _player = player;
        _combat = player.GetNode<CombatLoadoutController>("Combat");
        _debugLabel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
        _debugLabel.OffsetLeft = 12.0f;
        _debugLabel.OffsetTop = 12.0f;
        _debugLabel.OffsetRight = -12.0f;
        _debugLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _debugLabel.MouseFilter = Control.MouseFilterEnum.Ignore;
        _debugLabel.AddThemeFontSizeOverride("font_size", 18);
    }

    public override void _Process(double delta)
    {
        if (_player == null || _combat == null)
        {
            _debugLabel.Text = "Waiting for player systems...";
            return;
        }

        int minutes = _gameRoot != null ? Mathf.FloorToInt(_gameRoot.MatchTimeRemaining / 60.0f) : 0;
        int seconds = _gameRoot != null ? Mathf.FloorToInt(_gameRoot.MatchTimeRemaining % 60.0f) : 0;
        int kills = _gameRoot?.Kills ?? 0;
        int deaths = _gameRoot?.Deaths ?? 0;

        _debugLabel.Text =
            $"Clank-x1 MVP Prototype - Player {_player.PlayerNumber}\n"
            + $"Match Time: {minutes:00}:{seconds:00}   Kills: {kills}   Deaths: {deaths}\n"
            + $"Speed: {_player.CurrentSpeed:0.0} m/s\n"
            + $"Health: {_player.Health:0}\n"
            + $"Primary Ammo: {_combat.PrimaryAmmo}   Missiles: {_combat.MissileAmmo}\n"
            + (_player.PlayerNumber == 2
                ? "Controls: Auto-forward, LMB turn left, RMB turn right, forward side button fire"
                : "Controls: Auto-forward, S brake, A/D steer, Q fire"
                    + (_player.AllowMousePrimaryFire ? " (or LMB)" : "")
                    + ", Space missile");
    }
}
