# 骰子炼金 Dice Alchemy — Unity 项目

## 状态
✅ **Phase 1 完成**：全部核心 C# 逻辑通过 Unity 编译（0 error）

## 技术栈
- Unity 2022.3.62f1 LTS
- URP（Universal Render Pipeline）14.0.11
- C# / .NET Standard 2.1
- 目标平台：Android + iOS

## 项目结构
```
Assets/Scripts/
├── Data/
│   ├── CardData.cs       → 30张卡牌静态表 + CardDef + 商店选择
│   ├── GachaManager.cs   → 单抽/十连，5档稀有度概率，保底50
│   └── GameData.cs       → 持久化数据（货币/体力/收集/IAP状态）
├── Core/
│   ├── DiceManager.cs    → 骰子系统（选/锁/改值/复制/分裂/扩展）
│   ├── DeckManager.cs    → 牌库（抽/弃/洗/收集/分解）
│   ├── ScoreManager.cs   → chip×mult 计分模型
│   ├── ScoreCalculator.cs→ 骰子组合检测（对子/三条/顺子/葫芦/全奇/全偶/链锁）
│   ├── CardExecutor.cs   → 卡牌执行器（Mod/Mult/Special 三分支）
│   └── ChallengeManager.cs→ 8关×3轮，300→300000分递增
├── GameManager.cs        → 全局状态机（Idle→Roll→Select→Execute→Evaluate→Shop→Win/Lose）
├── ShopManager.cs        → 通关3选1 / 体力药 / 月卡领取
├── IAPManager.cs         → Unity Purchasing 包装（6个产品，双端）
├── AdManager.cs          → Unity Ads 包装（激励广告，日限5次）
└── Editor/
    └── BuildScript.cs    → 一键构建 Android/iOS

Assets/Scenes/
└── Main.unity            → 主场景（GameManager + Main Camera）
```

## 变现模型
| 项目 | 详情 |
|---|---|
| 双货币 | 🪙金币（免费产出）/ 💎钻石（IAP主币） |
| 体力 | 上限5，30分回1，月卡翻倍到10 |
| Gacha | 单抽🪙200 / 十连💎3，50抽保底史诗 |
| IAP | 钻石包 $0.99-$49.99 + 月卡 $4.99 + 体力月卡 $2.99 |
| 广告 | 额外出牌 / 复活 / 金币3倍（日限5次） |

## 编译验证
```
✅ Tundra build success — 0 errors
✅ Unity 2022.3.62f1 + URP 14.0.11 导入完成
✅ 8 个核心脚本 + 3 个管理器通过 Mono 编译
```

## 下一步
- Phase 2: UI 搭建（Canvas + UGUI）
- Phase 3: 视觉打磨（骰子动画 / 特效 / 音效）
- Phase 4: TestFlight 内测
- 上线：App Store + Google Play
