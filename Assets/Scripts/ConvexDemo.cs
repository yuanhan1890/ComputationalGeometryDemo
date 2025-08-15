using System;
using System.Collections;
using System.Collections.Generic;
using Drawing;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class ConvexDemo : MonoBehaviour
{
    public int seed = 1;
    public int pointsLength = 100;
    public float3[] points;
    public float3 normal = new float3(0, 0, -1);

    public List<int> convex;

    public void Awake()
    {
        Random.seed = seed;
        var width = 50;
        var height = 50;

        points = new float3[pointsLength];
        for (int i = 0; i < pointsLength; i++)
        {
            points[i] = new float3(Random.Range(-width, width), Random.Range(-height, height), 0);
        }

        Array.Sort(points, (p1, p2) =>
        {
            if (math.abs(p1.x - p2.x) < 1e-6f)
            {
                return p1.y.CompareTo(p2.y);
            }

            return p1.x.CompareTo(p2.x);
        });

        convex = new();
        convex.Add(0);
        convex.Add(1);
        for (var i = 2; i < points.Length; i += 1)
        {
            convex.Add(i);
            while (convex.Count >= 3 && !lastIsTurnRight(points, convex))
            {
                convex.RemoveAt(convex.Count - 2);
            }
        }

        var lowerConvex = new List<int>();
        lowerConvex.Add(points.Length - 1);
        lowerConvex.Add(points.Length - 2);
        for (var i = points.Length - 3; i >= 0; i -= 1)
        {
            lowerConvex.Add(i);
            while (lowerConvex.Count >= 3 && !lastIsTurnRight(points, lowerConvex))
            {
                lowerConvex.RemoveAt(lowerConvex.Count - 2);
            }
        }

        for (var i = 1; i < lowerConvex.Count; i += 1)
        {
            convex.Add(lowerConvex[i]);
        }
    }

    public bool lastIsTurnRight(float3[] points, List<int> convex)
    {
        var p2 = points[convex[^1]];
        var p1 = points[convex[^2]];
        var p0 = points[convex[^3]];

        var slope01 = calculateSlope(p0, p1);
        var slope12 = calculateSlope(p1, p2);

        if (slope12 > slope01)
        {
            return false;
        }

        return true;
    }

    public float calculateSlope(float3 p0, float3 p1)
    {
        var x1 = p0.x;
        var y1 = p0.y;
        var x2 = p1.x;
        var y2 = p1.y;
        if (math.abs(x1 - x2) < 1e-6)
        {
            return float.PositiveInfinity;
        }

        return (y2 - y1) / (x2 - x1);
    }

    public void Update()
    {
        using (var draw = DrawingManager.GetBuilder())
        {
            for (var i = 0; i < points.Length; i++)
            {
                var p = points[i];
                draw.SolidCircle(p, normal, 0.6f);
            }

            for (var i = 0; i < convex.Count - 1; i += 1)
            {
                var a = points[convex[i]];
                var b = points[convex[i + 1]];
                draw.Line(a, b);
            }
        }
    }
}