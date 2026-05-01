using UnityEngine;
using UnityEngine.UI;
//using RogueNetwork;


public class TextParserConnector : MonoBehaviour // This sits on the "Text Parser" object with the "InputField" component
{
    [Header("Target Manager")]
    [SerializeField] private string targetTag = "RoomName"; // Inpsector --- Change to "Stairway" etc
    [SerializeField] private GameManager gm; // --- Leave Blank, this is hooked up automatically in awake

    [Header("Input Field")]
    [SerializeField] private InputField targetInputField; // Inspector --- drag in the InputField component that is on the same object of this script

    private void Awake()
    {
        Debug.Log("[TextParserConnector] Awake started.");

        // STEP 1: Ensure we have an InputField
        if (targetInputField == null)
        {
            targetInputField = GetComponent<InputField>();
            Debug.Log("[TextParserConnector] Attempted to find InputField on same object.");
        }

        if (targetInputField == null)
        {
            Debug.LogError("[TextParserConnector] No InputField found. Cannot continue.");
            return;
        }

        Debug.Log("[TextParserConnector] InputField found.");

        // STEP 2: Find the correct GameManager via tag
        GameObject managerObject = GameObject.FindGameObjectWithTag(targetTag);

        if (managerObject == null)
        {
            Debug.LogError($"[TextParserConnector] No object found with tag: {targetTag}");
            return;
        }

        Debug.Log($"[TextParserConnector] Found object with tag '{targetTag}': {managerObject.name}");

        gm = managerObject.GetComponent<GameManager>();

        if (gm == null)
        {
            Debug.LogError($"[TextParserConnector] Object '{managerObject.name}' does not have a GameManager component.");
            return;
        }

        Debug.Log($"[TextParserConnector] GameManager component found: {gm.name}");

        // STEP 3: Hook up the event --- note it will not show in the inspector when added (runtime listener NOT persistant listener)
        targetInputField.onSubmit.AddListener(HandleSubmit);

        Debug.Log($"[TextParserConnector] Listener added: InputField → {gm.name}.ExecuteCommand");
    }

    private void HandleSubmit(string inputText)
    {
        Debug.Log($"[TextParserConnector] Input submitted: '{inputText}'");

        if (gm == null)
        {
            Debug.LogError("[TextParserConnector] GameManager reference is null at submit.");
            return;
        }

        Debug.Log($"[TextParserConnector] Forwarding command to {gm.name}.ExecuteCommand");

        gm.ExecuteCommand(inputText);
    }

    private void OnDestroy()
    {
        if (targetInputField != null)
        {
            targetInputField.onSubmit.RemoveListener(HandleSubmit);
            Debug.Log("[TextParserConnector] Listener removed on destroy.");
        }
    }
}