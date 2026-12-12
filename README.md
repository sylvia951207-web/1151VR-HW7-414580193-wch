# Unity 作業七｜粉色小貓接硬幣

## 遊戲操作
按 Play 開始。使用 A／D 或 ←／→ 左右移動小貓，讓頭上的籃子接住硬幣。金幣值 1,000 元、銀幣值 100 元、銅幣值 10 元。每局 60 秒，時間到會顯示最後的金額。

## 製作流程
1. 使用 Unity 3D 建立小貓、接幣籃和遊戲平台，並製作金、銀、銅三種硬幣 Prefab。
2. 使用 CoinFactory 從畫面上方的隨機位置生成硬幣。可在 Inspector 調整生成間隔、掉落速度和各幣種的生成權重。
3. 硬幣碰到籃子時會增加金額並消失。漏接的硬幣掉出畫面後會自動銷毀。
4. GameDirector 負責更新 Money 和 Timer。倒數到 0 秒時，遊戲停止並顯示 Final Money。

## 專案截圖
<img width="1470" height="956" alt="image" src="https://github.com/user-attachments/assets/826e2b0b-1c0e-452e-9b0e-fccd9c63f1de" />


## 連結
- GitHub：https://github.com/sylvia951207-web/1151VR-HW7-414580193-wch
- YouTube：https://youtu.be/W4bUf8dKiYE 
