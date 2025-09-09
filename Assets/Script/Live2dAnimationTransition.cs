using UnityEngine;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Motion;
using Live2D.Cubism.Framework;

public class Live2DAnimationTransition : MonoBehaviour
{
    public CubismMotionController motionController;

    public AnimationClip animationA;
    public AnimationClip animationB;

    private int currentHandle = -1;

    void Start()
    {
        // Play animation A on start
        motionController.PlayAnimation(animationA,0,2,true,1);
    }

    void Update()
    {
        // Example: Switch to animation B when pressing Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            motionController.PlayAnimation(animationB,0,2,true,1);
        }
    }
}
