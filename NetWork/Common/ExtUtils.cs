using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 扩展工具类
/// </summary>
public static class ExtUtils
{

    /// <summary>
    /// 把string类型的位置信息，转换为Vector3
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    public static Vector3 ToVector3(this string pos)
    {
        if (string.IsNullOrEmpty(pos)) { return Vector3.Zero; }

        Vector3 v = new Vector3();

        string[] posArr = pos.Split('_');
        if (posArr.Length >= 3)
        {
            float.TryParse(posArr[0], out v.X);
            float.TryParse(posArr[1], out v.Y);
            float.TryParse(posArr[2], out v.Z);
        }
        return v;
    }



}
