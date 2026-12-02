using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ElevatorTeleport : MonoBehaviour
{
     [Header("Doors")]
     public Transform leftDoor;
     public Transform rightDoor;

     [Header("Teleport")]
     public Vector3 targetPosition;

     [Header("Fade")]
     public Image fadePanel;

     bool busy = false;
     private bool hasTriggered;

     Vector3 leftClosed;
     Vector3 rightClosed;

     Vector3 leftOpen;
     Vector3 rightOpen;

     void Start()
     {
          leftClosed = leftDoor.localPosition;
          rightClosed = rightDoor.localPosition;

          leftOpen =
              leftClosed +
              new Vector3(-1.5f, 0, 0);

          rightOpen =
              rightClosed +
              new Vector3(1.5f, 0, 0);
     }

     private void OnTriggerEnter(Collider other)
     {
          if (hasTriggered)
               return;

          if (!other.CompareTag("Player"))
               return;

          hasTriggered = true;

          GetComponent<Collider>().enabled = false;

          StartCoroutine(
              ElevatorSequence(other.gameObject)
          );
     }
     IEnumerator ElevatorSequence(
     GameObject player
 )
     {
          yield return StartCoroutine(
              OpenDoors()
          );

          yield return new WaitForSeconds(1f);

          yield return StartCoroutine(
              CloseDoors()
          );

          yield return StartCoroutine(
              Fade(0, 1)
          );

          // 傳送

          CharacterController cc =
              player.GetComponent<CharacterController>();

          if (cc)
               cc.enabled = false;

          player.transform.position =
              targetPosition +
              Vector3.up * 2f;

          if (cc)
               cc.enabled = true;

          yield return new WaitForSeconds(0.5f);

          yield return StartCoroutine(
              Fade(1, 0)
          );

          yield return StartCoroutine(
              OpenDoors()
          );
     }

     IEnumerator MoveDoors(
         Vector3 leftTarget,
         Vector3 rightTarget
     )
     {
          float t = 0;

          Vector3 startL =
              leftDoor.localPosition;

          Vector3 startR =
              rightDoor.localPosition;

          while (t < 1)
          {
               t += Time.deltaTime;

               leftDoor.localPosition =
                   Vector3.Lerp(
                       startL,
                       leftTarget,
                       t
                   );

               rightDoor.localPosition =
                   Vector3.Lerp(
                       startR,
                       rightTarget,
                       t
                   );

               yield return null;
          }
     }

     IEnumerator Fade(
         float startAlpha,
         float endAlpha
     )
     {
          Color c = fadePanel.color;

          float t = 0;

          while (t < 1)
          {
               t += Time.deltaTime;

               c.a =
                   Mathf.Lerp(
                       startAlpha,
                       endAlpha,
                       t
                   );

               fadePanel.color = c;

               yield return null;
          }
     }

     IEnumerator OpenDoors()
     {
          Vector3 leftStart =
              leftDoor.localPosition;

          Vector3 rightStart =
              rightDoor.localPosition;

          Vector3 leftEnd =
              leftStart +
              new Vector3(-1.5f, 0, 0);

          Vector3 rightEnd =
              rightStart +
              new Vector3(1.5f, 0, 0);

          float t = 0;

          while (t < 1)
          {
               t += Time.deltaTime;

               leftDoor.localPosition =
                   Vector3.Lerp(
                       leftStart,
                       leftEnd,
                       t
                   );

               rightDoor.localPosition =
                   Vector3.Lerp(
                       rightStart,
                       rightEnd,
                       t
                   );

               yield return null;
          }
     }

     IEnumerator CloseDoors()
     {
          Vector3 leftStart =
              leftDoor.localPosition;

          Vector3 rightStart =
              rightDoor.localPosition;

          Vector3 leftEnd =
              new Vector3(
                  -0.9f,
                  leftStart.y,
                  leftStart.z
              );

          Vector3 rightEnd =
              new Vector3(
                  0.9f,
                  rightStart.y,
                  rightStart.z
              );

          float t = 0;

          while (t < 1)
          {
               t += Time.deltaTime;

               leftDoor.localPosition =
                   Vector3.Lerp(
                       leftStart,
                       leftEnd,
                       t
                   );

               rightDoor.localPosition =
                   Vector3.Lerp(
                       rightStart,
                       rightEnd,
                       t
                   );

               yield return null;
          }
     }
}