using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] bool isPlayer;
    [SerializeField] int health = 60;
    [SerializeField] int score = 50;
    [SerializeField] ParticleSystem hitEffect;


    [SerializeField] bool applyCameraShake;
    CameraShake cameraShake;

    AudioPlayer audioPlayer;
    ScoreKeeper scoreKeeper;
    LevelManager levelManager;

    private void Awake()
    {
        audioPlayer = FindObjectOfType<AudioPlayer>();
        cameraShake = Camera.main.GetComponent<CameraShake>();
        scoreKeeper = FindObjectOfType<ScoreKeeper>();
        levelManager = FindObjectOfType<LevelManager>();
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        DamageDealt damageDealt = collision.GetComponent<DamageDealt>();

        if(damageDealt != null)
        {
            TakeDamage(damageDealt.GetDamage());
            PlayHitEffect();
            audioPlayer.PlayDamageTakenClip();
            ShakeCamera();
            damageDealt.Hit();     
        }
    }

    public int GetHealth()
    {
        return health;
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
         {
             Die();
            
         }
        
    }

    void Die()
    {
        if(!isPlayer)
        {
            scoreKeeper.AddToScore(score);
        }
        else
        {
            levelManager.LoadGameOver();
        }
           Destroy(gameObject);
    }

    void PlayHitEffect()
    {
        if(hitEffect != null)
        {
            ParticleSystem instance = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(instance.gameObject, instance.main.duration + instance.main.startLifetime.constantMax);
        }
    }

    void ShakeCamera()
    {
        if (cameraShake != null && applyCameraShake)
        {
            cameraShake.Play();
        }
    }

}
