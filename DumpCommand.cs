using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ImgDumper;

public class DumpCommand : ModCommand
{
    
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (Directory.Exists("Items"))
        {
            Directory.Delete("Items", true);
        }
        Directory.CreateDirectory("Items");

        var backTexture = TextureAssets.InventoryBack.Value;
        Color[] backTextureData = new Color[backTexture.Width * backTexture.Height];
        backTexture.GetData(backTextureData);
        for (int i = 0; i < backTextureData.Length; i++)
        {
            backTextureData[i] = new Color(0,0,1);
        }
        backTexture.SetData(backTextureData);
        
        for (int i = 0; i < Terraria.ID.ItemID.Count;i++)
        {
            using var stream  = File.Open($"Items/Item_{i}.png", FileMode.Create);
            var result = TextureResizer.RenderTexture(i);
            Color[] data = new Color[result.Width * result.Height];
            result.GetData(data);
            for (int k = 0; k < data.Length; k++)
            {
                if (data[k].R == 0 && data[k].G == 0 && data[k].B == 1)
                {
                    data[k] = Color.Transparent;
                }
                
            }
            result.SetData(data);
            result.SaveAsPng(stream,52,52);
        }

    }

    public override string Command => "dump";

    public override CommandType Type => CommandType.Console;
}