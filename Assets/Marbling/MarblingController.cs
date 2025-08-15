using UnityEngine;

namespace StableFluids.Marbling {

public sealed class MarblingController : MonoBehaviour
{
    #region Public properties

    [field:SerializeField] public float Viscosity { get; set; } = 1e-6f;
    [field:SerializeField] public float PointForce { get; set; } = 300;
    [field:SerializeField] public float PointFalloff { get; set; } = 200;

    #endregion

    #region Editable attributes

    [SerializeField] RenderTexture _targetTexture = null;
    [SerializeField] float _simulationScale = 0.5f;
    [SerializeField] Texture2D _initialImage = null;
    [SerializeField] TrackpadInput _trackpad = null;

    #endregion

    #region Project asset references

    [SerializeField, HideInInspector] Shader _kernelsShader = null;
    [SerializeField, HideInInspector] Shader _marblingShader = null;

    #endregion

    #region Private members

    FluidSimulation _simulation;
    MarblingInputHandler _input;
    Material _mateiral;

    #endregion

    #region MonoBehaviour implementation

    void Start()
    {
        Debug.Assert(_targetTexture != null, "Target texture is not set.");

        var w = Mathf.RoundToInt(_targetTexture.width * _simulationScale);
        var h = Mathf.RoundToInt(_targetTexture.height * _simulationScale);

        _simulation = new FluidSimulation(w, h, _kernelsShader);
        _input = new MarblingInputHandler(_targetTexture, _trackpad);
        _mateiral = new Material(_marblingShader);

        if (_initialImage != null) Graphics.Blit(_initialImage, _targetTexture);
    }

    void OnDestroy()
    {
        _simulation?.Dispose();
        Destroy(_mateiral);
    }

    void Update()
    {
        if (_simulation == null) return;
        _input.Update();
        StepSimulation();
        StepVisualization();
    }

    #endregion

    #region Simulation step methods

    void StepSimulation()
    {
        _simulation.Viscosity = Viscosity;
        _simulation.PreStep();

        foreach (var touch in _input.Touches)
        {
            if (!touch.IsActive) continue;

            Vector2 force;
            if (_input.ColorInjection)
                force = Random.insideUnitCircle * PointForce * 0.025f;
            else
                force = touch.Velocity * PointForce;

            if (force.magnitude > 0.1f)
                _simulation.ApplyPointForce(touch.Position, force, PointFalloff);
        }

        _simulation.PostStep();
    }

    void StepVisualization()
    {
        var temp = RTUtil.GetTemporaryCompatible(_targetTexture);

        if (_input.ColorInjection)
        {
            Graphics.CopyTexture(_targetTexture, temp);

            foreach (var touch in _input.Touches)
            {
                if (!touch.IsActive) continue;

                _mateiral.color = Color.HSVToRGB((Time.time + touch.Position.x * 0.5f) % 1, 1, 1);
                _mateiral.SetVector("_Origin", touch.Position);
                _mateiral.SetFloat("_Falloff", PointFalloff);

                var temp2 = RTUtil.GetTemporaryCompatible(_targetTexture);
                Graphics.Blit(temp, temp2, _mateiral, 0);
                Graphics.CopyTexture(temp2, temp);
                RenderTexture.ReleaseTemporary(temp2);
            }
        }
        else
        {
            Graphics.CopyTexture(_targetTexture, temp);
        }

        _mateiral.SetTexture("_VelocityField", _simulation.VelocityField);
        Graphics.Blit(temp, _targetTexture, _mateiral, 1);

        RenderTexture.ReleaseTemporary(temp);
    }

    #endregion
}

} // namespace StableFluids.Marbling