using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using 小满的网址管理器.Models;

namespace 小满的网址管理器.Utils
{
    /// <summary>
    /// 浏览器检测工具类
    /// </summary>
    public static class BrowserDetector
    {
        /// <summary>
        /// 检测系统已安装的浏览器
        /// </summary>
        public static List<Browser> DetectInstalledBrowsers()
        {
            var browsers = new List<Browser>();

            // 检测 Microsoft Edge
            var edgePath = DetectEdge();
            if (!string.IsNullOrEmpty(edgePath))
            {
                browsers.Add(new Browser
                {
                    Name = "Microsoft Edge",
                    ExecutablePath = edgePath,
                    IsSystemDetected = true
                });
            }

            // 检测 Google Chrome
            var chromePath = DetectChrome();
            if (!string.IsNullOrEmpty(chromePath))
            {
                browsers.Add(new Browser
                {
                    Name = "Google Chrome",
                    ExecutablePath = chromePath,
                    IsSystemDetected = true
                });
            }

            // 检测 Firefox
            var firefoxPath = DetectFirefox();
            if (!string.IsNullOrEmpty(firefoxPath))
            {
                browsers.Add(new Browser
                {
                    Name = "Mozilla Firefox",
                    ExecutablePath = firefoxPath,
                    IsSystemDetected = true
                });
            }

            // 检测 Internet Explorer
            var iePath = DetectInternetExplorer();
            if (!string.IsNullOrEmpty(iePath))
            {
                browsers.Add(new Browser
                {
                    Name = "Internet Explorer",
                    ExecutablePath = iePath,
                    IsSystemDetected = true
                });
            }

            return browsers;
        }

        /// <summary>
        /// 检测 Microsoft Edge
        /// </summary>
        private static string DetectEdge()
        {
            try
            {
                // Edge (Chromium版本)
                string edgePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Microsoft", "Edge", "Application", "msedge.exe");

                if (File.Exists(edgePath))
                    return edgePath;

                // Edge (64位版本)
                edgePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Microsoft", "Edge", "Application", "msedge.exe");

                if (File.Exists(edgePath))
                    return edgePath;

                // 从注册表查找
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\msedge.exe"))
                {
                    if (key != null)
                    {
                        var value = key.GetValue("");
                        var path = value != null ? value.ToString() : null;
                        if (!string.IsNullOrEmpty(path) && File.Exists(path))
                            return path;
                    }
                }
            }
            catch (Exception)
            {
                // 忽略异常，继续检测其他浏览器
            }

            return null;
        }

        /// <summary>
        /// 检测 Google Chrome
        /// </summary>
        private static string DetectChrome()
        {
            try
            {
                // 32位版本
                string chromePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Google", "Chrome", "Application", "chrome.exe");

                if (File.Exists(chromePath))
                    return chromePath;

                // 64位版本
                chromePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Google", "Chrome", "Application", "chrome.exe");

                if (File.Exists(chromePath))
                    return chromePath;

                // 从注册表查找
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe"))
                {
                    if (key != null)
                    {
                        var value = key.GetValue("");
                        var path = value != null ? value.ToString() : null;
                        if (!string.IsNullOrEmpty(path) && File.Exists(path))
                            return path;
                    }
                }

                // 用户安装版本
                chromePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Google", "Chrome", "Application", "chrome.exe");

                if (File.Exists(chromePath))
                    return chromePath;
            }
            catch (Exception)
            {
                // 忽略异常，继续检测其他浏览器
            }

            return null;
        }

        /// <summary>
        /// 检测 Mozilla Firefox
        /// </summary>
        private static string DetectFirefox()
        {
            try
            {
                // 32位版本
                string firefoxPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Mozilla Firefox", "firefox.exe");

                if (File.Exists(firefoxPath))
                    return firefoxPath;

                // 64位版本
                firefoxPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Mozilla Firefox", "firefox.exe");

                if (File.Exists(firefoxPath))
                    return firefoxPath;

                // 从注册表查找
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\firefox.exe"))
                {
                    if (key != null)
                    {
                        var value = key.GetValue("");
                        var path = value != null ? value.ToString() : null;
                        if (!string.IsNullOrEmpty(path) && File.Exists(path))
                            return path;
                    }
                }
            }
            catch (Exception)
            {
                // 忽略异常，继续检测其他浏览器
            }

            return null;
        }

        /// <summary>
        /// 检测 Internet Explorer
        /// </summary>
        private static string DetectInternetExplorer()
        {
            try
            {
                string iePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Internet Explorer", "iexplore.exe");

                if (File.Exists(iePath))
                    return iePath;

                // 32位系统
                iePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Internet Explorer", "iexplore.exe");

                if (File.Exists(iePath))
                    return iePath;
            }
            catch (Exception)
            {
                // 忽略异常
            }

            return null;
        }
    }
}