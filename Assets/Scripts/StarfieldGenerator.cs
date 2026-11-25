using UnityEngine;

public class StarfieldGenerator : MonoBehaviour
{
    public int starCount = 1500;
    public float starDistance = 100f;
    public float starSize = 0.12f;

    void Start()
    {
        ParticleSystem stars = gameObject.AddComponent<ParticleSystem>();

        stars.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = stars.main;
        main.loop = false;
        main.startSpeed = 0f;
        main.startLifetime = Mathf.Infinity;
        main.maxParticles = starCount;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0f;

        var emission = stars.emission;
        emission.enabled = false;

        var shape = stars.shape;
        shape.enabled = false;

        var renderer = stars.GetComponent<ParticleSystemRenderer>();

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

        if (shader != null)
        {
            renderer.material = new Material(shader);
        }

        ParticleSystem.Particle[] particles =
            new ParticleSystem.Particle[starCount];

        for (int i = 0; i < starCount; i++)
        {
            particles[i].position =
                transform.position + Random.onUnitSphere * starDistance;

            particles[i].startSize =
                Random.Range(starSize * 0.4f, starSize);

            particles[i].startColor = Color.white;
            particles[i].startLifetime = Mathf.Infinity;
            particles[i].remainingLifetime = Mathf.Infinity;
        }

        stars.Play();
        stars.SetParticles(particles, starCount);
    }
}