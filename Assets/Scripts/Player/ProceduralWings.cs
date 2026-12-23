using System.Collections.Generic;

using Unity.VisualScripting;
using UnityEngine;

public class ProceduralWings : MonoBehaviour
{
    [SerializeField] private Transform wingRoot;
    [SerializeField] private Transform attachPoint;
    [SerializeField] private Transform wingSegmentParent;
    [SerializeField] private float distanceBetweenSegments = 2;
    private List<Transform> wingSegments = new List<Transform>();
    private List<Vector3> relativeVectorHistoryBuffer = new List<Vector3>();
    private int historyBufferCapacity = 50;
    private float historybufferTimer, historyBufferUpdateInterval = 0.0005f;

    void Start()
    {
        GetSegments();
    }

    private void GetSegments()
    {
        if (wingSegmentParent == null) return;
        wingSegments.Clear();
        for (int i = 0; i < wingSegmentParent.childCount; i++)
        {
            Transform child = wingSegmentParent.GetChild(i);

            wingSegments.Add(child);
        }

        relativeVectorHistoryBuffer.Clear();
        for (int i = 0; i < historyBufferCapacity; i++)
        {
            relativeVectorHistoryBuffer.Add(attachPoint.position - wingRoot.position);
        }
    }


    void FixedUpdate()
    {
        if (historybufferTimer > 0f)
        {
            historybufferTimer -= Time.fixedDeltaTime;
        }
        else
        {
            UpdateHistoryBuffer();
            historybufferTimer = historyBufferUpdateInterval;
        }


        for(int i = 0; i < wingSegments.Count; i++)
        {
            Vector3 relativePositionVector = relativeVectorHistoryBuffer[(relativeVectorHistoryBuffer.Count - 1) - (i)];
            Vector3 relativetargetPos = relativePositionVector * (i + 1) * distanceBetweenSegments;
            wingSegments[i].position = Vector3.Lerp(wingSegments[i].position, wingRoot.position + relativetargetPos, Time.fixedDeltaTime * 15f);

            Vector3 rotationDir = (i == 0) ? attachPoint.position - wingSegments[i].position : wingSegments[i - 1].position - wingSegments[i].position;
            Quaternion targetRotation = Quaternion.LookRotation(rotationDir, wingRoot.up);
            wingSegments[i].rotation = targetRotation;
        }
    }

    private void UpdateHistoryBuffer()
    {
        relativeVectorHistoryBuffer.Add(attachPoint.position - wingRoot.position);
        if (relativeVectorHistoryBuffer.Count >= historyBufferCapacity)
        {
            relativeVectorHistoryBuffer.RemoveAt(0);
        }
    }
}
