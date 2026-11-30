# winforms-lab-dotnet48

.NET Framework 4.8 と Windows Forms による複数画面のサンプルです。
起動画面に名前を入力して **Show greeting** を押すと、挨拶画面がモーダルで開きます。
**Back** または Esc で起動画面に戻り、起動画面を閉じるとアプリが終了します。
名前が空の場合は `Hello!` を表示します。

## 実行・編集

Windows 上で Visual Studio 2022 17.13 以降または Visual Studio 2026 と
「.NET デスクトップ開発」ワークロード、.NET Framework 4.8 ターゲット パックが必要です。
`WinFormsLab.slnx` を開き、`WinFormsLab` を起動します。
`MainForm.cs` と `GreetingForm.cs` はそれぞれ Visual Studio のフォーム デザイナーで編集できます。

Visual Studio の MSBuild を使用する場合:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe" WinFormsLab.slnx /t:Build /p:Configuration=Debug
```

MSBuild のパスは Visual Studio のバージョンとエディションに合わせて変更してください。

## Copilot アプリからの起動

`.github\github-app.yml` の **Run WinForms (Windows desktop)** は手動実行用です。
設定の確認・承認後、対話型 Windows デスクトップ上で実行してください。
Visual Studio の .NET デスクトップ開発ワークロードと .NET Framework 4.8
ターゲット パックが必要です。`WinFormsLab` を Debug ビルドして起動します。
ヘッドレス CI やリモート環境では画面を確認できません。

Copilot アプリを使わない場合も、リポジトリのルートから
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\start-winforms.ps1`
で起動できます。