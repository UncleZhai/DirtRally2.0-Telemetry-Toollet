using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DiRT2TelemetryWinForm
{
    public partial class Form3 : Form
    {
        private readonly TelemetryClient _telClient = new TelemetryClient();
        private Dictionary<GroupBox, KeyValuePair<float, Color>> _groupBoxProgress;
        private bool _rpmFlashFlag;
        private Timer _rpmFlashTimer;

        public Form3()
        {
            InitializeComponent();
            _groupBoxProgress = new Dictionary<GroupBox, KeyValuePair<float, Color>>();

            _rpmFlashTimer = new Timer();
            _rpmFlashTimer.Interval = 60;
            _rpmFlashTimer.Tick += (s, e) => { _rpmFlashFlag = !_rpmFlashFlag; };
            _rpmFlashTimer.Start();

            this.Opacity = 0.85;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(0, 0);
            this.Width = Screen.PrimaryScreen.Bounds.Width;

            foreach (Control c in this.Controls)
            {
                GroupBox gb = c as GroupBox;
                if (gb != null)
                {
                    _groupBoxProgress.Add(gb, new KeyValuePair<float, Color>(0, Color.Gray));
                    gb.Paint += GroupBox_Paint;
                    gb.DoubleBuffered(true);
                }
            }
        }

        private void GroupBox_Paint(object sender, PaintEventArgs e)
        {
            GroupBox gb = sender as GroupBox;
            if (gb == null || !_groupBoxProgress.ContainsKey(gb))
                return;

            var data = _groupBoxProgress[gb];
            float percent = data.Key;
            Color fillColor = data.Value;

            int titleHeight = 20;
            int padding = 2;
            int fillHeight = gb.Height - titleHeight - padding * 2;

            Rectangle fillRect = new Rectangle(
                padding,
                titleHeight + padding,
                (int)(gb.ClientSize.Width * percent),
                fillHeight
            );

            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                e.Graphics.FillRectangle(brush, fillRect);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _telClient.DataReceived += OnTelemetryData;
            _telClient.Start(20777);

            // 记录所有数据到csv文件中
            //CsvRecorder.Start();
        }

        private void OnTelemetryData(byte[] data)
        {
            DiRT2Data d = DiRT2Parser.Parse(data);
            Invoke(new Action(() => ShowData(d)));
        }

        private void ShowData(DiRT2Data d)
        {
            // 车速
            float speedKmh = d.speed * 3.6f;
            lblSpeed.Text = $"{speedKmh:F0} km/h";
            Color cSpeed = GetSmoothSpeedColor(speedKmh);
            float pSpeed = Math.Min(speedKmh / 200f, 1f);
            UpdateGroupBoxProgress(grpSpeed, pSpeed, cSpeed);

            // 引擎转速
            float currentEngineRate = d.engine_rate;
            float maxEngineRate = d.max_rpm;

            float rpmPercent = 0;
            if (maxEngineRate > 0)
                rpmPercent = currentEngineRate / maxEngineRate;

            lblRpm.Text = $"{currentEngineRate * 10:F0} rpm";
            Color cRpm = GetSmoothRPMColor(rpmPercent);
            UpdateGroupBoxProgress(grpRpm, rpmPercent, cRpm);

            // 档位
            float gearVal = d.gear;
            lblGear.Text = GetGearText(gearVal);
            float pGear = 0;
            if (gearVal == 0)
                pGear = 0;
            else if (gearVal == -1)
                pGear = 1f;
            else
                pGear = Math.Min(gearVal / 6f, 1f);
            UpdateGroupBoxProgress(grpGear, pGear, Color.Gray);

            // 油门
            float throttle = d.throttle_input;
            lblThrottle.Text = $"{throttle:P0}";
            UpdateGroupBoxProgress(grpThrottle, throttle, Color.Gray);

            // 刹车
            float brake = d.brake_input;
            lblBrake.Text = $"{brake:P0}";
            Color cBrake = GetSmoothBrakeColor(brake);
            UpdateGroupBoxProgress(grpBrake, brake, cBrake);

            // 离合
            float clutch = d.clutch_input;
            lblClutch.Text = $"{clutch:P0}";
            UpdateGroupBoxProgress(grpClutch, clutch, Color.Gray);

            // 转向
            float steer = d.steering_input;
            lblSteer.Text = $"{steer * 100:F0}°";
            float pSteer = (steer + 1) / 2f;
            UpdateGroupBoxProgress(grpSteer, pSteer, Color.Gray);

            // 比赛进度条
            float totalDistance = d.total_distance;
            float trackLength = d.track_length;

            float lapProgress = 0;
            if (trackLength > 0)
            {
                lapProgress = totalDistance / trackLength;
            }

            // 记录数据
            //CsvRecorder.Write(d);
        }

        //==================== 速度颜色 ====================
        private Color GetSmoothSpeedColor(float kmh)
        {
            if (kmh <= 10) return Color.Red;
            if (kmh <= 20) return Color.OrangeRed;
            if (kmh <= 30) return Color.DarkOrange;
            if (kmh <= 40) return Color.Orange;
            if (kmh <= 50) return Color.Gold;
            if (kmh <= 60) return Color.Yellow;
            if (kmh <= 70) return Color.LightYellow;
            if (kmh <= 80) return Color.LimeGreen;
            if (kmh <= 90) return Color.Green;
            if (kmh <= 100) return Color.SeaGreen;
            if (kmh <= 110) return Color.MediumSeaGreen;
            if (kmh <= 120) return Color.ForestGreen;
            if (kmh <= 130) return Color.DarkGreen;
            if (kmh <= 140) return Color.DarkGreen;
            if (kmh <= 150) return Color.DarkGreen;
            if (kmh <= 160) return Color.DarkGreen;
            if (kmh <= 170) return Color.DarkGreen;
            if (kmh <= 180) return Color.DarkGreen;
            if (kmh <= 190) return Color.DarkGreen;
            return Color.DarkGreen;
        }

        //==================== 引擎颜色 + 闪烁 ====================
        private Color GetSmoothRPMColor(float percent)
        {
            if (percent >= 0.99f)
                return _rpmFlashFlag ? Color.Red : Color.Black;

            if (percent < 0.70) return Color.LimeGreen;
            if (percent < 0.75) return Color.LightGreen;
            if (percent < 0.80) return Color.YellowGreen;
            if (percent < 0.85) return Color.Gold;
            if (percent < 0.90) return Color.Orange;
            if (percent < 0.95) return Color.OrangeRed;
            return Color.Red;
        }

        //==================== 刹车颜色 ====================
        private Color GetSmoothBrakeColor(float brake01)
        {
            float p = brake01 * 100;
            if (p < 10) return Color.DarkGreen;
            if (p < 20) return Color.Green;
            if (p < 30) return Color.LimeGreen;
            if (p < 40) return Color.YellowGreen;
            if (p < 50) return Color.Gold;
            if (p < 60) return Color.Orange;
            if (p < 70) return Color.DarkOrange;
            if (p < 80) return Color.OrangeRed;
            if (p < 90) return Color.Red;
            return Color.DarkRed;
        }

        //==================== 档位显示 ====================
        private string GetGearText(float gear)
        {
            if (gear == -1) return "R";
            if (gear == 0) return "N";
            if (gear == 10) return "P";
            return gear.ToString("0");
        }

        //==================== 进度更新 ====================
        private void UpdateGroupBoxProgress(GroupBox groupBox, float percent, Color color)
        {
            if (groupBox == null || !_groupBoxProgress.ContainsKey(groupBox))
                return;

            percent = (float)Math.Min(Math.Max(percent, 0f), 1f);
            _groupBoxProgress[groupBox] = new KeyValuePair<float, Color>(percent, color);
            groupBox.Invalidate();
        }

        // ===================== 退出按钮（修复崩溃） =====================
        private void btnExit_Click(object sender, EventArgs e)
        {
            _rpmFlashTimer.Stop();
            _rpmFlashTimer.Dispose();
            _telClient.Stop();

            //停止记录数据
            //CsvRecorder.Stop();

            Close();
        }
    }

    public static class ControlExtensions
    {
        public static void DoubleBuffered(this Control control, bool enable)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop.SetValue(control, enable, null);
        }
    }
}
