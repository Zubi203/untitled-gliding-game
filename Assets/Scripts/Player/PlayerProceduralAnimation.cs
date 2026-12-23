using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Animations.Rigging;
using System;
using System.Collections.Generic;
using System.Linq;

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
    [SerializeField] private DampedTransform leftLegDampConstraint;
    [SerializeField] private DampedTransform rightLegDampConstraint;

    [Header("Target Transforms")]
    [SerializeField] private Vector3 wingIdleRotation = new Vector3(0, 0, 0);
    [SerializeField] private Vector3 wingFlapStartRotation = new Vector3(0, 0, 80);
    [SerializeField] private Vector3 wingFlapEndRotation = new Vector3(0, 0, -30);
    [SerializeField] private Vector3 wingDiveRotation = new Vector3(55, 80, 10);
    [SerializeField] private Transform leftWingRoot;
    [SerializeField] private Transform rightWingRoot;
    [SerializeField] private Transform headTarget;
    [SerializeField] private Transform neckBase;

    private Vector3 leftLegOriginPos, rightLegOriginPos, headTargetPos;
    private Quaternion leftWingRotation, rightWingRotation;
    public float WingSpreadWeight = 0.0f;
    private float headYOffset = 0f;
    

    void Awake()
    {

        if (leftLegDampConstraint == null || rightLegDampConstraint == null) return;

        leftLegOriginPos = leftLegDampConstraint.data.sourceObject.localPosition;
        rightLegOriginPos = rightLegDampConstraint.data.sourceObject.localPosition;
    }

    

    public void LookAtRotationDirection()
    {
        if (headTarget == null || neckBase == null || inputHandler == null) return;

        Vector3 neckDir = Quaternion.Euler(inputHandler.rotationInput) * Vector3.forward;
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
        ConstrainLeg(leftLegDampConstraint);
        ConstrainLeg(rightLegDampConstraint);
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

    private void ConstrainLeg(DampedTransform legToConstrain)
    {
        if (legToConstrain == null) return;

        Vector3 originPoint = (legToConstrain == leftLegDampConstraint) ? leftLegOriginPos : rightLegOriginPos;
        Vector3 currentPos = legToConstrain.data.constrainedObject.localPosition;

        float distance = Vector3.Distance(originPoint, currentPos);

        if (distance > legMaxDampDistance)
        {
            Vector3 constrainedDirection = currentPos - originPoint;
            Vector3 newPosition = (constrainedDirection.normalized * legMaxDampDistance) + originPoint;
            legToConstrain.data.constrainedObject.localPosition = newPosition;
        }
        
    }

    public void MoveTail(ProceduralTail.Directions dir)
    {
        if (TryGetComponent<ProceduralTail>(out ProceduralTail tail))
        {
            tail.WhipTail(dir);
        }
    }
}
