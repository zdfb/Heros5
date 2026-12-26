using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;
class Launcher {
    static string FindGame(string root) {
        foreach(string folder in new[]{"bin","bina1",""})
            foreach(string name in new[]{"H5_Game.exe","H5_GameA1.exe","H5.exe"}) {
                string path=Path.Combine(root,folder,name);
                if(File.Exists(path)) return path;
            }
        return null;
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [STAThread] static int Main(string[] args) {
        bool check=args.Length>0 && args[0]=="--check";
        try {
            SetProcessDPIAware();
            string self=Application.ExecutablePath;
            string root=args.Length>0 && !check ? args[0] : Path.GetDirectoryName(self);
            string game=null;
            if(new FileInfo(self).Length>1048576) {
                root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Heroes5-CN","TotE-3.0-"+new FileInfo(self).Length.ToString());
                if(!Directory.Exists(root)){
                    string stage=root+"-"+Guid.NewGuid().ToString("N");
                    ZipFile.ExtractToDirectory(self,stage);
                    if(FindGame(stage)==null) throw new InvalidDataException("未找到游戏程序");
                    string cfg=Path.Combine(stage,"profiles","default_profile","user_a2.cfg");
                    if(File.Exists(cfg)){
                        var enc=System.Text.Encoding.GetEncoding(28591);
                        var screen=Screen.PrimaryScreen.Bounds;
                        string size=screen.Width+"x"+screen.Height;
                        File.WriteAllText(cfg,File.ReadAllText(cfg,enc).Replace("gfx_resolution = 1024x768","gfx_resolution = "+size),enc);
                    }
                    Directory.Move(stage,root);
                }
                game=FindGame(root);
            }
            else game=FindGame(root);
            if(game==null && !check) using(var pick=new FolderBrowserDialog()){
                pick.Description="请选择英雄无敌五的安装目录或 bin 文件夹";
                if(pick.ShowDialog()!=DialogResult.OK) return 2;
                game=FindGame(pick.SelectedPath);
            }
            if(game==null) throw new FileNotFoundException("未找到五代主程序，请检查游戏目录。");
            if(!check) Process.Start(new ProcessStartInfo(game){WorkingDirectory=Path.GetDirectoryName(game),UseShellExecute=true});
            return 0;
        } catch(Exception e) {
            if(!check) MessageBox.Show(e.Message,"Heroes V");
            return 1;
        }
    }
}


