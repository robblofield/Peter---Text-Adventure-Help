using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private string roomName;

    public void ExecuteCommand(string command)
    {
        Debug.Log($"{roomName} received command: {command}");
    }
}