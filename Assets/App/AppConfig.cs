using UnityEngine;

public sealed class AppConfig : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60;

#if !UNITY_EDITOR
        Cursor.visible = false;
#endif
    }
}
