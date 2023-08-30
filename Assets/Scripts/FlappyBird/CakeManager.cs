using Injection;
using Project.Config;
using UnityEngine;

public sealed class CakeManager : MonoBehaviour
{
    [SerializeField]
    private CakeView _cake;

    [SerializeField]
    private bool _visibleAlways;

    [SerializeField]
    private AudioClip _audioClip;

    [Inject]
    private AudioManager _audioManager;

    [Inject]
    private ParallaxManager _parallaxManager;

    [Inject]
    private Context _context;

    // Dima: this gameObject is auto-injected at the start, some dependencies are not present, so we need get them manually
    private PipeManager _pipeManager;
    private ScoreManager _scoreManager;
    private ProjectGameConfig _gameConfig;

    private int _pipeCounter;
    private bool _particleShown;

    public void Initialize()
    {
        _pipeCounter = 0;
        _particleShown = false;

        _pipeManager = _context.Get<PipeManager>();
        _scoreManager = _context.Get<ScoreManager>();
        _gameConfig = _context.Get<ProjectGameConfig>();
        _pipeManager.OnPipeSpawned += PipeManager_OnPipeSpawned;
        _pipeManager.OnFirstPipeSpawned += PipeManager_OnFirstPipeSpawned;
        _scoreManager.OnScoreChanged += ScoreManager_OnScoreChanged;
    }

    public void Dispose()
    {
        _pipeManager.OnPipeSpawned -= PipeManager_OnPipeSpawned;
        _pipeManager.OnFirstPipeSpawned -= PipeManager_OnFirstPipeSpawned;
        _scoreManager.OnScoreChanged -= ScoreManager_OnScoreChanged;

        _cake.Hide();
    }

    public void DoUpdate()
    {
        _cake.transform.position +=
            _gameConfig.GameSettings.Pipe.HorizontalSpeed * Time.deltaTime * Vector3.left;
    }

    public void HandleContinue()
    {
        var pipe = _pipeManager.SpawnPipe();
        PipeManager_OnFirstPipeSpawned(pipe);
    }

    private void ScoreManager_OnScoreChanged()
    {
        if (
            !_particleShown
            && _scoreManager.MaxScore > 0
            && _scoreManager.Score > _scoreManager.MaxScore
        )
        {
            _particleShown = true;
            _cake.PlayParticle();
            _audioManager.PlayOneShot(_audioClip);
        }
    }

    private void PipeManager_OnPipeSpawned(PipeView pipe)
    {
        if (_visibleAlways)
        {
            return;
        }

        _pipeCounter++;

        if (_pipeCounter == _scoreManager.MaxScore)
        {
            var gap = _gameConfig.GameSettings.Pipe.HorizontalGap;
            var x = pipe.transform.position.x + gap + gap * 0.5f;
            CreateCake(x);
        }
    }

    private void PipeManager_OnFirstPipeSpawned(PipeView pipe)
    {
        if (!_visibleAlways)
        {
            return;
        }

        if (_scoreManager.MaxScore == 0)
        {
            return;
        }

        var scoreDifference = _scoreManager.MaxScore - _scoreManager.Score;
        if (scoreDifference < 0)
        {
            return;
        }

        if (_particleShown)
        {
            return;
        }

        var gap = _gameConfig.GameSettings.Pipe.HorizontalGap;
        var x = pipe.transform.position.x + gap * scoreDifference + gap * 0.5f;
        CreateCake(x);
    }

    private void CreateCake(float x)
    {
        var layer = _parallaxManager.Layers[0];
        _cake.transform.position = new Vector3(x, layer.GetHeightLevel(), layer.Bounds.Depth);
        _cake.Show();
    }
}
