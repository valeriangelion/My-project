using UnityEngine;

public class OneWayPlatform : MonoBehaviour
{
    public string OneWayPlatformLayerName = "OneWayPlatfrom";
    public string playerLayerName = "Player";




    private void Update()
    {
        if(Input.GetAxis("Vertical") < 0)
        {
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer(playerLayerName), LayerMask.NameToLayer(OneWayPlatformLayerName), true);

        }
        else
        {
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer(playerLayerName), LayerMask.NameToLayer(OneWayPlatformLayerName), false);
        }

    }
}
