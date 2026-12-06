using UnityEngine;

public class AttackButtonScript : MonoBehaviour
{
    private PlayerBehaviour player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<PlayerBehaviour>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AttackButtonPressed()
    {
        player.Attack();
    }
}
