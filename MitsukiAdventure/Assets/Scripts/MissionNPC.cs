
using UnityEngine;
using UnityEngine.InputSystem;

public class MissionNPC : MonoBehaviour
{
    bool playerNear = false;
    bool missionStarted = false;

    void Update()
    {
        if (playerNear && !missionStarted)
        {
            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                missionStarted = true;
                Debug.Log("荷物配達ミッション開始！");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("スペースキーでミッションを受ける");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            Debug.Log("NPCから離れました");
        }
    }
}
