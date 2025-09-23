using System;
using System.Collections;
using System.Linq;
using Eshikivo.Tilemaps;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class DemoFallingTiles : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    
    public enum FallingMode
    {
        Left,
        Right,
    }
    
    [SerializeField] private AnimationCurve fallingCurve;
    [SerializeField] private AnimationCurve alphaCurve;
    [SerializeField] private float fallSpeedMultiplier;

    private IEnumerator CoFallTiles()
    {
        var tileBases = TilemapUtils.CreateTileBaseMatrix(tilemap);

        if (tileBases?[0] == null) yield break;
        
        var width = tileBases.Length;
        var height = tileBases[0].Length;

        var xMin = tilemap.cellBounds.xMin;
        var yMin = tilemap.cellBounds.yMin;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var coordinate = new Vector3Int(x + xMin, y + yMin, 0);
                var tile = tileBases[x][y];
                var p = tilemap.GetTransformMatrix(coordinate).GetPosition().y + fallingCurve.Evaluate(0);
                var c = tilemap.GetColor(coordinate);
                c.a = alphaCurve.Evaluate(0);
                TileChangeData tileChangeData = new TileChangeData()
                {
                    position = coordinate,
                    tile = tile,
                    transform = Matrix4x4.Translate(new Vector3(0, p, 0)),
                    color = c,
                };
                
                tilemap.SetTile(tileChangeData, true);
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                StartCoroutine(TilemapAnimation.DropTile(
                    tilemap, 
                    new Vector3Int(x + xMin, y + yMin, 0),
                    fallingCurve,
                    1,
                    alphaCurve
                ));
                    
            }
            yield return new WaitForSeconds(0.05f);
        }

        yield return null;
    }

    private void OnGUI()
    {
        Debug.Log(tilemap.size);
        if (GUILayout.Button("FALLING"))
        {
            StartCoroutine(CoFallTiles());
        }
    }
}
