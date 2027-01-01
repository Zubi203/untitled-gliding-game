using DG.Tweening;
using Unity.GraphToolkit.Editor.GraphVisualization;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerProceduralAnimation : MonoBehaviour
{
    [SerializeField] private PlayerInput inputHandler;
    [SerializeField] private float legMaxDampDistance = 3f;
    [SerializeField] private float maxHeadTargetExtendDistance = 4f;
    [SerializeField] private float minHeadTargetExtendDistance = 2.5f;
    [SerializeField] private float wingRotateSpeed = 50f;
    [SerializeField] private float wingLerpSpeed = 10f;

    [Header("Constraints")]
    [SerializeField] private TwoBoneIKConstraint headIKConstraint;
    [SerializeField] private TwoBoneIKConstraint leftLegIKConstraint;
    [SerializeField] private TwoBoneIKConstraint rightLegIKConstraint;

    [Header("Target Transforms")]
    [SerializeField] private Vector3 wingPerchRotation = new Vector3(0, 0, -15);
    [SerializeField] private Vector3 wingPerchRelaxRotation = new Vector3(0, 0, 5);
    [SerializeField] private Vector3 wingIdleRotation = new Vector3(0, 0, 0);
    [SerializeField] private Vector3 wingFlapStartRotation = new Vector3(0, 0, 80);
    [SerializeField] private Vector3 wingFlapEndRotation = new Vector3(0, 0, -30);
    [SerializeField] private Vector3 wingDiveRotation = new Vector3(55, 80, 10);
    [SerializeField] private Transform leftWingRoot;
    [SerializeField] private Transform rightWingRoot;
    [SerializeField] private Transform headTarget;
    [SerializeField] private Transform neckBase;
    [SerializeField] private Transform headPerchTargetPos;

    [Header("Leg Animation")]
    [SerializeField] private LayerMask floorLayer;
    [SerializeField] private float raycastDist = 5f;
    [SerializeField] private float offsetFromGround = 1f;

    private Vector3 leftLegOriginPos, rightLegOriginPos, headTargetPos;
    private Quaternion leftWingRotation, rightWingRotation;
    public float WingSpreadWeight = 0.0f;
    private float headYOffset = 0f;
    

    void Awake()
    {

        if (leftLegIKConstraint == null || rightLegIKConstraint == null) return;

        leftLegOriginPos = leftLegIKConstraint.data.root.position;
        rightLegOriginPos = rightLegIKConstraint.data.root.position;
    }

    public void IdleAnimation(float timePercent)
    {
        if (headPerchTargetPos != null)
        {
            float offset = ((timePercent * 2) - 1) * 0.02f;
            headTarget.position = new Vector3(headPerchTargetPos.position.x, headPerchTargetPos.position.y + offset, headPerchTargetPos.position.z);
            headTarget.rotation = headPerchTargetPos.rotation;
        }

        if(timePercent > 0.5f)
        {
            MoveTail(ProceduralTail.Directions.LeftIdle);
        }
        else
        {
            MoveTail(ProceduralTail.Directions.RightIdle);
        }

        Quaternion rightWingTargetRotation = Quaternion.Euler(wingPerchRotation);
        Quaternion leftWingTargetRotation = Quaternion.Euler(OppositeWingRotation(wingPerchRotation));

        Quaternion rightWingStartRotation = Quaternion.Euler(wingPerchRelaxRotation);
        Quaternion leftWingStartRotation = Quaternion.Euler(OppositeWingRotation(wingPerchRelaxRotation));

        rightWingRotation = Quaternion.Slerp(rightWingTargetRotation, rightWingStartRotation, timePercent);
        leftWingRotation = Quaternion.Slerp(leftWingTargetRotation, leftWingStartRotation, timePercent);;
    }

    

    public void LookAtRotationDirection(bool overrideDir = false)
    {
        if (headTarget == null || neckBase == null || inputHandler == null) return;

        Vector3 neckDir;
        if (!overrideDir)
        {
            neckDir = Quaternion.Euler(inputHandler.rotationInput) * Vector3.forward;
        }
        else
        {
            neckDir = (transform.forward + transform.up).normalized;
        }
        
        Vector3 offsetVector = headYOffset * Vector3.Cross(neckDir, neckBase.right);
        headTargetPos = neckBase.position + (neckDir * maxHeadTargetExtendDistance);
        headTargetPos += offsetVector;
        headTarget.position = Vector3.Lerp(headTarget.position, headTargetPos, Time.deltaTime * 4f);

        // constrain head position if its too close to neck
        headTarget.position = VectorSolver.ConstrainPosition(headTarget.position, neckBase.position, minHeadTargetExtendDistance);
    }

    public void WingsToIdle(float lerpSpeed = 10f)
    {
        Quaternion rightWingTargetRotation = Quaternion.Euler(wingIdleRotation);
        Quaternion leftWingTargetRotation = Quaternion.Euler(OppositeWingRotation(wingIdleRotation));

        rightWingRotation = Quaternion.Slerp(rightWingRoot.localRotation, rightWingTargetRotation, lerpSpeed * Time.deltaTime);
        leftWingRotation = Quaternion.Slerp(leftWingRoot.localRotation, leftWingTargetRotation, lerpSpeed * Time.deltaTime);

        headYOffset = Mathf.Lerp(headYOffset, 0f, lerpSpeed * Time.deltaTime);
    }

    public void WingsToFlapStart(float lerpPercent)
    {
        Quaternion rightWingStartRotation = Quaternion.Euler(wingIdleRotation);
        Quaternion leftWingStartRotation = Quaternion.Euler(OppositeWingRotation(wingIdleRotation));

        Quaternion rightWingTargetRotation = Quaternion.Euler(wingFlapStartRotation);
        Quaternion leftWingTargetRotation = Quaternion.Euler(OppositeWingRotation(wingFlapStartRotation));

        rightWingRotation = Quaternion.Slerp(rightWingStartRotation, rightWingTargetRotation, lerpPercent);
        leftWingRotation = Quaternion.Slerp(leftWingStartRotation, leftWingTargetRotation, lerpPercent);

        headYOffset = Mathf.Lerp(headYOffset, 4f, lerpPercent);
    }

    public void WingsToFlapEnd(float lerpPercent)
    {
        Quaternion rightWingStartRotation = Quaternion.Euler(wingFlapStartRotation);
        Quaternion leftWingStartRotation = Quaternion.Euler(OppositeWingRotation(wingFlapStartRotation));

        Quaternion rightWingTargetRotation = Quaternion.Euler(wingFlapEndRotation);
        Quaternion leftWingTargetRotation = Quaternion.Euler(OppositeWingRotation(wingFlapEndRotation));

        rightWingRotation = Quaternion.Slerp(rightWingStartRotation, rightWingTargetRotation, lerpPercent);
        leftWingRotation = Quaternion.Slerp(leftWingStartRotation, leftWingTargetRotation, lerpPercent);

        headYOffset = Mathf.Lerp(headYOffset, -2f, lerpPercent);
    }

    private Vector3 OppositeWingRotation(Vector3 mainWingRotation) => new Vector3(mainWingRotation.x, -mainWingRotation.y, -mainWingRotation.z);

    private void FixedUpdate()
    {
        MoveWingsToTarget();

        if (headTarget == null) return;
        headIKConstraint.data.target.position = headTarget.position;
        headIKConstraint.data.target.rotation = headTarget.rotation;
    }

    private void MoveWingsToTarget()
    {
        Quaternion rightWingDiveRotation = Quaternion.Euler(wingDiveRotation);
        Quaternion leftWingDiveRotation = Quaternion.Euler(OppositeWingRotation(wingDiveRotation));

        rightWingRoot.localRotation = Quaternion.Slerp(rightWingRotation, rightWingDiveRotation, WingSpreadWeight);
        leftWingRoot.localRotation = Quaternion.Slerp(leftWingRotation, leftWingDiveRotation, WingSpreadWeight);
    }

    public void TryGroundLegs()
    {
        GroundLeg(rightLegIKConstraint, rightLegOriginPos);
        GroundLeg(leftLegIKConstraint, leftLegOriginPos);
    }

    private void GroundLeg(TwoBoneIKConstraint leg, Vector3 startPos)
    {
        if (Physics.Raycast(startPos, Vector3.down, out RaycastHit hit, raycastDist, floorLayer))
        {
            Vector3 targetPos = hit.point;
            leg.data.target.position = new Vector3(targetPos.x, targetPos.y + offsetFromGround, targetPos.z);
            leg.data.target.rotation = Quaternion.LookRotation(-Vector3.forward, hit.normal);
        }
    }

    public void LegsToIdle()
    {
        
    }

    public void MoveTail(ProceduralTail.Directions dir)
    {
        if (TryGetComponent<ProceduralTail>(out ProceduralTail tail))
        {
            tail.WhipTail(dir);
        }
    }
}
