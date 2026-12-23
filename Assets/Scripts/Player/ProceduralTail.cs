using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Animations.Rigging;

public class ProceduralTail : MonoBehaviour
{
    public enum Directions
    {
        Left,
        Right,
        Up,
        Down,
        Neutral
    }
    [SerializeField] private bool adjustSegmentScale = true;
    [SerializeField] private AnimationCurve tailScaleCurve;
    [SerializeField] private float tailScaleMultiplier = 0.5f;
    [SerializeField] private Transform tailParent;
    [SerializeField] private float distanceBetweenTailSegments = 1f;
    [SerializeField] private Transform tailAttachPoint;
    [SerializeField] private Transform tailRoot;
    [SerializeField] private float tailAngleThreshold = 30f;

    [Header("Sine Wave")]
    [SerializeField] private Vector3 SineWaveIntensity = new Vector3(15, 15, 0);
    public float SineWaveFrequency = 1f;

    private List<Transform> tailSegments = new List<Transform>();
    [SerializeField] private Dictionary<Directions, Vector3> tailWhipRotations = new Dictionary<Directions, Vector3>
    {
        {Directions.Neutral, Vector3.zero},
        {Directions.Right, new Vector3(0, 0, -50)},
        {Directions.Left, new Vector3(0, 0, 50)},
        {Directions.Up, new Vector3(50, 0, 0)},
        {Directions.Down, new Vector3(-50, 0, 0)},
    };
    private Quaternion tailAnchorRotation;
    private List<Vector3> relativeVectorHistoryBuffer = new List<Vector3>();
    private int historyBufferCapacity = 100;
    private float historybufferTimer, historyBufferUpdateInterval = 0.0001f;
    

    void Awake()
    {
        GetTailSegments();

        if (tailRoot == null) return;
        tailAnchorRotation = tailRoot.localRotation;
    }

    private void FixedUpdate()
    {
        tailRoot.localRotation = Quaternion.Slerp(tailRoot.localRotation, tailAnchorRotation, Time.fixedDeltaTime * 2f);
        UpdateHistoryBuffer();
        
        

        EvaluateTailConstraints();
        //SineWave(); 
        //EvaluateTailRotation();
        
        
    }

    private void SineWave()
    {
        for (int i = 0; i < tailSegments.Count; i++)
        {
            float phaseShift = i * 0.5f;
            float offsetY = Mathf.Sin(SineWaveFrequency * (Time.time - phaseShift)) * SineWaveIntensity.y;
            float offsetX = Mathf.Sin(SineWaveFrequency * (Time.time - phaseShift)) * SineWaveIntensity.x;
            float offsetZ = Mathf.Sin(SineWaveFrequency * (Time.time - phaseShift)) * SineWaveIntensity.z;
            Vector3 offset = new Vector3(offsetX, offsetY, offsetZ);

            tailSegments[i].Translate(offset * Time.deltaTime * 5f);
        }
        
    }

    public void WhipTail(Directions dir)
    {
        tailAnchorRotation = Quaternion.Euler(tailWhipRotations[dir]);
    }

    private void GetTailSegments()
    {
        if (tailParent == null) return;
        tailSegments.Clear();

        for (int i = 0; i < tailParent.childCount; i++)
        {
            Transform child = tailParent.GetChild(i);

            tailSegments.Add(child);

            
        }

        if (tailAttachPoint == null || tailRoot == null) return;

        relativeVectorHistoryBuffer.Clear();
        for (int i = 0; i < historyBufferCapacity; i++)
        {
            relativeVectorHistoryBuffer.Add(tailAttachPoint.position - tailRoot.position);
        }

        if (!adjustSegmentScale) return;

        for (int i = 0; i < tailSegments.Count; i++)
        {
            float tailSegmentPercent = (float)i / (float)tailSegments.Count;
            float tailSegmentScale = tailScaleCurve.Evaluate(tailSegmentPercent) * tailScaleMultiplier;
            Vector3 currentScale = tailSegments[i].transform.localScale;
            tailSegments[i].transform.localScale = new Vector3(currentScale.x * tailSegmentScale, currentScale.y * tailSegmentScale, currentScale.z * tailScaleMultiplier);
        }

        
    }

    private void EvaluateTailConstraints()
    {
        if (tailAttachPoint == null || tailRoot == null) return;

        for(int i = 0; i < tailSegments.Count; i++)
        {
            Vector3 relativePositionVector = relativeVectorHistoryBuffer[(relativeVectorHistoryBuffer.Count - 1) - (i)];
            Vector3 relativetargetPos = relativePositionVector.normalized * (i) * distanceBetweenTailSegments;
            tailSegments[i].position = Vector3.Lerp(tailSegments[i].position, tailRoot.position + relativetargetPos, Time.fixedDeltaTime * 10f);

            Vector3 rotationDir = (i == 0) ? tailAttachPoint.position - tailSegments[i].position : tailSegments[i - 1].position - tailSegments[i].position;
            Quaternion targetRotation = Quaternion.LookRotation(rotationDir, tailRoot.up);
            tailSegments[i].rotation = targetRotation;
        }
    }

    private void UpdateHistoryBuffer()
    {
        relativeVectorHistoryBuffer.Add(tailAttachPoint.position - tailRoot.position);
        if (relativeVectorHistoryBuffer.Count >= historyBufferCapacity)
        {
            relativeVectorHistoryBuffer.RemoveAt(0);
        }
    }

    

    private void EvaluateTailRotation()
    {
        for (int i = 0; i < tailSegments.Count; i++)
        {
            Vector3 currentSegment = tailSegments[i].position;
            Vector3 prevSegment = (i == 0) ? tailAttachPoint.position : tailSegments[i-1].position;
            
            Vector3 rawDirection = (prevSegment - currentSegment).normalized;
            
            Vector3 referenceDirection = (i <= 1) ? tailAttachPoint.forward : (tailSegments[i-2].position - tailSegments[i-1].position).normalized;

            Vector3 constrainedDirection = VectorSolver.ClampAngleBetweenVectors(referenceDirection, rawDirection, tailAngleThreshold);

            Vector3 targetPosition = prevSegment - (constrainedDirection * distanceBetweenTailSegments);
            tailSegments[i].position = targetPosition;
            
            tailSegments[i].rotation = Quaternion.LookRotation(constrainedDirection);
        }
    }
}
