using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Eshikivo.Tilemaps
{
    /// <summary>
    /// Tilemap Animation 코드
    /// </summary>
    public static class TilemapAnimation
    {
        public static IEnumerator DropTile(
            Tilemap tilemap, 
            Vector3Int coordinate,
            AnimationCurve offsetCurve, 
            float offsetMultiplier, 
            AnimationCurve alphaCurve
        )
        {
            float time = 0;
            var tile = tilemap.GetTile(coordinate);
            var initialPosition = tilemap.GetTransformMatrix(coordinate).GetPosition();
            var initialColor = tilemap.GetColor(coordinate);
            initialColor.a = alphaCurve.Evaluate(0);

            var lastOffsetCurveTime = offsetCurve.keys.Last().time;
            var lastAlphaCurveTime = alphaCurve.keys.Last().time;
            
            var lastAnimationCurveTime = Mathf.Max(lastOffsetCurveTime, lastAlphaCurveTime);

            void SetTileChangeData(float _y, float _alpha)
            {
                initialColor.a = _alpha;
                TileChangeData tileChangeData = new TileChangeData()
                {
                    position = coordinate,
                    tile = tile,
                    transform = Matrix4x4.Translate(
                        new Vector3(0, _y * offsetMultiplier, 0)
                    ),
                    color = initialColor,
                };
                
                tilemap.SetTile(tileChangeData, true);
            }
            
            while (time <= lastAnimationCurveTime)
            {
                time += Time.deltaTime;
                
                SetTileChangeData(offsetCurve.Evaluate(time) * offsetMultiplier, alphaCurve.Evaluate(time));
                
                yield return null;
            }
        }
    }
}