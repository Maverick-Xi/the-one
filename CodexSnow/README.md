# Codex Snow ❄

[简体中文](#简体中文) · [日本語](#日本語) · [English](#english)

## 简体中文

Codex 飘雪为 Windows 版 Codex 桌面窗口添上一层细雪。窗口底边铺着薄薄的积雪，两侧略厚，中间较低，随飘雪一起开关。雪点轻轻摇摆，以不同速度落下。鼠标点击可以穿过雪层，照常选中文字、点击按钮。

1. **启动**　将 `CodexSnow` 文件夹解压到可写目录，双击其中的 `Start.cmd`。脚本会使用 .NET Framework 4.x 的 C# 编译器生成并启动 `CodexSnow.exe`。以后可直接双击该程序。
2. **开关**　双击任务栏通知区域的「Codex 飘雪」图标即可开启或关闭，也可以右键图标，切换「启用飘雪」。首次启动默认开启，之后会记住上次的选择。
3. **随 Codex 启动**　发布包可直接运行 `CodexSnow.exe`。右键托盘图标，勾选「随 Codex 启动（登录后待命）」和「启用飘雪」。以后登录 Windows 时，托盘程序会自动待命，打开或切回 Codex 即可看到飘雪。取消勾选可移除当前用户的启动项。手动退出程序后，本次登录期间需重新运行。移动或升级前请先取消自启动，再从新位置重新开启。
4. **退出与更新**　右键图标，选择「退出」。更新源码后，再运行 `Start.cmd` 重新编译。

Codex 在前台时，最多显示 32 个雪点，每秒约刷新 20 次。切换应用或最小化窗口时暂停绘制，关闭飘雪后定时器停止。开关状态保存在当前用户的注册表项 `HKCU\Software\CodexSnow`。

## 日本語

Codex Snow は、Windows 版 Codex のウィンドウに小さな雪を降らせるツールです。ウィンドウの下端には、両端が少し高く中央が低い薄い積雪が現れます。降雪と一緒にオン・オフできます。雪はゆっくりと左右に揺れながら、それぞれ違う速さで舞い落ちます。雪が降っていても、普段どおりに文字を選択したり、ボタンをクリックしたりできます。

1. **起動**　書き込み可能な場所に `CodexSnow` フォルダーを展開し、中の `Start.cmd` をダブルクリックします。スクリプトが .NET Framework 4.x の C# コンパイラで `CodexSnow.exe` をビルドして起動します。次回からはこの実行ファイルを直接起動できます。
2. **オン・オフ**　タスクバーの通知領域にある「Codex 飘雪」アイコンをダブルクリックします。右クリックメニューの「启用飘雪」（雪を表示）でも切り替えられます。初回はオンで、次回以降は前回の設定を引き継ぎます。
3. **自動起動**　配布版は `CodexSnow.exe` を直接実行できます。トレイの「随 Codex 启动（登录后待命）」と「启用飘雪」をオンにすると、Windows へのログイン時に常駐し、Codex を開くか切り替えると雪が降ります。前者をオフにするとスタートアップ登録を解除できます。手動で終了した場合は次のログインまで手動で起動してください。移動や更新の前に登録を解除し、新しい場所で再登録してください。
4. **終了と更新**　アイコンを右クリックし、「退出」（終了）を選びます。ソースコードを更新したら、もう一度 `Start.cmd` を実行してビルドします。

Codex がアクティブな間は、最大 32 粒の雪を毎秒約 20 回描画します。別のアプリに切り替えたり、ウィンドウを最小化したりすると描画を休止します。雪をオフにするとタイマーも停止します。設定はユーザーごとのレジストリキー `HKCU\Software\CodexSnow` に保存されます。

## English

Codex Snow adds a light snowfall to the Codex desktop app for Windows. A thin layer of snow rests along the bottom edge, deeper at the corners and lower in the middle. The snowfall switch controls both effects. Flakes drift from side to side and fall at different speeds. Clicks pass through the snow, so you can select text and use buttons as usual.

1. **Start** — Extract the `CodexSnow` folder to a location you can write to, then double-click `Start.cmd` inside it. The script uses the .NET Framework 4.x C# compiler to build and launch `CodexSnow.exe`. On subsequent runs, you can open the executable directly.
2. **Toggle snowfall** — Double-click the **Codex 飘雪** icon in the Windows notification area, or right-click it and select **启用飘雪** (Enable snowfall). Snow starts enabled on the first run. Later runs remember your choice.
3. **Start automatically** — Run `CodexSnow.exe` from the release package. Enable both **随 Codex 启动（登录后待命）** and **启用飘雪** in the tray menu. The tray app starts at Windows sign-in and draws snow when Codex gains focus. Uncheck the first option to remove the sign-in entry. If you quit manually, relaunch the app or wait until your next sign-in. Before moving or upgrading, disable automatic startup and enable it again from the new location.
4. **Quit and update** — Right-click the icon and choose **退出** (Quit). After updating the source, run `Start.cmd` again to rebuild.

While Codex is in the foreground, the overlay draws up to 32 flakes at about 20 frames per second. Drawing pauses when you switch apps or minimize the window. Turning snowfall off stops the timer. Your preference is stored in the per-user registry key `HKCU\Software\CodexSnow`.
