using MPLATFORMLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Tests.Helpers
{
    public class PlaylistLike
    {
        public void RenderToNDI()
        {
            MFileClass mFileClass = new MFileClass();
            string pathToFile = @"C:\Users\makho\Desktop\Movies\Wednesday_Season_1\Wednesday.S01E03.avi";
            mFileClass.FileNameSet(pathToFile, "");
            Thread.Sleep(2000);
            mFileClass.FilePlayStart();

            MRendererClass pRender = new MRendererClass();
            int devices = 0;

            pRender.DeviceGetCount(0, "renderer", out devices);

            List<string> renderersList = new List<string>();
            for (int i = 0; i < devices; i++)
            {
                string strName;
                string strXML;
                pRender.DeviceGetByIndex(0, "renderer", i, out strName, out strXML);
                renderersList.Add(strName);
            }

            int indexNDIDevice = 0;

            for (int i = 0; i < renderersList.Count; i++)
            {
                if (renderersList[i].Contains("NDI"))
                {
                    indexNDIDevice = i;
                }
            }

            // set output line 
            int nCount = 0;
            try
            {
                pRender.DeviceGetCount(0, "renderer::line-out", out nCount);

            }
            catch { }

            List<string> myLinesList = new List<string>();
            if (nCount > 0)
            {
                for (int i = 0;i < nCount;i++) 
                {
                    string strName;
                    string strDesc;
                    pRender.DeviceGetByIndex(0, "renderer::line-out", i, out strName, out strDesc);
                    myLinesList.Add(strName);
                    Console.WriteLine(myLinesList);
                }
            }
            pRender.DeviceSet("renderer", renderersList[indexNDIDevice], "");

            (pRender as IMObject).ObjectStart(mFileClass);
        }
        
    }
}
