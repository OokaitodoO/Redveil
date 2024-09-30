using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleController : MonoBehaviour
{
    public ParticleSystem particle;
    public ParticleSystem particleOriginal;
    public Transform particleRHandPos;
    public Transform particleLHandPos;
    void EnableParticleRHand()
    {
        particle = particleOriginal;
        particle = Instantiate(particle, particleRHandPos.position, particleRHandPos.rotation);
    }
    void EnableParticleLHand()
    {
        particle = particleOriginal;
        particle = Instantiate(particle, particleLHandPos.position, particleLHandPos.rotation);
    }

}
