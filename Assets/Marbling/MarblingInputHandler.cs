using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StableFluids.Marbling {

public sealed class MarblingInputHandler
{
    #region Public properties

    public struct TouchInfo
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public bool IsActive;
    }

    public TouchInfo[] Touches { get; private set; }
    public bool ColorInjection { get; private set; }

    #endregion

    #region Private members

    const int MaxTouchPoints = 5;
    TrackpadInput _trackpadInput;
    float _targetAspectRatio;
    Vector2[] _previousPositions;
    bool[] _wasActive;

    #endregion

    #region Public methods

    public MarblingInputHandler(RenderTexture targetTexture, TrackpadInput trackpadInput)
    {
        _trackpadInput = trackpadInput;
        _targetAspectRatio = (float)targetTexture.width / targetTexture.height;

        Touches = new TouchInfo[MaxTouchPoints];
        _previousPositions = new Vector2[MaxTouchPoints];
        _wasActive = new bool[MaxTouchPoints];
    }

    public void Update()
    {
        UpdateMultitouchInput();
        UpdateColorInjection();
    }

    #endregion

    #region Private methods

    void UpdateMultitouchInput()
    {
        if (!_trackpadInput?.IsAvailable ?? true)
        {
            ClearAllTouches();
            return;
        }

        var currentTouches = _trackpadInput.CurrentTouches;
        var touchCount = Math.Min(currentTouches.Length, MaxTouchPoints);

        for (var i = 0; i < MaxTouchPoints; i++)
        {
            if (i < touchCount && currentTouches[i].touchID > 0)
            {
                var touch = currentTouches[i];
                var position = GetNormalizedTrackpadPosition(touch.normalizedX, touch.normalizedY);
                var velocity = Vector2.zero;

                if (_wasActive[i])
                {
                    var deltaPos = position - _previousPositions[i];
                    if (deltaPos.magnitude > 0.001f)
                        velocity = deltaPos / Time.deltaTime;
                }

                Touches[i] = new TouchInfo
                {
                    Position = position,
                    Velocity = velocity,
                    IsActive = true
                };

                _previousPositions[i] = position;
                _wasActive[i] = true;
            }
            else
            {
                Touches[i] = new TouchInfo { IsActive = false };
                _wasActive[i] = false;
            }
        }
    }

    void ClearAllTouches()
    {
        for (var i = 0; i < MaxTouchPoints; i++)
        {
            Touches[i] = new TouchInfo { IsActive = false };
            _wasActive[i] = false;
        }
    }

    void UpdateColorInjection()
    {
        var keyboard = Keyboard.current;
        ColorInjection = keyboard?.shiftKey.isPressed ?? false;
    }

    Vector2 GetNormalizedTrackpadPosition(float normalizedX, float normalizedY)
    {
        var position = new Vector2(normalizedX - 0.5f, normalizedY - 0.5f);
        position.y /= _targetAspectRatio;
        return position;
    }

    #endregion
}

} // namespace StableFluids.Marbling