using UnityEngine;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
public class breathScript : MonoBehaviour, ICubismUpdatable
{
    CubismModel kobo;
    CubismParameter breath;

    public string paramName;
    public float Amplitude;
    public float speed;
    public float offset;

        [HideInInspector]
    public bool HasUpdateController { get; set; }
    public CubismParameterBlendMode BlendMode;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kobo = this.FindCubismModel();
        if (kobo != null)
        {
            breath = kobo.Parameters.FindById(paramName);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(breath != null)
        {
            float t = Time.time * speed;
            breath.Value = Mathf.Sin(t) * Amplitude;
        }
    }

    public int ExecutionOrder
    {
        get { return CubismUpdateExecutionOrder.CubismEyeBlinkController; }
    }

    /// <summary>
    /// Called by cubism update controller. Needs to invoke OnLateUpdate on Editing.
    /// </summary>
    public bool NeedsUpdateOnEditing
    {
        get { return false; }
    }

    /// <summary>
    /// Called by cubism update controller. Updates controller.
    /// </summary>
    public void OnLateUpdate()
    {
        // Fail silently.
        if (!enabled || breath == null)
        {
            return;
        }
        float t = Time.time * speed * Mathf.PI * 2;

        // Apply value.
        breath.BlendToValue(BlendMode, Mathf.Sin(t) * Amplitude + offset);
    }

    private void LateUpdate()
    {
        if (!HasUpdateController)
        {
            OnLateUpdate();
        }
    }
}
