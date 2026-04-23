using System.Runtime.InteropServices;

namespace DiRT2TelemetryWinForm
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DiRT2Data
    {
        // 每个 float 占 4 字节
        public float total_time;            // 偏移 0      总时间
        public float lap_time;              // 偏移 4      单圈时间
        public float lap_distance;          // 偏移 8      单圈距离
        public float total_distance;        // 偏移 12     总距离
        public float position_x;            // 偏移 16     坐标X
        public float position_y;            // 偏移 20     坐标Y
        public float position_z;            // 偏移 24     坐标Z
        public float speed;                 // 偏移 28     速度 m/s
        public float velocity_x;            // 偏移 32     速度X
        public float velocity_y;            // 偏移 36     速度Y
        public float velocity_z;            // 偏移 40     速度Z
        public float left_dir_x;            // 偏移 44     左方向X
        public float left_dir_y;            // 偏移 48     左方向Y
        public float left_dir_z;            // 偏移 52     左方向Z
        public float forward_dir_x;         // 偏移 56     前方向X
        public float forward_dir_y;         // 偏移 60     前方向Y
        public float forward_dir_z;         // 偏移 64     前方向Z
        public float suspension_position_bl;// 偏移 68     悬架后左
        public float suspension_position_br;// 偏移 72     悬架后右
        public float suspension_position_fl;// 偏移 76     悬架前左
        public float suspension_position_fr;// 偏移 80     悬架前右
        public float suspension_velocity_bl;// 偏移 84     悬架速度后左
        public float suspension_velocity_br;// 偏移 88     悬架速度后右
        public float suspension_velocity_fl;// 偏移 92     悬架速度前左
        public float suspension_velocity_fr;// 偏移 96     悬架速度前右
        public float wheel_patch_speed_bl;  // 偏移 100    轮速后左
        public float wheel_patch_speed_br;  // 偏移 104    轮速后右
        public float wheel_patch_speed_fl;  // 偏移 108    轮速前左
        public float wheel_patch_speed_fr;  // 偏移 112    轮速前右
        public float throttle_input;        // 偏移 116    油门
        public float steering_input;        // 偏移 120    转向
        public float brake_input;           // 偏移 124    刹车
        public float clutch_input;          // 偏移 128    离合
        public float gear;                  // 偏移 132    档位
        public float gforce_lateral;        // 偏移 136    横向G力
        public float gforce_longitudinal;   // 偏移 140    纵向G力
        public float lap;                   // 偏移 144    圈数
        public float engine_rate;           // 偏移 148    转速 RPM/10
        public float native_sli_support;    // 偏移 152    固定1
        public float race_position;         // 偏移 156    比赛排名
        public float kers_level;            // 偏移 160    闲置
        public float kers_level_max;        // 偏移 164    闲置
        public float drs;                   // 偏移 168    闲置
        public float traction_control;      // 偏移 172    牵引力控制
        public float abs;                   // 偏移 176    防抱死
        public float fuel_in_tank;          // 偏移 180    燃油
        public float fuel_capacity;         // 偏移 184    燃油容量
        public float in_pits;               // 偏移 188    是否在维修区
        public float race_sector;           // 偏移 192    赛段
        public float sector_time_1;         // 偏移 196    赛段时间1
        public float sector_time_2;         // 偏移 200    赛段时间2
        public float brake_temp_bl;         // 偏移 204    刹车温度后左
        public float brake_temp_br;         // 偏移 208    刹车温度后右
        public float brake_temp_fl;         // 偏移 212    刹车温度前左
        public float brake_temp_fr;         // 偏移 216    刹车温度前右
        public float tyre_pressure_bl;      // 偏移 220    胎压后左
        public float tyre_pressure_br;      // 偏移 224    胎压后右
        public float tyre_pressure_fl;      // 偏移 228    胎压前左
        public float tyre_pressure_fr;      // 偏移 232    胎压前右
        public float laps_completed;        // 偏移 236    已完成圈数
        public float total_laps;            // 偏移 240    总圈数
        public float track_length;          // 偏移 244    赛道长度
        public float last_lap_time;         // 偏移 248    最后一圈时间
        public float max_rpm;               // 偏移 252    最大转速 
    }

    public static class DiRT2Parser
    {
        public static DiRT2Data Parse(byte[] data)
        {
            GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                return Marshal.PtrToStructure<DiRT2Data>(handle.AddrOfPinnedObject());
            }
            finally
            {
                handle.Free();
            }
        }
    }
}
