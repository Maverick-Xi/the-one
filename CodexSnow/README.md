# Codex Snow ❄

[简体中文](#简体中文) · [日本語](#日本語) · [English](#english)

## 简体中文

Codex 飘雪为 Windows 版 Codex 桌面窗口添上一层细雪。雪点轻轻摇摆，以不同速度落下。鼠标点击可以穿过雪层，照常选中文字、点击按钮。

1. **启动**　将 `CodexSnow` 文件夹解压到可写目录，双击其中的 `Start.cmd`。脚本会使用 .NET Framework 4.x 的 C# 编译器生成并启动 `CodexSnow.exe`。以后可直接双击该程序。
2. **开关**　双击任务栏通知区域的「Codex 飘雪」图标即可开启或关闭，也可以右键图标，切换「启用飘雪」。首次启动默认开启，之后会记住上次的选择。
3. **退出与更新**　右键图标，选择「退出」。更新源码后，再运行 `Start.cmd` 重新编译。

Codex 在前台时，最多显示 32 个雪点，每秒约刷新 20 次。切换应用或最小化窗口时暂停绘制，关闭飘雪后定时器停止。开关状态保存在当前用户的注册表项 `HKCU\Software\CodexSnow`。

## 日本語

Codex Snow は、Windows 版 Codex のウィンドウに小さな雪を降らせるツールです。雪はゆっくりと左右に揺れながら、それぞれ違う速さで舞い落ちます。雪が降っていても、普段どおりに文字を選択したり、ボタンをクリックしたりできます。

1. **起動**　書き込み可能な場所に `CodexSnow` フォルダーを展開し、中の `Start.cmd` をダブルクリックします。スクリプトが .NET Framework 4.x の C# コンパイラで `CodexSnow.exe` をビルドして起動します。次回からはこの実行ファイルを直接起動できます。
2. **オン・オフ**　タスクバーの通知領域にある「Codex 飘雪」アイコンをダブルクリックします。右クリックメニューの「启用飘雪」（雪を表示）でも切り替えられます。初回はオンで、次回以降は前回の設定を引き継ぎます。
3. **終了と更新**　アイコンを右クリックし、「退出」（終了）を選びます。ソースコードを更新したら、もう一度 `Start.cmd` を実行してビルドします。

Codex がアクティブな間は、最大 32 粒の雪を毎秒約 20 回描画します。別のアプリに切り替えたり、ウィンドウを最小化したりすると描画を休止します。雪をオフにするとタイマーも停止します。設定はユーザーごとのレジストリキー `HKCU\Software\CodexSnow` に保存されます。

## English

Codex Snow adds a light snowfall to the Codex desktop app for Windows. Flakes drift from side to side and fall at different speeds. Clicks pass through the snow, so you can select text and use buttons as usual.

1. **Start** — Extract the `CodexSnow` folder to a location you can write to, then double-click `Start.cmd` inside it. The script uses the .NET Framework 4.x C# compiler to build and launch `CodexSnow.exe`. On subsequent runs, you can open the executable directly.
2. **Toggle snowfall** — Double-click the **Codex 飘雪** icon in the Windows notification area, or right-click it and select **启用飘雪** (Enable snowfall). Snow starts enabled on the first run. Later runs remember your choice.
3. **Quit and update** — Right-click the icon and choose **退出** (Quit). After updating the source, run `Start.cmd` again to rebuild.

While Codex is in the foreground, the overlay draws up to 32 flakes at about 20 frames per second. Drawing pauses when you switch apps or minimize the window. Turning snowfall off stops the timer. Your preference is stored in the per-user registry key `HKCU\Software\CodexSnow`.
