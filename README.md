# 圖書管理程式

本專案為 上課練習 程式使用 `ListView` 顯示書籍資料，並搭配 `ImageList` 顯示書籍封面圖示，使用者可切換不同檢視模式，也可以透過雙擊書籍將書名加入借書清單。

## 功能介紹

- 顯示 8 本書籍資料，包含書名、作者與類別。
- 使用 `ImageList` 載入書籍圖片，支援大圖示與小圖示顯示。
- 可切換 `ListView` 的檢視模式：
  - 大圖示
  - 詳細資料
  - 小圖示
  - 清單
  - 大圖示加詳細資料
- 雙擊書籍後顯示確認視窗，確認後加入右側借書清單。
- 已借閱書籍不會重複加入借書清單。

## 執行畫面

### 大圖示檢視

![大圖示檢視](screenshot/ex1.png)

### 借閱確認與清單

![借閱確認與清單](screenshot/ex2.png)



## 書籍資料

| 書名 | 作者 | 類別 |
| --- | --- | --- |
| 三國演義 | 羅貫中 | 章回小說 |
| 西遊記 | 吳承恩 | 章回小說 |
| 唐詩三百首 | 孫洙 | 詩選 |
| 楚辭 | 劉向 | 詩歌 |
| 西廂記 | 王實甫 | 戲曲 |
| 水滸傳 | 施耐庵 | 章回小說 |
| 紅樓夢 | 曹雪芹 | 章回小說 |
| 牡丹亭 | 湯顯祖 | 戲曲 |


## 實作重點

- `ListView.Columns.Add()` 建立書名、作者、類別欄位。
- `ListViewItem.SubItems.Add()` 加入每本書的作者與類別資料。
- `BeginUpdate()` 與 `EndUpdate()` 減少大量新增項目時的畫面重繪。
- `ComboBox.SelectedIndexChanged` 依選項切換 `View.LargeIcon`、`View.Details`、`View.SmallIcon`、`View.List`、`View.Tile`。
- `ListView.ItemActivate` 處理雙擊借閱事件。
