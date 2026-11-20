
# Speed Guides Live_Plus

## 概要

[Speed Guides Live](https://github.com/iNightfaller/Speed-Guides-Live) の改造版です。<br>
version 1.3.1 をベースにして次の機能を追加しています。
- 計測前、完走状態、ポーズ中にも任意のテキストを表示可能
- 計測中のデフォルトテキストを設定可能
- 色選択ダイアログを Livesplit 標準のものに変更
- テキスト表示ウィンドウのサイズ固定機能を追加
- 元々のtsvに加えてcsvのインポート・エクスポートにも対応
  - tsv<br>タブ区切り、1 件 1 行のルール。tsv エクスポート時、テキストが含む改行を半角スペースに置換します
  - csv<br>カンマ区切り。csv エクスポート時、テキストが改行や , や " を含む場合はテキスト全体を "" で囲み、テキスト中の " は "" に置換します

### 表示の優先順位
その欄が空欄だった場合に次の優先順位のテキストが適用されます。
- 計測前
  1. Not Running 欄のテキスト
- 完走状態
  1. Ended 欄のテキスト
- ポーズ中
  1. Pause 欄のテキスト
  1. その区間のテキスト
- 計測中
  1. その区間のテキスト
  1. Running 欄のテキスト

## 既知の不具合・仕様

tsv ファイルは 1 件 1 行のルールなので、テキスト中の改行には対応していません。
テキスト中に改行がある場合、エクスポート時は改行は半角スペースに置換します。
テキスト中に改行がある場合、インポート時はそのテキストの最初の一行目のみをインポートします。これは本家 Speed Guides Live の挙動と同じです。

テキスト中に改行を含む場合は csv ファイルを使用してください。

## ライセンス

このコンポーネントは GNU ライセンスでの配布です。<br>
私が公開・配布している他のコンポーネントの利用規約とは異なりますのでご注意ください。

## 連絡先

この改造版に対する不具合報告、改善要望などありましたら、[Issues](https://github.com/Kuhaku9893/Speed-Guides-Live/issues) までお願いします。<br>
ただし、不具合や改善に必ずしも対応する・できるとは限らないことをご了承ください。

次の連絡先からでも大丈夫ですので、お好きな所からご連絡ください。<br>
ブログ：https://soushinsoujin989.blogspot.com/ <br>
X (Twitter)：https://twitter.com/Kuhaku81377446

***

次の行以降、本家 Speed Guides Live の README です。
# SpeedGuidesLive

Component for LiveSplit which allows the user to create a guide for any given speedrun.

A separate file will be saved as an .sgl file of the same name of whichever split is currently loaded...

How to use:
- Place SpeedGuides.dll in ./LiveSplit/Components/ folder
- [Restart LiveSplit if it's running]
- Add your component to your layout...
	- Right-Click on LiveSplit
	- Edit Layout...
	- Click the '+' button
	- Other->Speed Guides Live
	- Double-Click the Speed Guides Live item in the list inside the Layout Editor

Property Menu:
Items in the menu can be changed during a run, but may be prone to causing issues... (None that I know of)
Font: Changes the font in the guide window
Font Size: The size of the font in the guide window
Edit Guide: Allows you to edit the guide based on the current loaded split set...
	- Change the test in the boxes next to the repective split
	- HIT "Save" button BEFORE you close the window...
	- "Reload" will reload what was ever saved.
	
Importing from Spreadsheets:
You may import a tsv (tab-separated file) from Google Drive, Excel, etc. Go into SGL settings, under Extra Stuff, and click the Import button for spreadsheets. 
The first column is the split name (case sensitive) and the right column(s) are the notes. 
You may import specific splits if you'd like (Splits not in the spreadsheet will NOT override existing split notes)

	
Developed by iNightfall

Website: http://www.nightgamedev.com/

Twitch: http://twitch.tv/iNightfall

Support my developments: https://www.patreon.com/iNightGaming

If you like the app, or have some suggestions, send me a shout-out on my Twitter: https://twitter.com/inightfaller