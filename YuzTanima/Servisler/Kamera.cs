using System;
using OpenCvSharp;

namespace YuzTanima.Servisler
{
    public class Kamera : IDisposable
    {
        private VideoCapture yakalayici;

        public bool Acik => yakalayici != null && yakalayici.IsOpened();

        public bool Ac(int kameraNo)
        {
            Kapat();

            yakalayici = new VideoCapture(kameraNo, VideoCaptureAPIs.DSHOW);
            if (!yakalayici.IsOpened())
            {
                yakalayici.Dispose();
                yakalayici = new VideoCapture(kameraNo);
            }

            if (!yakalayici.IsOpened())
            {
                Kapat();
                return false;
            }

            yakalayici.Set(VideoCaptureProperties.FrameWidth, 640);
            yakalayici.Set(VideoCaptureProperties.FrameHeight, 480);
            return true;
        }

        public bool KareAl(Mat kare)
        {
            if (!Acik)
            {
                return false;
            }
            return yakalayici.Read(kare) && !kare.Empty();
        }

        public void Kapat()
        {
            if (yakalayici != null)
            {
                yakalayici.Release();
                yakalayici.Dispose();
                yakalayici = null;
            }
        }

        public void Dispose()
        {
            Kapat();
        }
    }
}
