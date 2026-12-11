using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

namespace PerfectParticipant
{
    // XRI's CharacterControllerBodyManipulator, but the capsule never grows past MaxHeight. Stock sets capsule height =
    // head height, so tall players (or a high floor calibration) hit the 2.1 m door lintels. Set on the rig's
    // XRBodyTransformer by BuildLabScene.FreeWalk.
    // ponytail: one shared asset holds the runtime CharacterController ref, fine for one rig; per-rig instance if ever two.
    public class ClampedBodyManipulator : CharacterControllerBodyManipulator
    {
        public const float MaxHeight = 1.6f; // + 0.08 skin offset + 0.08 skin = 1.76 m top, doorways are 2.1 m (head is no collider, so a low capsule costs nothing)

        public override CollisionFlags MoveBody(Vector3 motion)
        {
            var cc = characterController;
            if (linkedBody == null || cc == null) return CollisionFlags.None;
            var g = linkedBody.GetBodyGroundLocalPosition();
            float h = Mathf.Min(linkedBody.xrOrigin.CameraInOriginSpaceHeight - g.y, MaxHeight);
            cc.height = h;
            cc.center = new Vector3(g.x, g.y + h * 0.5f + cc.skinWidth, g.z);
            if (cc.enabled) return cc.Move(motion);
            linkedBody.originTransform.position += motion; // as stock: inactive controller moves the origin directly
            return CollisionFlags.None;
        }
    }
}
