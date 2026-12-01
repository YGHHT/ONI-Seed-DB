using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace OniSeedInstaller
{
    static class Program
    {
        const string BatB64 =
@"QGVjaG8gb2ZmDQpzZXRsb2NhbCBFbmFibGVFeHRlbnNpb25zDQpjaGNwIDY1MDAxID5udWwNCnRpdGxlIE9OSSDnp43lrZDlupPlkK/liqjlmagNCg0KcmVtID09PT0g5pWw5o2u5rqQ6YWN572u77yI5pS56L+Z6YeM5Y2z5Y+v5o2i5bqT77yJID09PT0NCnNldCAiUkVQTz1ZR0hIVC9PTkktU2VlZC1EQiINCnNldCAiQlJBTkNIPW1haW4iDQoNCnNldCAiQ0ZHX0RJUj0lQVBQREFUQSVcT05JVHJhaW5lciINCnNldCAiQ0ZHPSVDRkdfRElSJVxzZXR0aW5ncy5pbmkiDQpzZXQgIkVYRT0lfmRwME9OSS1UcmFpbmVyLmV4ZSINCg0KaWYgL0kgIiV+MSI9PSItLXdyaXRlLWNvbmZpZyIgZ290byA6Y2xpX3dyaXRlDQppZiAvSSAiJX4xIj09Ii0tY2hlY2siIGdvdG8gOmNsaV9jaGVjaw0KaWYgbm90ICIlfjEiPT0iIiBzZXQgIkVYRT0lfjEiDQoNCjptZW51DQpjbHMNCmVjaG8gPT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT0NCmVjaG8gICAgT05JIOenjeWtkOW6k+WQr+WKqOWZqO+8iOacgOeugOeJiO+8iQ0KZWNobyAgICDmlbDmja7mupA6ICVSRVBPJSAgWyVCUkFOQ0glXQ0KZWNobyA9PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PT09PQ0KZWNobyAgICBbMV0g5YaZ5YWl5pWw5o2u5rqQ5bm25ZCv5YqoIE9OSS1UcmFpbmVyDQplY2hvICAgIFsyXSDlj6rlhpnlhaXmlbDmja7mupDphY3nva4NCmVjaG8gICAgWzNdIOajgOafpeaVsOaNrua6kOi/numAmuaApw0KZWNobyAgICBbNF0g5omT5byA56eN5a2Q57yT5a2Y55uu5b2VDQplY2hvICAgIFs1XSDmiZPlvIDmlbDmja7mupDku5PlupPpobXpnaINCmVjaG8gICAgWzBdIOmAgOWHug0KZWNoby4NCmNob2ljZSAvYyAxMjM0NTAgL24gL20gIuivt+mAieaLqTogIg0KaWYgZXJyb3JsZXZlbCA2IGdvdG8gOmVvZg0KaWYgZXJyb3JsZXZlbCA1IGdvdG8gOm9wZW5yZXBvDQppZiBlcnJvcmxldmVsIDQgZ290byA6b3BlbmNhY2hlDQppZiBlcnJvcmxldmVsIDMgZ290byA6dGVzdG5ldA0KaWYgZXJyb3JsZXZlbCAyIGdvdG8gOndyaXRlb25seQ0KaWYgZXJyb3JsZXZlbCAxIGdvdG8gOmxhdW5jaA0KZ290byA6bWVudQ0KDQo6d3JpdGVjZmcNCmlmIG5vdCBleGlzdCAiJUNGR19ESVIlIiBta2RpciAiJUNGR19ESVIlIiA+bnVsIDI+bnVsDQppZiBleGlzdCAiJUNGRyUiICgNCiAgY29weSAvWSAiJUNGRyUiICIlQ0ZHJS5iYWsiID5udWwgMj5udWwNCiAgPiIlQ0ZHJS50bXAiIGZpbmRzdHIgL1YgL0IgL0kgIlNlZWREYlJlcG89IFNlZWREYkJyYW5jaD0gU2VlZERiQXV0b1B1bGw9IiAiJUNGRyUiDQogIG1vdmUgL1kgIiVDRkclLnRtcCIgIiVDRkclIiA+bnVsIDI+bnVsDQopDQo+PiIlQ0ZHJSIgZWNobyBTZWVkRGJSZXBvPSVSRVBPJQ0KPj4iJUNGRyUiIGVjaG8gU2VlZERiQnJhbmNoPSVCUkFOQ0glDQo+PiIlQ0ZHJSIgZWNobyBTZWVkRGJBdXRvUHVsbD0xDQpleGl0IC9iIDANCg0KOmNoZWNrbmV0DQpwb3dlcnNoZWxsIC1Ob1Byb2ZpbGUgLUV4ZWN1dGlvblBvbGljeSBCeXBhc3MgLUNvbW1hbmQgIltOZXQuU2VydmljZVBvaW50TWFuYWdlcl06OlNlY3VyaXR5UHJvdG9jb2w9W05ldC5TZWN1cml0eVByb3RvY29sVHlwZV06OlRsczEyOyAkdXJscz1AKCdodHRwczovL3Jhdy5naXRodWJ1c2VyY29udGVudC5jb20vJVJFUE8lLyVCUkFOQ0glL21hbmlmZXN0Lmpzb24nLCdodHRwczovL2Nkbi5qc2RlbGl2ci5uZXQvZ2gvJVJFUE8lQCVCUkFOQ0glL21hbmlmZXN0Lmpzb24nKTsgZm9yZWFjaCgkdSBpbiAkdXJscyl7IHRyeSB7ICRyPUludm9rZS1XZWJSZXF1ZXN0IC1Vc2VCYXNpY1BhcnNpbmcgLVRpbWVvdXRTZWMgMTIgJHU7IFdyaXRlLUhvc3QgKCdPSyAgJyArICRyLlN0YXR1c0NvZGUgKyAnICAnICsgJHIuUmF3Q29udGVudExlbmd0aCArICcgYnl0ZXMgICcgKyAkdSk7IGV4aXQgMCB9IGNhdGNoIHsgV3JpdGUtSG9zdCAoJ0ZBSUwgICcgKyAkXy5FeGNlcHRpb24uTWVzc2FnZSArICcgICcgKyAkdSkgfSB9OyBleGl0IDEiDQpleGl0IC9iICVlcnJvcmxldmVsJQ0KDQo6bGF1bmNoDQpjYWxsIDp3cml0ZWNmZw0KaWYgbm90IGV4aXN0ICIlRVhFJSIgKA0KICBlY2hvLg0KICBlY2hvIFvplJnor69dIOayoeacieaJvuWIsCBPTkktVHJhaW5lci5leGUNCiAgZWNobyDor7fmiormnKzohJrmnKzmlL7liLAgT05JLVRyYWluZXIuZXhlIOWQjOebruW9le+8jOaIluaKiiBleGUg5ouW5Yiw5pys6ISa5pys5LiK6L+Q6KGM44CCDQogIGVjaG8uDQogIHBhdXNlDQogIGdvdG8gOm1lbnUNCikNCmVjaG8g5q2j5Zyo5ZCv5YqoIE9OSS1UcmFpbmVyLi4uDQpzdGFydCAiIiAiJUVYRSUiDQp0aW1lb3V0IC90IDIgPm51bA0KZ290byA6ZW9mDQoNCjp3cml0ZW9ubHkNCmNhbGwgOndyaXRlY2ZnDQplY2hvLg0KZWNobyDlt7LlhpnlhaU6ICVDRkclDQplY2hvICAgU2VlZERiUmVwbz0lUkVQTyUNCmVjaG8gICBTZWVkRGJCcmFuY2g9JUJSQU5DSCUNCmVjaG8gICBTZWVkRGJBdXRvUHVsbD0xDQplY2hvLg0KcGF1c2UNCmdvdG8gOm1lbnUNCg0KOnRlc3RuZXQNCmVjaG8uDQpjYWxsIDpjaGVja25ldA0KaWYgZXJyb3JsZXZlbCAxICgNCiAgZWNoby4NCiAgZWNobyDmj5DnpLo6IOajgOafpeWksei0pemAmuW4uOaYr+e9kee7nOWPl+mZkO+8m+WuouaIt+err+mHjOWPr+S7pemFjee9rumVnOWDj+a6kOWGjeWQjOatpeOAgg0KKQ0KZWNoby4NCnBhdXNlDQpnb3RvIDptZW51DQoNCjpvcGVuY2FjaGUNCmlmIG5vdCBleGlzdCAiJUNGR19ESVIlXHNlZWQtZGIiIG1rZGlyICIlQ0ZHX0RJUiVcc2VlZC1kYiIgPm51bCAyPm51bA0Kc3RhcnQgIiIgIiVDRkdfRElSJVxzZWVkLWRiIg0KZ290byA6bWVudQ0KDQo6b3BlbnJlcG8NCnN0YXJ0ICIiICJodHRwczovL2dpdGh1Yi5jb20vJVJFUE8lIg0KZ290byA6bWVudQ0KDQo6Y2xpX3dyaXRlDQpjYWxsIDp3cml0ZWNmZw0KZWNobyBPSw0KZXhpdCAvYiAwDQoNCjpjbGlfY2hlY2sNCmNhbGwgOmNoZWNrbmV0DQpleGl0IC9iICVlcnJvcmxldmVsJQ0K";

        const string ReadmeB64 =
@"IyBPTkkg56eN5a2Q5bqT5ZCv5Yqo5Zmo77yI5pyA566A54mI77yJCgrkuIDkuKrnuq/mibnlpITnkIbnmoTlsI/lkK/liqjlmajvvJrmioogT05JLVRyYWluZXIg55qE56S+5Yy65bqT5pWw5o2u5rqQ5oyH5ZCR5pys5LuT5bqT77yM54S25ZCO5ouJ6LW35L+u5pS55Zmo44CC5LiN5L+u5pS55ri45oiP44CB5LiN5rOo5YWl6L+b56iL44CB5LiN5omT5YyF5a6i5oi356uv44CCCgojIyDkvb/nlKgKCjEuIOaKiiBgT05JLVNlZWQtTGF1bmNoZXIuYmF0YCDlkowgYE9OSS1UcmFpbmVyLmV4ZWAg5pS+5ZyoKirlkIzkuIDkuKrnm67lvZUqKuOAggoyLiDlj4zlh7sgYE9OSS1TZWVkLUxhdW5jaGVyLmJhdGDjgIIKMy4g6YCJIGAxYO+8muWGmeWFpeaVsOaNrua6kOmFjee9ruW5tuWQr+WKqOS/ruaUueWZqOOAggoK5aaC5p6cIGV4ZSDkuI3lnKjlkIznm67lvZXvvIzkuZ/lj6/ku6XmioogYE9OSS1UcmFpbmVyLmV4ZWAg55u05o6l5ouW5YiwIGBPTkktU2VlZC1MYXVuY2hlci5iYXRgIOS4iui/kOihjOOAggoKIyMg5Yqf6IO9Cgp8IOiPnOWNlSB8IOS9nOeUqCB8CnwtLS18LS0tfAp8IGAxYCB8IOWGmeWFpeaVsOaNrua6kOmFjee9ru+8iGBTZWVkRGJSZXBvYCAvIGBTZWVkRGJCcmFuY2hgIC8gYFNlZWREYkF1dG9QdWxsYO+8ieW5tuWQr+WKqCBPTkktVHJhaW5lciB8CnwgYDJgIHwg5Y+q5YaZ5YWl5pWw5o2u5rqQ6YWN572u77yM5LiN5ZCv5YqoIHwKfCBgM2AgfCDmo4Dmn6UgYG1hbmlmZXN0Lmpzb25gIOaYr+WQpuWPr+S7peiuv+mXru+8iEdpdEh1YiBSYXcgLyBqc0RlbGl2cu+8iSB8CnwgYDRgIHwg5omT5byA5a6i5oi356uv56eN5a2Q57yT5a2Y55uu5b2VIGAlQVBQREFUQSVcT05JVHJhaW5lclxzZWVkLWRiYCB8CnwgYDVgIHwg5omT5byA5pWw5o2u5rqQ5LuT5bqT6aG16Z2iIHwKfCBgMGAgfCDpgIDlh7ogfAoK5YaZ5YWl6YWN572u5YmN5Lya5oqK5Y6fIGBzZXR0aW5ncy5pbmlgIOWkh+S7veS4uiBgc2V0dGluZ3MuaW5pLmJha2DvvIzlj6rmm7/mjaLov5nkuInkuKrplK7vvIzng63plK7nrYnlhbblroPorr7nva7kv53mjIHkuI3liqjjgIIKCiMjIOWuieijheWMhQoKYE9OSS1TZWVkLUluc3RhbGxlci5leGVgIOaYr+WNleaWh+S7tuWuieijheWMhe+8iOe6piAzNSBLQu+8jOWfuuS6jiAuTkVUIEZyYW1ld29yayA0LnjvvIxXaW5kb3dzIDEwLzExIOiHquW4pui/kOihjOaXtu+8ie+8mgoKLSDlj4zlh7vmiZPlvIDlronoo4Xnqpflj6PvvIzpu5jorqTlronoo4XliLAgYCVMT0NBTEFQUERBVEElXE9OSS1TZWVkLUxhdW5jaGVyYO+8jOWPr+aUueebruW9le+8mwotIOWPr+WLvumAieOAjOWIm+W7uuahjOmdouW/q+aNt+aWueW8j+OAjeWSjOOAjOWuieijheWujOaIkOWQjuWQr+WKqOWQr+WKqOWZqOOAje+8mwotIOWmguaenOWuieijheWMheWQjOebruW9leaciSBgT05JLVRyYWluZXIuZXhlYO+8jOS8muS4gOW5tuWkjeWItuWIsOWuieijheebruW9le+8mwotIOmdmem7mOWuieijhe+8mgoKYGBgYmF0Ck9OSS1TZWVkLUluc3RhbGxlci5leGUgLS1zaWxlbnQgLS1kaXI9RDpcVG9vbHNcT05JLVNlZWQtTGF1bmNoZXIgLS1uby1zaG9ydGN1dApgYGAKCuWuieijheWMheacrOi6q+S4jeWMheWQqyBPTkktVHJhaW5lci5leGXvvIjlrqLmiLfnq6/kuI3lnKjmnKzku5PlupPliIblj5HvvInjgILopoHlkozkv67mlLnlmajkuIDotbfmiZPljIXliIblj5HvvIzmioogYE9OSS1TZWVkLUluc3RhbGxlci5leGVgIOWSjCBgT05JLVRyYWluZXIuZXhlYCDmlL7lnKjlkIzkuIDnm67lvZXljbPlj6/jgIIKCua6kOeggeWcqCBgaW5zdGFsbGVyL0luc3RhbGxlci5jc2DvvIznlKjns7vnu5/oh6rluKbnmoQgYGNzYy5leGVgIOe8luivke+8mgoKYGBgYmF0CkM6XFdpbmRvd3NcTWljcm9zb2Z0Lk5FVFxGcmFtZXdvcms2NFx2NC4wLjMwMzE5XGNzYy5leGUgLWNvZGVwYWdlOjY1MDAxIC10YXJnZXQ6d2luZXhlIF4KICAtb3V0Ok9OSS1TZWVkLUluc3RhbGxlci5leGUgLXI6U3lzdGVtLldpbmRvd3MuRm9ybXMuZGxsIC1yOlN5c3RlbS5EcmF3aW5nLmRsbCBpbnN0YWxsZXJcSW5zdGFsbGVyLmNzCmBgYAoKIyMg5o2i5pWw5o2u5rqQCgrnlKjmlofmnKznvJbovpHlmajmiZPlvIAgYE9OSS1TZWVkLUxhdW5jaGVyLmJhdGDvvIzmlLnlvIDlpLTkuKTooYzvvJoKCmBgYGJhdApzZXQgIlJFUE89WUdISFQvT05JLVNlZWQtREIiCnNldCAiQlJBTkNIPW1haW4iCmBgYAoKIyMg5a6D5LiN5YGa5LuA5LmICgotIOS4jeS4i+i9veenjeWtkOWIhueJh++8muWuouaIt+err+iHquW3seS8muaLiSBgbWFuaWZlc3QuanNvbmAg5ZKMIGBkYXRhLyouanNvbmDjgIIKLSDkuI3ov57mjqXmuLjmiI/vvJrmuLjmiI/ov57mjqXvvIjov5vnqIvpmYTliqDjgIHlrZjmoaPor7vlhpnvvInnlLEgT05JLVRyYWluZXIg5a6M5oiQ44CCCi0g5LiN6ZyA6KaB566h55CG5ZGY5p2D6ZmQ77yb5aaC5p6c5ri45oiP5Lul566h55CG5ZGY6L+Q6KGM77yM5L+u5pS55Zmo5Lmf6KaB5Lul566h55CG5ZGY6L+Q6KGM44CCCgojIyDlj6/pgInvvJrmiZPljIXmiJAgZXhlCgrmibnlpITnkIblt7Lnu4/lj6/ku6Xnm7TmjqXlj4zlh7vkvb/nlKjjgILmg7PopoHljZXmlofku7YgZXhl77yM5Y+v5Lul55SoIFdpbmRvd3Mg6Ieq5bim55qEIElFeHByZXNz77yIYGlleHByZXNzLmV4ZWDvvInmioogYmF0IOWSjCBPTkktVHJhaW5lci5leGUg5omT5oiQ5LiA5Liq6Ieq6Kej5Y6L5YyF77yM5oiW55SoIGBwczJleGVgIOWMheijheOAguacgOeugOeJiOaOqOiNkOebtOaOpeeUqCBiYXTjgIIKCiMjIOe9kee7nOaPkOekugoK6I+c5Y2VIGAzYCDmo4Dmn6XlpLHotKXpgJrluLjmmK/nvZHnu5zlj5fpmZDvvIzkuI3ku6Pooajku5PlupPmnInpl67popjjgILlrqLmiLfnq6/jgIznpL7ljLrlupMg4oaSIOaVsOaNrua6kOiuvue9ruOAjemHjOWPr+S7pemFjee9rumVnOWDj+WKoOmAn+WJjee8gOWQjuWGjeWQjOatpeOAggo=";

        [STAThread]
        static int Main(string[] args)
        {
            bool silent = false;
            string dir = null;
            bool shortcut = true;
            bool launch = false;
            foreach (string a in args)
            {
                if (a == "--silent") silent = true;
                else if (a.StartsWith("--dir=")) dir = a.Substring(6);
                else if (a == "--no-shortcut") shortcut = false;
                else if (a == "--launch") launch = true;
            }
            if (dir == null || dir.Trim().Length == 0)
                dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ONI-Seed-Launcher");

            if (silent)
            {
                try { Install(dir, shortcut, launch); return 0; }
                catch { return 1; }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm(dir));
            return 0;
        }

        public static string Install(string dir, bool createShortcut, bool launch)
        {
            Directory.CreateDirectory(dir);

            string batPath = Path.Combine(dir, "ONI-Seed-Launcher.bat");
            File.WriteAllBytes(batPath, Convert.FromBase64String(BatB64));
            File.WriteAllBytes(Path.Combine(dir, "README.md"), Convert.FromBase64String(ReadmeB64));

            string srcTrainer = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ONI-Trainer.exe");
            string dstTrainer = Path.Combine(dir, "ONI-Trainer.exe");
            bool trainerInstalled = File.Exists(dstTrainer);
            if (File.Exists(srcTrainer) &&
                !string.Equals(Path.GetFullPath(srcTrainer), Path.GetFullPath(dstTrainer), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(srcTrainer, dstTrainer, true);
                trainerInstalled = true;
            }

            if (createShortcut)
            {
                string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ONI 种子库启动器.lnk");
                CreateShortcut(lnk, batPath, dir);
            }

            if (launch)
                Process.Start(new ProcessStartInfo(batPath) { UseShellExecute = true, WorkingDirectory = dir });

            return trainerInstalled ? "trainer" : "no-trainer";
        }

        static void CreateShortcut(string lnkPath, string target, string workDir)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            object lnk = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
            Type lnkType = lnk.GetType();
            lnkType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, lnk, new object[] { target });
            lnkType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, lnk, new object[] { workDir });
            lnkType.InvokeMember("Save", BindingFlags.InvokeMethod, null, lnk, null);
        }
    }

    class InstallerForm : Form
    {
        private TextBox _dirBox;
        private CheckBox _shortcutBox;
        private CheckBox _launchBox;

        public InstallerForm(string defaultDir)
        {
            Text = "ONI 种子库启动器 安装程序";
            ClientSize = new Size(540, 210);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;

            Label lbl = new Label();
            lbl.Text = "安装目录：";
            lbl.Location = new Point(16, 18);
            lbl.AutoSize = true;
            Controls.Add(lbl);

            _dirBox = new TextBox();
            _dirBox.Location = new Point(90, 15);
            _dirBox.Width = 340;
            _dirBox.Text = defaultDir;
            Controls.Add(_dirBox);

            Button browse = new Button();
            browse.Text = "浏览...";
            browse.Location = new Point(440, 13);
            browse.Width = 84;
            browse.Click += delegate {
                FolderBrowserDialog dlg = new FolderBrowserDialog();
                dlg.SelectedPath = _dirBox.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK) _dirBox.Text = dlg.SelectedPath;
            };
            Controls.Add(browse);

            _shortcutBox = new CheckBox();
            _shortcutBox.Text = "创建桌面快捷方式";
            _shortcutBox.Location = new Point(16, 52);
            _shortcutBox.AutoSize = true;
            _shortcutBox.Checked = true;
            Controls.Add(_shortcutBox);

            _launchBox = new CheckBox();
            _launchBox.Text = "安装完成后启动启动器";
            _launchBox.Location = new Point(16, 78);
            _launchBox.AutoSize = true;
            Controls.Add(_launchBox);

            Label hint = new Label();
            hint.Text = "提示：把 ONI-Trainer.exe 放在安装包同目录，会一并复制到安装目录。";
            hint.Location = new Point(16, 108);
            hint.AutoSize = true;
            hint.ForeColor = Color.DimGray;
            Controls.Add(hint);

            Button install = new Button();
            install.Text = "安装";
            install.Location = new Point(330, 160);
            install.Width = 90;
            install.Click += delegate {
                try
                {
                    string dir = _dirBox.Text.Trim();
                    if (dir.Length == 0) { MessageBox.Show(this, "请填写安装目录。"); return; }
                    string result = Program.Install(dir, _shortcutBox.Checked, _launchBox.Checked);
                    string msg = "安装完成：\n" + dir;
                    if (result == "no-trainer")
                        msg += "\n\n没有找到 ONI-Trainer.exe，请把修改器放到该目录后再运行启动器。";
                    MessageBox.Show(this, msg, "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "安装失败：\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Controls.Add(install);

            Button cancel = new Button();
            cancel.Text = "取消";
            cancel.Location = new Point(430, 160);
            cancel.Width = 90;
            cancel.Click += delegate { Close(); };
            Controls.Add(cancel);
        }
    }
}
