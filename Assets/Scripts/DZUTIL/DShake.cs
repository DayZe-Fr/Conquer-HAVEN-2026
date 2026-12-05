using System.Collections.Generic;
using UnityEngine;

public static class DShakeLib
{
    private static DZUtil_Driver TheDriver;
    public static DZUtil_Driver currDriver => TheDriver;

    public static bool IsInitialized = false;


    private static List<Shake> currentShakes = new List<Shake>();

    public static Vector3 currentShakeOffset; //terrible idea but i couldnt think of how to allow for control of the camera withou tthe shake overriding it
    // idont have time to figure it out rn ima have to run with it


    public static void setInitialized(bool val)
    {
        DTweenLib.IsInitialized = val;
        IsInitialized = val;
    }
    

    public static void runShake(float DeltaTime)
    {
        Vector3 FinalOffset = Vector3.zero;

        for (int i = currentShakes.Count - 1; i >= 0; i--)
        {
            Shake Current = currentShakes[i];

            if (Current.Progress >= Current.Duration)
            {
                currentShakes.RemoveAt(i);
                continue;
            }

            Vector3 newOffset = Current.update(DeltaTime);

            if (newOffset.magnitude > FinalOffset.magnitude)
            {
                FinalOffset = newOffset;
            }
        }

        currentShakeOffset = FinalOffset;
        
    }

    public static void DoShake(float magnitude, float time)
    {
        if (!IsInitialized)
        {
            Init();
        } else if (TheDriver == null)
        {
            TheDriver = DTweenLib.currDriver;
        }
        
        Shake NewShake = new Shake();
        NewShake.Magnitude = magnitude;
        NewShake.Duration = time;

        currentShakes.Add(NewShake);
    }

    static void Init()
    {
        setInitialized(true);
        // IsInitialized = true;
        GameObject Driver = new GameObject("DTweenDriver");
        Driver.AddComponent<DZUtil_Driver>();
        TheDriver = Driver.GetComponent<DZUtil_Driver>();
    }


    

}

public class Shake
{
    public float Progress;
    public float Duration;
    public float Magnitude;

    public Vector3 update(float deltaTime)
    {
        float progress01 = Mathf.Clamp01(Progress/Duration);
        
        float currentMagnitude = Magnitude * Mathf.Pow(1f - progress01, 0.5f);

        Vector3 Offset = Random.insideUnitSphere * currentMagnitude;

        Progress += deltaTime;
        return Offset;
    } 
}
