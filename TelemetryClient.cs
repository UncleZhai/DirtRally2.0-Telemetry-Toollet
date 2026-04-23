using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class TelemetryClient
{
    public event Action<byte[]> DataReceived;
    private UdpClient _udp;
    private Thread _thread;
    private bool _isRunning;

    public void Start(int port)
    {
        if (_isRunning) return;
        _isRunning = true;
        _udp = new UdpClient(port);
        _thread = new Thread(Listen) { IsBackground = true };
        _thread.Start();
    }

    public void Stop()
    {
        _isRunning = false;
        _udp?.Close();
        _thread?.Join();
    }

    private void Listen()
    {
        IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);
        while (_isRunning)
        {
            try
            {
                byte[] buf = _udp.Receive(ref ep);
                DataReceived?.Invoke(buf);
            }
            catch { break; }
        }
    }
}
