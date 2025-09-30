using UnityEngine;

public interface IInteractable
{
    public void Interact();
}


public interface IPlayerController
{
    public void AddForce(Vector3 direction, float force);
}


public interface IEnemyState
{
    public void StartState();
    public void StopState();
    public EnemyStates StateName { set; get; }
}