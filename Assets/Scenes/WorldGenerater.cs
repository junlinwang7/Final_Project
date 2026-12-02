using UnityEngine;
using UnityEngine.UIElements;

[ExecuteAlways]
public class WorldGenerator : MonoBehaviour
{
     public Material wallMat;
     
     public Material ceilingMat;
     public Material forestFloorMat;
     public Material floor1FloorMat;
     public Material floor2FloorMat;
     public Material floor3FloorMat;
     public GameObject treePrefab;
     public GameObject paperPrefab;
     public GameObject keyPrefab;
     public GameObject elevatorPrefab;
     public Light sceneLight;
     public int treeCount = 120;

     const float WALL_H = 3f;
     const float WALL_T = 0.3f;

     [ContextMenu("Generate World")]
     public void GenerateWorld()
     {
          CreateHub(new Vector3(0, 0, 0));

          CreateForest(new Vector3(300, 0, 0));

          CreateFloor1(new Vector3(600, 0, 0));

          CreateFloor2(new Vector3(900, 0, 0));

          CreateFloor3(new Vector3(1200, 0, 0));
     }

     void CreateHub(Vector3 origin)
     {
          CreateGround(
              origin,
              30,
              30,
              "BaseHub",
              floor1FloorMat
          );

          CreateCeiling(
              origin,
              30,
              30
          );

          CreateWall(
              origin + new Vector3(0, 1.5f, 15),
              new Vector3(30, 3, 0.3f)
          );

          CreateWall(
              origin + new Vector3(0, 1.5f, -15),
              new Vector3(30, 3, 0.3f)
          );

          CreateWall(
              origin + new Vector3(15, 1.5f, 0),
              new Vector3(0.3f, 3, 30)
          );

          CreateWall(
              origin + new Vector3(-15, 1.5f, 0),
              new Vector3(0.3f, 3, 30)
          );

          CreateLight(
              origin + new Vector3(0, 2.5f, 0),
              4f,
              30f,
              Color.white
          );

          SpawnPaperInHub(origin);
     }
     void CreateForest(Vector3 origin)
     {
          CreateGround(
       origin,
       150,
       150,
       "ForestGround",
       forestFloorMat
   );

          SpawnTrees(origin);

          void SpawnTrees(Vector3 origin)
          {
               if (treePrefab == null)
                    return;

               for (int i = 0; i < treeCount; i++)
               {
                    float x = Random.Range(-70f, 70f);
                    float z = Random.Range(-70f, 70f);

                    GameObject tree = Instantiate(
                        treePrefab,
                        origin + new Vector3(x, 0, z),
                        Quaternion.Euler(
                            0,
                            Random.Range(0, 360),
                            0
                        ),
                        transform
                    );

                    float scale =
                        Random.Range(0.8f, 1.3f);

                    tree.transform.localScale *= scale;
               }
          }

          RenderSettings.ambientLight =
              new Color(
                  0.6f,
                  0.6f,
                  0.6f
              );

     }

     void CreateFloor1(Vector3 o)
     {
          CreateGround(
              o,
              120,
              120,
              "Floor1",
              floor1FloorMat
          );

          CreateCeiling(
              o,
              120,
              120
          );

          CreateWall(
              o + new Vector3(0, 1.5f, 60),
              new Vector3(120, 3, 0.3f)
          );

          CreateWall(
              o + new Vector3(0, 1.5f, -60),
              new Vector3(120, 3, 0.3f)
          );

          CreateWall(
              o + new Vector3(60, 1.5f, 0),
              new Vector3(0.3f, 3, 120)
          );

          CreateWall(
              o + new Vector3(-60, 1.5f, 0),
              new Vector3(0.3f, 3, 120)
          );

          CreateMazeWalls(
              o,
              40,
              100
          );

          for (int x = -30; x <= 30; x += 20)
          {
               CreateLight(
                   o + new Vector3(
                       x,
                       2.5f,
                       0
                   ),
                   3.5f,
                   25f,
                   new Color(
                       1f,
                       0.98f,
                       0.9f
                   )
               );
          }

          // Invisible Border

          CreateInvisibleWall(
              o + new Vector3(0, 2.5f, 65),
              new Vector3(130, 5, 1)
          );

          CreateInvisibleWall(
              o + new Vector3(0, 2.5f, -65),
              new Vector3(130, 5, 1)
          );

          CreateInvisibleWall(
              o + new Vector3(65, 2.5f, 0),
              new Vector3(1, 5, 130)
          );

          CreateInvisibleWall(
              o + new Vector3(-65, 2.5f, 0),
              new Vector3(1, 5, 130)
          );

          SpawnElevatorOnLeftWall(o);
     }
     void CreateFloor2(Vector3 o)
     {
          CreateGround(
              o,
              120,
              120,
              "Floor2",
              floor2FloorMat
          );

          CreateCeiling(
              o,
              120,
              120
          );

          CreateWall(
              o + new Vector3(0, 1.5f, 60),
              new Vector3(120, 3, 0.3f)
          );

          CreateWall(
              o + new Vector3(0, 1.5f, -60),
              new Vector3(120, 3, 0.3f)
          );

          CreateWall(
              o + new Vector3(60, 1.5f, 0),
              new Vector3(0.3f, 3, 120)
          );

          CreateWall(
              o + new Vector3(-60, 1.5f, 0),
              new Vector3(0.3f, 3, 120)
          );

          CreateMazeWalls(
              o,
              60,
              100
          );

          for (int x = -30; x <= 30; x += 25)
          {
               CreateLight(
                   o + new Vector3(
                       x,
                       2.5f,
                       0
                   ),
                   2f,
                   20f,
                   new Color(
                       1f,
                       0.95f,
                       0.85f
                   )
               );
          }

          SpawnKeys(o);

          SpawnElevatorOnLeftWall(o);
     }


     void CreateFloor3(Vector3 o)
     {
          CreateGround(
              o,
              150,
              150,
              "Maze",
              floor3FloorMat
          );

          CreateCeiling(
              o,
              150,
              150
          );

          CreateWall(
              o + new Vector3(0, 1.5f, 75),
              new Vector3(150, 3, 0.3f)
          );

          CreateWall(
              o + new Vector3(0, 1.5f, -75),
              new Vector3(150, 3, 0.3f)
          );

          CreateWall(
              o + new Vector3(75, 1.5f, 0),
              new Vector3(0.3f, 3, 150)
          );

          CreateWall(
              o + new Vector3(-75, 1.5f, 0),
              new Vector3(0.3f, 3, 150)
          );

          CreateMazeWalls(
              o,
              120,
              130
          );

          for (int x = -50; x <= 50; x += 35)
          {
               CreateLight(
                   o + new Vector3(
                       x,
                       2.5f,
                       0
                   ),
                   0.8f,
                   15f,
                   new Color(
                       1f,
                       0.92f,
                       0.75f
                   )
               );
          }

          RenderSettings.ambientLight =
              new Color(
                  0.08f,
                  0.08f,
                  0.08f
              );

          SpawnElevatorOnLeftWall(o);
     }

     void CreateRoomWalls(
     Vector3 center,
     float size
 )
     {
          float half = size / 2f;

          float opening = 3f;

          bool openFront = Random.value > 0.5f;
          bool openBack = Random.value > 0.5f;
          bool openLeft = Random.value > 0.5f;
          bool openRight = Random.value > 0.5f;

          CreateSide(
              center + new Vector3(0, 0, half),
              size,
              true,
              openFront,
              opening
          );

          CreateSide(
              center + new Vector3(0, 0, -half),
              size,
              true,
              openBack,
              opening
          );

          CreateSide(
              center + new Vector3(-half, 0, 0),
              size,
              false,
              openLeft,
              opening
          );

          CreateSide(
              center + new Vector3(half, 0, 0),
              size,
              false,
              openRight,
              opening
          );
     }

     

     void CreateGround(
       Vector3 pos,
       float width,
       float depth,
       string objName,
       Material mat
   )
     {
          GameObject obj =
              GameObject.CreatePrimitive(
                  PrimitiveType.Cube
              );

          obj.transform.SetParent(transform);

          obj.name = objName;

          obj.transform.position =
              pos +
              new Vector3(0, -0.5f, 0);

          obj.transform.localScale =
              new Vector3(width, 1, depth);

          if (mat)
          {
               obj.GetComponent<Renderer>()
                  .material = mat;
          }
     }

     void CreateCeiling(
         Vector3 pos,
         float width,
         float depth
     )
     {
          GameObject obj =
              GameObject.CreatePrimitive(
                  PrimitiveType.Cube
              );

          obj.transform.SetParent(transform);

          obj.name = "Ceiling";

          obj.transform.position =
              pos + new Vector3(
                  0,
                  WALL_H,
                  0
              );

          obj.transform.localScale =
              new Vector3(
                  width,
                  WALL_T,
                  depth
              );

          if (ceilingMat)
               obj.GetComponent<Renderer>()
                   .material = ceilingMat;
     }

     void CreateWall(
         Vector3 pos,
         Vector3 scale
     )
     {
          GameObject wall =
              GameObject.CreatePrimitive(
                  PrimitiveType.Cube
              );

          wall.transform.SetParent(transform);

          wall.name = "Wall";

          wall.transform.position =
              pos;

          wall.transform.localScale =
              scale;

          if (wallMat)
               wall.GetComponent<Renderer>()
                   .material = wallMat;
     }

     void CreateMazeWalls(
         Vector3 o,
         int wallCount,
         float areaSize
     )
     {
          Random.InitState(1234);

          for (int i = 0; i < wallCount; i++)
          {
               bool vertical =
                   Random.value > 0.5f;

               float x =
                   Random.Range(
                       -areaSize / 2f,
                       areaSize / 2f
                   );

               float z =
                   Random.Range(
                       -areaSize / 2f,
                       areaSize / 2f
                   );

               float length =
                   Random.Range(
                       8f,
                       18f
                   );

               if (vertical)
               {
                    CreateWall(
                        o + new Vector3(
                            x,
                            1.5f,
                            z
                        ),
                        new Vector3(
                            WALL_T,
                            WALL_H,
                            length
                        )
                    );
               }
               else
               {
                    CreateWall(
                        o + new Vector3(
                            x,
                            1.5f,
                            z
                        ),
                        new Vector3(
                            length,
                            WALL_H,
                            WALL_T
                        )
                    );
               }
          }
     }

     [ContextMenu("Clear World")]
     public void ClearWorld()
     {
#if UNITY_EDITOR

          while (transform.childCount > 0)
          {
               DestroyImmediate(
                   transform.GetChild(0).gameObject
               );
          }

#endif
     }

     void CreateSide(
     Vector3 center,
     float length,
     bool horizontal,
     bool hasOpening,
     float opening
 )
     {
          if (!hasOpening)
          {
               if (horizontal)
               {
                    CreateWall(
                        center + new Vector3(
                            0,
                            WALL_H / 2f,
                            0
                        ),
                        new Vector3(
                            length,
                            WALL_H,
                            WALL_T
                        )
                    );
               }
               else
               {
                    CreateWall(
                        center + new Vector3(
                            0,
                            WALL_H / 2f,
                            0
                        ),
                        new Vector3(
                            WALL_T,
                            WALL_H,
                            length
                        )
                    );
               }

               return;
          }

          float segment =
              (length - opening) / 2f;

          if (horizontal)
          {
               CreateWall(
                   center + new Vector3(
                       -(opening + segment) / 2f,
                       WALL_H / 2f,
                       0
                   ),
                   new Vector3(
                       segment,
                       WALL_H,
                       WALL_T
                   )
               );

               CreateWall(
                   center + new Vector3(
                       (opening + segment) / 2f,
                       WALL_H / 2f,
                       0
                   ),
                   new Vector3(
                       segment,
                       WALL_H,
                       WALL_T
                   )
               );
          }
          else
          {
               CreateWall(
                   center + new Vector3(
                       0,
                       WALL_H / 2f,
                       -(opening + segment) / 2f
                   ),
                   new Vector3(
                       WALL_T,
                       WALL_H,
                       segment
                   )
               );

               CreateWall(
                   center + new Vector3(
                       0,
                       WALL_H / 2f,
                       (opening + segment) / 2f
                   ),
                   new Vector3(
                       WALL_T,
                       WALL_H,
                       segment
                   )
               );
          }
     }

     void CreateLight(
         Vector3 pos,
         float intensity,
         float range,
         Color color
     )
     {
          GameObject lightObj =
              new GameObject("Light");

          lightObj.transform.SetParent(transform);
          lightObj.transform.position = pos;

          Light l =
              lightObj.AddComponent<Light>();

          l.type = LightType.Point;

          l.intensity = intensity;

          l.range = range;

          l.color = color;
     }

     void CreateInvisibleWall(
         Vector3 pos,
         Vector3 scale
     )
     {
          GameObject wall =
              GameObject.CreatePrimitive(
                  PrimitiveType.Cube
              );

          wall.transform.SetParent(transform);

          wall.name = "InvisibleWall";

          wall.transform.position = pos;

          wall.transform.localScale = scale;

          wall.GetComponent<MeshRenderer>()
              .enabled = false;
     }

     void SpawnPaperInHub(Vector3 origin)
     {
          float x =
              Random.Range(-10f, 10f);

          float z =
              Random.Range(-10f, 10f);

          Instantiate(
              paperPrefab,
              origin + new Vector3(
                  x,
                  1f,
                  z
              ),
              Quaternion.identity,
              transform
          );
     }

     void SpawnKeys(Vector3 origin)
     {
          for (int i = 0; i < 4; i++)
          {
               float x =
                   Random.Range(-40f, 40f);

               float z =
                   Random.Range(-40f, 40f);

               Instantiate(
                   keyPrefab,
                   origin +
                   new Vector3(
                       x,
                       1f,
                       z
                   ),
                   Quaternion.identity,
                   transform
               );
          }
     }
     void SpawnElevatorOnLeftWall(Vector3 o)
     {
          float wallHalf = 60f;

          Vector3 pos =
              o +
              new Vector3(
                  -wallHalf + 2.5f,
                  0,
                  0
              );

          GameObject elevator =
              Instantiate(
                  elevatorPrefab,
                  pos,
                  Quaternion.Euler(
                      0,
                      90,
                      0
                  ),
                  transform
              );

          // 電梯燈

          GameObject lightObj =
              new GameObject(
                  "ElevatorLight"
              );

          lightObj.transform.SetParent(
              elevator.transform
          );

          lightObj.transform.localPosition =
              new Vector3(
                  0,
                  2.2f,
                  0
              );

          Light l =
              lightObj.AddComponent<Light>();

          l.type = LightType.Point;

          l.range = 8f;

          l.intensity = 3f;

          l.color =
              new Color(
                  1f,
                  0.95f,
                  0.85f
              );
     }
}

