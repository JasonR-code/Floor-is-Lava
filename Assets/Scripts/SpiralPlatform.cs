
using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class SpiralPlatforms : MonoBehaviour
{
    [Header("Ring Generation")]
    public int ringCount = 24;

    public float startingRadius = 5.2f;
    public float radiusIncrease = 4.2f;
    public float heightIncrease = 1.55f;

    [Header("Random Platform Spacing")]
    public float averageSpacing = 8.4f;
    public float minimumGap = 5.8f;
    public float maximumGap = 11f;

    public int minimumPlatformsPerRing = 4;

    [Header("Platform Size")]
    public float minPlatformSize = 1.15f;
    public float maxPlatformSize = 2.2f;
    public float platformThickness = 0.6f;

    [Header("Rotation")]
    public float rotationSpeed = 8f;

    [Header("Jump Reachability")]
    public float upwardJumpDistance = 5.2f;
    public float sidewaysJumpDistance = 7f;

    public int generationAttempts = 80;
    public int detourFrequency = 3;

    [Header("Randomization")]
    public bool randomizeOnRestart = true;
    public int seed = 42;

    [Header("Appearance")]
    public Material platformMaterial;

    private System.Random random;

    private void Awake()
    {
        if (randomizeOnRestart)
        {
            random = new System.Random();
        }
        else
        {
            random = new System.Random(seed);
        }

        GeneratePlatforms();
    }

    private void Update()
    {
        transform.Rotate(
            0f,
            rotationSpeed * Time.deltaTime,
            0f,
            Space.World
        );

        Physics.SyncTransforms();
    }

    private void GeneratePlatforms()
    {
        Vector3[] previousPositions = null;

        bool[] previousReachable = null;
        bool[] previousEntries = null;

        for (int ring = 0; ring < ringCount; ring++)
        {
            float radius =
                startingRadius + ring * radiusIncrease;

            float surfaceHeight =
                0.3f + (ring + 1) * heightIncrease;

            float y =
                surfaceHeight - platformThickness / 2f;

            Vector3[] chosenPositions = null;
            bool[] chosenEntries = null;

            if (ring == 0)
            {
                chosenPositions = GenerateRandomRing(
                    radius,
                    y,
                    RandomFloat(0f, Mathf.PI * 2f)
                );

                chosenEntries =
                    new bool[chosenPositions.Length];

                for (int i = 0;
                    i < chosenEntries.Length;
                    i++)
                {
                    chosenEntries[i] = true;
                }
            }
            else
            {
                bool preferDetour =
                    detourFrequency > 0
                    && ring % detourFrequency == 0;

                int bestScore = int.MaxValue;

                for (int attempt = 0;
                    attempt < generationAttempts;
                    attempt++)
                {
                    Vector3[] candidatePositions =
                        GenerateRandomRing(
                            radius,
                            y,
                            RandomFloat(
                                0f,
                                Mathf.PI * 2f
                            )
                        );

                    bool[] candidateEntries =
                        FindUpwardConnections(
                            previousPositions,
                            previousReachable,
                            candidatePositions
                        );

                    if (!ContainsTrue(candidateEntries))
                    {
                        continue;
                    }

                    if (!preferDetour)
                    {
                        chosenPositions =
                            candidatePositions;

                        chosenEntries =
                            candidateEntries;

                        break;
                    }

                    int score = CountDirectRoutes(
                        previousPositions,
                        previousEntries,
                        candidatePositions
                    );

                    if (score < bestScore)
                    {
                        bestScore = score;

                        chosenPositions =
                            candidatePositions;

                        chosenEntries =
                            candidateEntries;
                    }

                    if (score == 0)
                    {
                        break;
                    }
                }

                if (chosenPositions == null)
                {
                    int anchorIndex = 0;

                    for (int i = 0;
                        i < previousReachable.Length;
                        i++)
                    {
                        if (previousReachable[i])
                        {
                            anchorIndex = i;
                            break;
                        }
                    }

                    Vector3 anchor =
                        previousPositions[anchorIndex];

                    float anchorAngle = Mathf.Atan2(
                        anchor.z,
                        anchor.x
                    );

                    chosenPositions = GenerateRandomRing(
                        radius,
                        y,
                        anchorAngle
                    );

                    chosenEntries =
                        FindUpwardConnections(
                            previousPositions,
                            previousReachable,
                            chosenPositions
                        );
                }

                if (!ContainsTrue(chosenEntries))
                {
                    Debug.LogWarning(
                        "Ring " + (ring + 1)
                        + " could not be connected. "
                        + "Reduce Radius Increase."
                    );

                    break;
                }
            }

            bool[] reachable = FindSidewaysConnections(
                chosenPositions,
                chosenEntries
            );

            for (int i = 0;
                i < chosenPositions.Length;
                i++)
            {
                CreatePlatform(
                    chosenPositions[i],
                    ring,
                    i
                );
            }

            previousPositions = chosenPositions;
            previousReachable = reachable;
            previousEntries = chosenEntries;
        }

        Physics.SyncTransforms();
    }

    private Vector3[] GenerateRandomRing(
        float radius,
        float y,
        float startingAngle
    )
    {
        float circumference =
            2f * Mathf.PI * radius;

        int platformCount = Mathf.Max(
            minimumPlatformsPerRing,
            Mathf.RoundToInt(
                circumference / averageSpacing
            )
        );

        float actualAverage =
            circumference / platformCount;

        float minGap = Mathf.Min(
            minimumGap,
            actualAverage
        );

        float maxGap = Mathf.Max(
            maximumGap,
            actualAverage
        );

        float[] gaps = new float[platformCount];

        float remainingDistance = circumference;

        for (int i = 0; i < platformCount; i++)
        {
            int remainingGaps =
                platformCount - i - 1;

            float lowestPossible = Mathf.Max(
                minGap,
                remainingDistance
                - remainingGaps * maxGap
            );

            float highestPossible = Mathf.Min(
                maxGap,
                remainingDistance
                - remainingGaps * minGap
            );

            float gap;

            if (remainingGaps == 0)
            {
                gap = remainingDistance;
            }
            else
            {
                gap = RandomFloat(
                    lowestPossible,
                    highestPossible
                );
            }

            gaps[i] = gap;

            remainingDistance -= gap;
        }

        for (int i = gaps.Length - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);

            float temporary = gaps[i];

            gaps[i] = gaps[j];
            gaps[j] = temporary;
        }

        Vector3[] positions =
            new Vector3[platformCount];

        float angle = startingAngle;

        for (int i = 0; i < platformCount; i++)
        {
            positions[i] = new Vector3(
                Mathf.Cos(angle) * radius,
                y,
                Mathf.Sin(angle) * radius
            );

            angle += gaps[i] / radius;
        }

        return positions;
    }

    private bool[] FindUpwardConnections(
        Vector3[] previousPositions,
        bool[] previousReachable,
        Vector3[] newPositions
    )
    {
        bool[] reachable =
            new bool[newPositions.Length];

        for (int i = 0;
            i < newPositions.Length;
            i++)
        {
            for (int j = 0;
                j < previousPositions.Length;
                j++)
            {
                if (!previousReachable[j])
                {
                    continue;
                }

                float distance = HorizontalDistance(
                    newPositions[i],
                    previousPositions[j]
                );

                if (distance <= upwardJumpDistance)
                {
                    reachable[i] = true;
                    break;
                }
            }
        }

        return reachable;
    }

    private bool[] FindSidewaysConnections(
        Vector3[] positions,
        bool[] entries
    )
    {
        bool[] reachable =
            (bool[])entries.Clone();

        Queue<int> queue = new Queue<int>();

        for (int i = 0; i < reachable.Length; i++)
        {
            if (reachable[i])
            {
                queue.Enqueue(i);
            }
        }

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            for (int i = 0; i < positions.Length; i++)
            {
                if (reachable[i])
                {
                    continue;
                }

                float distance = HorizontalDistance(
                    positions[current],
                    positions[i]
                );

                if (distance <= sidewaysJumpDistance)
                {
                    reachable[i] = true;

                    queue.Enqueue(i);
                }
            }
        }

        return reachable;
    }

    private int CountDirectRoutes(
        Vector3[] previousPositions,
        bool[] previousEntries,
        Vector3[] newPositions
    )
    {
        int count = 0;

        for (int i = 0;
            i < previousPositions.Length;
            i++)
        {
            if (!previousEntries[i])
            {
                continue;
            }

            for (int j = 0;
                j < newPositions.Length;
                j++)
            {
                float distance = HorizontalDistance(
                    previousPositions[i],
                    newPositions[j]
                );

                if (distance <= upwardJumpDistance)
                {
                    count++;
                    break;
                }
            }
        }

        return count;
    }

    private void CreatePlatform(
        Vector3 position,
        int ring,
        int index
    )
    {
        float width = RandomFloat(
            minPlatformSize,
            maxPlatformSize
        );

        float depth = RandomFloat(
            minPlatformSize,
            maxPlatformSize
        );

        GameObject platform =
            GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

        platform.name =
            "Ring_" + (ring + 1).ToString("00")
            + "_Platform_"
            + (index + 1).ToString("00");

        platform.transform.SetParent(
            transform,
            false
        );

        platform.transform.localPosition =
            position;

        float angle = Mathf.Atan2(
            position.z,
            position.x
        ) * Mathf.Rad2Deg;

        platform.transform.localRotation =
            Quaternion.Euler(0f, -angle, 0f);

        platform.transform.localScale =
            new Vector3(
                width,
                platformThickness,
                depth
            );

        if (platformMaterial != null)
        {
            platform.GetComponent<Renderer>()
                .sharedMaterial = platformMaterial;
        }
    }

    private float HorizontalDistance(
        Vector3 a,
        Vector3 b
    )
    {
        float x = a.x - b.x;
        float z = a.z - b.z;

        return Mathf.Sqrt(x * x + z * z);
    }

    private float RandomFloat(float min, float max)
    {
        return Mathf.Lerp(
            min,
            max,
            (float)random.NextDouble()
        );
    }

    private bool ContainsTrue(bool[] values)
    {
        foreach (bool value in values)
        {
            if (value)
            {
                return true;
            }
        }

        return false;
    }
}
