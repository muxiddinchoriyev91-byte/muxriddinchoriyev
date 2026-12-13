# Color Switch

Mobile Game Programming fani, 2-amaliy ish.
Bajardi: Choriyev Muhriddin Sayfullo o'g'li.

## O'yin haqida
Ekranga bosilganda shar sakraydi. Shar to'siqning faqat o'z rangidagi qismidan o'ta oladi.

- 4 xil to'siq: aylanuvchi halqa, kvadrat, suriluvchi chiziq, xoch
- Rang almashtirgich va yulduz (ochko)
- Ochko oshgani sari tezlik ortadi
- Menyu, qoidalar, pauza, qayta boshlash, rekordni saqlash, ovozni o'chirish

## Texnologiya
Unity 6000.6.6f1, C#, Input System, uGUI. Rasm va ovozlar kod orqali hosil qilinadi.

## Ishga tushirish
1. Loyihani Unity Hub orqali oching.
2. `Assets/ColorSwitch/Scenes/Main.unity` sahnasini oching va Play tugmasini bosing.
3. APK uchun menyudan `Color Switch > APK yig'ish` ni tanlang.

## Skriptlar
| Fayl | Vazifasi |
|---|---|
| GameManager.cs | O'yin holati, hisob, kamera, bosishni o'qish |
| Ball.cs | Shar harakati va to'qnashuv |
| LevelSpawner.cs | To'siqlarni yaratish va o'chirish |
| Parts.cs | Aylanish, surilish, zarrachalar |
| UIManager.cs | Menyu va oynalar |
| SoundManager.cs | Ovozlar |
| ShapeFactory.cs | Shakllarni chizish |
