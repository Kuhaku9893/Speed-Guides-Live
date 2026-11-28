
# Speed Guides Live_Plus

## 導入手順

1. [Releases ページ](https://github.com/Kuhaku9893/Speed-Guides-Live/releases)から .dll ファイルを入手
1. 入手した .dll ファイルを LiveSplit\Components フォルダに入れる
1. LiveSplit を起動（すでに起動していた場合は再起動）
1. LiveSplit 本体を右クリック → Edit Layout
1. + → Other → Speed Guides Live_Plus を追加
1. 追加済み一覧の Speed Guides Live_Plus をダブルクリック
1. Edit Guide をクリック
1. それぞれのテキストを入力して Save
1. 本体以外のウィンドウは閉じて OK
1. あとは普通にタイマーを動かすだけで OK


## 概要

[Speed Guides Live](https://github.com/iNightfaller/Speed-Guides-Live) の改造版です。<br>
version 1.3.1 をベースにして次の機能を追加しています。
- テキストの編集画面を DataGridView で再構築
  - Excel や google スプレッドシートと相互にセルのコピペ可能
  - 先頭に "-" を含む区間名があった場合に、先頭が "-" でない区間の背景色が変わります
- 計測前、完走状態、ポーズ中にも任意のテキストを表示可能
- 計測中のデフォルトテキストを設定可能
- 色選択ダイアログを Livesplit 標準のものに変更
- テキスト表示ウィンドウのサイズ固定機能を追加
- 元々の tsv に加えて csv, sgl のインポート・エクスポートにも対応
  - tsv<br>タブ区切り。1 件 1 行が本来のルールですが、Excel の tsv 出力に対応するために、このコンポーネントにおいては特殊なルールとなっています
  - csv<br>カンマ区切り。csv エクスポート時、テキストが改行や , や " を含む場合はテキスト全体を "" で囲み、テキスト中の " は "" に置換します
  - sgl<br>Speed Guides Live の保存ファイル。インポート時のバックアップファイルを読み込む場合にも sgl インポートが使えます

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

### テキスト編集画面の操作

- Ctrl + S：sgl ファイルにセーブします
- Ctrl + R：sgl ファイルからリロードします
- Ctrl + W：テキスト編集画面を閉じます
- Ctrl + D：上のセルをコピー（単独セル選択時のみ）
- F2：セルの編集モードに入ります
- セルの編集モードで
  - Shift + Enter：テキストを改行します
  - Esc：セル内の変更をキャンセルして編集モードを終了
  - Enter：セル内の変更を確定して編集モードを終了
  - Ctrl + Enter：選択範囲に同じ値を一括入力
- セルを（範囲）選択して
  - Ctrl + Z：直前の操作を取り消します
  - Ctrl + X：セルを切り取ります
  - Ctrl + C：セルをコピーします
  - Ctrl + V：セルを貼り付けます

選択範囲によって Ctrl + V の動作が変わります
- 単独セルをコピーした場合、選択範囲のセルに同じ内容を貼り付けます
- 単独セルに張り付ける場合、選択セルを起点にしてコピーした範囲分のセルに貼り付けます

## 既知の不具合・仕様

インポート・エクスポート機能
- 基本的には csv 形式（UTF-8）を使ってください
- tsv 形式は SGL オリジナル版との互換性のために残していますが、Excel の仕様に合わせている部分があるためオリジナル版とは挙動が異なる部分があります
- txt 形式は、内部的には csv として処理します
- インポートした場合に、区間名が異なっている区間のテキストは空欄になります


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