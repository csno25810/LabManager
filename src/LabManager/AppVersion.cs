namespace LabManager
{
    /// <summary>
    /// LabManager の表示用バージョン。システムの更新のたびに上げる。
    /// 正本はリポジトリ直下の VERSION。AssemblyInfo と画面表示も同じ値にする。
    /// コミットのタイトルは先頭に [この値] を付ける。
    /// </summary>
    public static class AppVersion
    {
        public const string Current = "1.1.0";

        public static string Display
        {
            get { return "LabManager " + Current; }
        }

        public static string Title(string baseTitle)
        {
            string title = (baseTitle ?? "").Trim();
            if (title.Length == 0)
                return Display;
            return title + "  " + Current;
        }
    }
}
