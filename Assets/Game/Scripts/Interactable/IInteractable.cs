using UnityEngine;


public interface IInteractable
{
    string Name { get; }
    void Interact(PlayerCharacter character);
}

