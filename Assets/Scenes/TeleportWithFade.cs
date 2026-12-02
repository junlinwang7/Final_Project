using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TeleportWithFade : MonoBehaviour
{
     public Vector3 targetPosition;

     public Image fadePanel;

     public float fadeSpeed = 2f;

     private void OnTriggerEnter(Collider other)
     {
          if (!other.CompareTag("Player"))
               return;

          StartCoroutine(
              TeleportSequence(other.gameObject)
          );
     }

     IEnumerator TeleportSequence(GameObject player)
     {
          Color c = fadePanel.color;

          // 漸黑

          while (c.a < 1f)
          {
               c.a += Time.deltaTime * fadeSpeed;

               fadePanel.color = c;

               yield return null;
          }

          CharacterController cc =
              player.GetComponent<CharacterController>();

          if (cc != null)
               cc.enabled = false;

          player.transform.position =
              targetPosition + Vector3.up * 2f;

          if (cc != null)
               cc.enabled = true;

          yield return new WaitForSeconds(0.5f);

          // 漸亮

          while (c.a > 0f)
          {
               c.a -= Time.deltaTime * fadeSpeed;

               fadePanel.color = c;

               yield return null;
          }

          Destroy(gameObject);
     }
}