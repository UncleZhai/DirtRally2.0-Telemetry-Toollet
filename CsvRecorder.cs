using System;
using System.Collections.Generic;
using System.IO;
using DiRT2TelemetryWinForm;

// 新增独立 CSV 记录类
public static class CsvRecorder
{
    private static StreamWriter _writer;
    private static bool _isRecording;
    private static string _filePath;

    // 开始录制（自动创建文件+写表头）
    public static void Start()
    {
        if (_isRecording) return;

        try
        {
            string time = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            _filePath = Path.Combine(folder, $"DiRT2_Telemetry_{time}.csv");

            // 创建文件
            _writer = new StreamWriter(_filePath);

            // 写入表头（自动读取 DiRT2Data 所有字段名）
            WriteHeader();

            _isRecording = true;
        }
        catch { }
    }

    // 写入一行完整数据
    public static void Write(DiRT2Data data)
    {
        if (!_isRecording) return;

        try
        {
            var values = new List<string>
            {
                data.total_time.ToString(),
                data.lap_time.ToString(),
                data.lap_distance.ToString(),
                data.total_distance.ToString(),
                data.position_x.ToString(),
                data.position_y.ToString(),
                data.position_z.ToString(),
                data.speed.ToString(),
                data.velocity_x.ToString(),
                data.velocity_y.ToString(),
                data.velocity_z.ToString(),
                data.left_dir_x.ToString(),
                data.left_dir_y.ToString(),
                data.left_dir_z.ToString(),
                data.forward_dir_x.ToString(),
                data.forward_dir_y.ToString(),
                data.forward_dir_z.ToString(),
                data.suspension_position_bl.ToString(),
                data.suspension_position_br.ToString(),
                data.suspension_position_fl.ToString(),
                data.suspension_position_fr.ToString(),
                data.suspension_velocity_bl.ToString(),
                data.suspension_velocity_br.ToString(),
                data.suspension_velocity_fl.ToString(),
                data.suspension_velocity_fr.ToString(),
                data.wheel_patch_speed_bl.ToString(),
                data.wheel_patch_speed_br.ToString(),
                data.wheel_patch_speed_fl.ToString(),
                data.wheel_patch_speed_fr.ToString(),
                data.throttle_input.ToString(),
                data.steering_input.ToString(),
                data.brake_input.ToString(),
                data.clutch_input.ToString(),
                data.gear.ToString(),
                data.gforce_lateral.ToString(),
                data.gforce_longitudinal.ToString(),
                data.lap.ToString(),
                data.engine_rate.ToString(),
                data.native_sli_support.ToString(),
                data.race_position.ToString(),
                data.kers_level.ToString(),
                data.kers_level_max.ToString(),
                data.drs.ToString(),
                data.traction_control.ToString(),
                data.abs.ToString(),
                data.fuel_in_tank.ToString(),
                data.fuel_capacity.ToString(),
                data.in_pits.ToString(),
                data.race_sector.ToString(),
                data.sector_time_1.ToString(),
                data.sector_time_2.ToString(),
                data.brake_temp_bl.ToString(),
                data.brake_temp_br.ToString(),
                data.brake_temp_fl.ToString(),
                data.brake_temp_fr.ToString(),
                data.tyre_pressure_bl.ToString(),
                data.tyre_pressure_br.ToString(),
                data.tyre_pressure_fl.ToString(),
                data.tyre_pressure_fr.ToString(),
                data.laps_completed.ToString(),
                data.total_laps.ToString(),
                data.track_length.ToString(),
                data.last_lap_time.ToString(),
                data.max_rpm.ToString()
            };

            _writer.WriteLine(string.Join(",", values));
            _writer.Flush(); // 实时写入，不缓存
        }
        catch { }
    }

    // 停止并关闭文件
    public static void Stop()
    {
        if (!_isRecording) return;

        try
        {
            _writer.Flush();
            _writer.Close();
            _writer.Dispose();
        }
        catch { }

        _isRecording = false;
    }

    // 自动写表头
    private static void WriteHeader()
    {
        var headers = new List<string>
        {
            "total_time",
            "lap_time",
            "lap_distance",
            "total_distance",
            "position_x",
            "position_y",
            "position_z",
            "speed",
            "velocity_x",
            "velocity_y",
            "velocity_z",
            "left_dir_x",
            "left_dir_y",
            "left_dir_z",
            "forward_dir_x",
            "forward_dir_y",
            "forward_dir_z",
            "suspension_position_bl",
            "suspension_position_br",
            "suspension_position_fl",
            "suspension_position_fr",
            "suspension_velocity_bl",
            "suspension_velocity_br",
            "suspension_velocity_fl",
            "suspension_velocity_fr",
            "wheel_patch_speed_bl",
            "wheel_patch_speed_br",
            "wheel_patch_speed_fl",
            "wheel_patch_speed_fr",
            "throttle_input",
            "steering_input",
            "brake_input",
            "clutch_input",
            "gear",
            "gforce_lateral",
            "gforce_longitudinal",
            "lap",
            "engine_rate",
            "native_sli_support",
            "race_position",
            "kers_level",
            "kers_level_max",
            "drs",
            "traction_control",
            "abs",
            "fuel_in_tank",
            "fuel_capacity",
            "in_pits",
            "race_sector",
            "sector_time_1",
            "sector_time_2",
            "brake_temp_bl",
            "brake_temp_br",
            "brake_temp_fl",
            "brake_temp_fr",
            "tyre_pressure_bl",
            "tyre_pressure_br",
            "tyre_pressure_fl",
            "tyre_pressure_fr",
            "laps_completed",
            "total_laps",
            "track_length",
            "last_lap_time",
            "max_rpm"
        };

        _writer.WriteLine(string.Join(",", headers));
    }
}
