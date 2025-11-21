using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


[SugarTable("role_knapsack", tableDescription: "角色背包表")]
internal class RoleKnapsackTable
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]//数据库是自增才配自增 IsPrimaryKey:表示是否是主键，IsIdentity:表示是否自增长
    public int Id { get; set; }

    //状态
    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    public byte State { get; set; }

    //角色id
    public int RoleId { get; set; }

    //背包数据 ItemId,Count, 
    //1001,1|1022,5|1003,10|0,0
    [SugarColumn(Length = 1200)]
    public string Knapsack { get; set; }

    //创建时间
    public DateTime CreateDate { get; set; }

    //更新时间
    public DateTime UpdateDate { get; set; }



}
