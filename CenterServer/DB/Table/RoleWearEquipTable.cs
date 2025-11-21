using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


[SugarTable("role_wear_euqip", tableDescription: "角色穿戴的装备信息表")]
internal class RoleWearEquipTable
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]//数据库是自增才配自增 IsPrimaryKey:表示是否是主键，IsIdentity:表示是否自增长
    public int Id { get; set; }

    //状态
    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    public byte State { get; set; }


    //角色id
    public int RoleId { get; set; }


    //穿戴的装备信息数据。物品id,物品类型
    //1001,1|1003,5|1006,9
    public string WearEquip { get; set; }


    //创建时间
    public DateTime CreateDate { get; set; }

    //更新时间
    public DateTime UpdateDate { get; set; }

}
