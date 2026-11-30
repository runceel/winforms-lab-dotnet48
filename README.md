# winforms-lab-dotnet48

.NET Framework 4.8 と Windows Forms による複数画面のサンプルです。
起動画面に名前を入力して **挨拶を表示** を押すと、挨拶画面がモーダルで開きます。
**戻る** または Esc で起動画面に戻り、起動画面を閉じるとアプリが終了します。
名前が空の場合は `こんにちは！` を表示します。
**在庫管理を開く** から在庫一覧を開き、商品名の追加・変更・削除と在庫数の増減ができます。
新しい商品の在庫数は 0 です。在庫数が負になる調整はできません。

データはユーザーごとの `%LOCALAPPDATA%\WinFormsLab\inventory.sqlite` に保存されます。
一覧には `DataSet` と `SQLiteDataAdapter` を使用し、データアクセスは手書きです。
Visual Studio のデザイナー生成 TableAdapter や型付き DataSet は使用していません。

## 実行・編集

Windows 上で Visual Studio 2022 17.13 以降または Visual Studio 2026 と
「.NET デスクトップ開発」ワークロード、.NET Framework 4.8 ターゲット パックが必要です。
`WinFormsLab.slnx` を開き、`WinFormsLab` を起動します。
各フォームは Visual Studio のフォーム デザイナーで編集できます。
初回ビルドには NuGet パッケージの復元が必要です。

Visual Studio の MSBuild を使用する場合:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe" WinFormsLab.slnx /restore /t:Build /p:Configuration=Debug
```

MSBuild のパスは Visual Studio のバージョンとエディションに合わせて変更してください。
Debug ビルド後に `powershell.exe -NoProfile -File .\tests\run-inventory-data-tests.ps1`
でデータ操作のテストを実行できます。ARM64 Windows では SQLite の x86 ネイティブ
バイナリを使うため、`%WINDIR%\SysWOW64\WindowsPowerShell\v1.0\powershell.exe` を使用してください。
画面の日本語表示は対話型 Windows デスクトップ上で
`powershell.exe -NoProfile -STA -File .\tests\run-localization-tests.ps1` で確認できます。
ARM64 Windows の場合は同じ x86 版 PowerShell を使用してください。

## Copilot アプリからの起動

`.github\github-app.yml` の **Run WinForms (Windows desktop)** は手動実行用です。
設定の確認・承認後、対話型 Windows デスクトップ上で実行してください。
Visual Studio の .NET デスクトップ開発ワークロードと .NET Framework 4.8
ターゲット パックが必要です。`WinFormsLab` を Debug ビルドして起動します。
ヘッドレス CI やリモート環境では画面を確認できません。

Copilot アプリを使わない場合も、リポジトリのルートから
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\start-winforms.ps1`
で起動できます。