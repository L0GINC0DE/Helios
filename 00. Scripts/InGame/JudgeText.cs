using System;
using UnityEngine;


public enum JudgeType
{
    perfect,
    great,
    good,
    miss
}
public class JudgeText : MonoBehaviour
{
    
    [SerializeField] private GameObject[] particles;

    public void ShowText(int lane, bool isBar, JudgeType judgeType)
    {
        int particleIndex = (int)judgeType;

        if (!isBar)
        {
            ParticleSystem[] particle = particles[lane].GetComponentsInChildren<ParticleSystem>();
            PlayJudgeParticle(particle, particleIndex);
        }
        if (isBar)
        {
            ParticleSystem[] particle = particles[lane + 4].GetComponentsInChildren<ParticleSystem>();
            PlayJudgeParticle(particle, particleIndex);
        }
    }

    private void PlayJudgeParticle(ParticleSystem[] particle, int index)
    {
        if (particle == null || index < 0 || index >= particle.Length) return;

        particle[index].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle[index].Play(true);
    }

    public void ClearText()
    {
        foreach (GameObject particleRoot in particles)
        {
            if (particleRoot == null) continue;

            ParticleSystem[] particleSystems = particleRoot.GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem particleSystem in particleSystems)
            {
                particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                particleSystem.Clear(true);
            }
        }
    }
}
