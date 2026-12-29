# 畢業專題工作紀錄

> 後續每次修改請在此檔案新增一筆版本紀錄，不覆蓋舊紀錄。

## 2026-12-30 v0.6.3 任務提示與雕像

- 收錄前一筆第一關引導、對話與補給調整。遊戲內「太白粉」改叫「雕像」，包含火災收藏冊、倉庫接管、噴粉救人及用完時的提示。接上後仍然噴粉，滅火判定不變
- 延用上筆的 Windows x64 Mono 播放器和相容修正，內部版本 0.4。原專案與相容版編譯均通過，只有既有的 CookingOilIncident 三條 CS0414。遊戲包和 v0.6.2 相比只替換遊戲程式及 VERSION.txt
- `Builds/Publish063` 全程靜音。看過收藏冊、繞沙發、接雕像及回廚房的畫面。ZIP 解開後 236 檔比對一致，Spent、ZipSupply、ZipWalk 均通過。測了粉耗盡、馬桶回水、誤噴水後救人、電腦仍在燒時拿書及交書結關。新影片由錄影副本自動操作，1080p、30 fps、3748 幀，完整解碼通過，未另加字幕
- README 和同版 Release 共用下載、操作與六項差異，附浴室方向截圖和新版通關影片。Windows ZIP 的 SHA-256 為 `a95214cad1f1ea75121e1dc268d375d59e10cabdbe71faf06f33b06d2d3abce7`

## 2026-12-30 第一關任務與方向提示（v0.6.2 本機試玩）

- 新增 RescueGuide，左上保留「救油膩男子 → 交書」，顯示眼前這一步的操作。黃色記號跟著門、馬桶、雕像、男子、汽水或書。沙發和廚房牆角另有轉彎箭頭，該處著火或有人靠近就隱藏。按實際開門、接管、手持與掉落狀態切換，沒有新增通關門檻。多人共用進度，CrewHud 把拿著書時的「拿汽水」改成「換回汽水」
- ReviewMissionHud 和 BookRescueSequence 放慢交友軟體訊息，開場從 12.65 秒延至 19.65 秒，保留跳過。最後一則書櫃線索在封鎖前有 3.8 秒，遊戲中男子各句設定 8.5 至 14 秒，動作及汽水交接不用等台詞播完
- 第一關太白粉從 24 加到 32，按原流量可連噴 10 秒，用完不回復。馬桶容量 120、流量每秒 3 不變，停止噴水後回補由每秒 1.2 提高到 2.4。Supply3 實測放開 3 秒後補回 6.16，持續扣扳機不回水，水量帳平衡
- ReviewWaterSmoke.BookRescue 和 SupplyChecks 加入目標、對話節奏、資源與換物檢查。Shelf3 測過書和汽水反覆交換、丟書再拿、交書結關。Waste3 對牆用光粉能顯示重來提示。用解壓版跑 ZipWalk，誤噴水兩次後救人用粉 18.40、剩 13.60，電腦還在燃燒時從五個方向靠近書櫃，取書交付，結局只觸發一次。ZipSoda 確認男子尚未滅火時的汽水提示。以上均 REVIEW_WATER_PASS
- 全程 -noaudio。隱藏視窗擷取曾在舊版與本機版 UnityPlayer 結束時出現 0xc0000005，改用獨立桌面實際渲染，BookDesktop1、ZipWalk 和錄影均正常退出。Crew3 用鍵盤與三個模擬手把席位，由 2P 走完整關，確認隊友共用的方向與拿書後的交接提示。看過單人 1280×720、1920×1080 及四人 1440×900 畫面。尚未用實體手把或請新玩家試玩
- Unity 6000.5.0b9 在獨立副本嘗試建置，因無有效授權退出 198。以 Unity 隨附 Roslyn 編譯原專案與相容版本，只有 CookingOilIncident 的三條既有 CS0414。沿用 v0.6.2 的 Windows x64 Mono 播放器（內部 0.4）和舊機器人眼睛相容修正。只更新 Assembly-CSharp.dll 和 VERSION.txt，場景、模型與素材未動。無提交或發布
- 產物在 `Builds/FirstHints`。Windows/FireRescue.exe 可直接執行，FireRescue-Guide-Windows-x64.zip 解壓後 236 檔逐一比對一致，SHA-256 `51e8f8bde14f12217a7e3f7be427a21a14a7d26eb9e608668b0ed04049b9e9a8`。Guide.mp4 是錄影專用副本自動操作第一關的完整無聲片段，1920×1080、30 fps、3751 幀，完整解碼通過。錄影工具未包含在試玩包

## 2026-12-30 v0.6.2 全螢幕畫質與第一關音樂

- 收錄上一筆本機版的原生解析度與主選單音樂調整。GameplayAudio 從本機 StreamingAssets 選擇一個 Level1.ogg、Level1.mp3 或 Level1.wav。交友軟體劇情結束後才淡入，暫停時留在原位，輸贏時淡出，重開及回選角釋放，沒有音檔時保留音效。只有音樂網頁連結，這次下載包沒有新增曲目
- 從暫存區匯出到 Builds/Publish062/Project。Unity 6000.5.0b9 缺有效授權，建置退出 198。沿用 v0.6.1 的 x64 Mono 播放器（內部 0.4），Unity 隨附 Roslyn 編譯專案版與含舊機器人眼睛修正的相容版，只有 CookingOilIncident 既有三個 CS0414 警告
- 全程 -noaudio，SilentOGG、SilentMP3、SilentWAV 用獨立的靜音測試檔查播放狀態、淡入、暫停、繼續、勝利和重開。Missing 測試無音檔。NativeToggle 檢查主選單、收藏冊、設定、選角、進關與重開，並測試 1280×720 視窗切回 2560×1440。未外放試聽，作者尚未確認
- 同一台螢幕用鍵鼠與三支模擬手把重播四人進屋。Previous 以 v0.6.1 的低解析度全螢幕設定輸出 1280×720，Current 未指定解析度，會回到 2560×1440。兩邊都打開入口、浴室和廚房門。看過畫面與對照圖。影片為無音訊左右對照，3840×1080、30 fps、802 幀，完整解碼通過
- Windows ZIP 解壓後 236 檔與打包前一致，與 v0.6.1 相比只有 Assembly-CSharp.dll 改變。Single 用解壓版走到交書結關，REVIEW_WATER_PASS。ZIP SHA-256 `00b366856ba834e3c3ed426490939ef984df08ad2281b2a276daf3e73c31e1e7`

## 2026-12-29 全螢幕原生解析度與主選單音樂（v0.6.1 本機試玩版）

- 從 4bd8c76 的 Windows 播放器重現。2560×1440 螢幕上的 FullScreenWindow 記住了 1280×720，Unity 回報的 currentResolution 和第一關相機也是 1280×720。原本的全螢幕開關只切顯示模式，主選單合成另固定在 1600×900
- FireRescueMainMenu 改讀 mainWindowDisplayInfo，啟動與切入全螢幕都使用所在螢幕的解析度。切回視窗保留原尺寸，未指定時用 1280×720 並限制在工作區。尊重命令列指定的尺寸。TitleArtwork、前導字幕玻璃、主選單和選角卡片依 16:9 內容區重建畫布，保留原圖與版面
- ThemeMusic 改由主選單持有。開場、設定、收藏冊、選角和第一關不播主題曲，返回主選單才淡入。ReviewMissionHud 僅套用總音量，GameplayAudio 保留音效與通關短音樂，拿掉跨場景主題曲及它的勝利降音量邏輯。未加新關卡 BGM
- Builds/DisplayMusic061 的 Before、Fixed720 和 NaturalToggle 分別記錄舊版、指定尺寸與重新啟動。這台電腦的全螢幕已記為 2560×1440，視窗仍為 1280×720。看過選單、第一關、16:10 視窗和四人選角。720p-vs-1440p.png 左側把舊截圖等比例放大，右側為新截圖相同位置
- 全程 -noaudio，核對音源狀態，未外放試聽。測過完整開場與跳過、選單來回、暫停、重玩、鍵鼠加三支模擬手把。沿用 v0.6.1 的 Windows x64 Mono 播放器與眼睛相容修正。專案與遊戲程式皆編譯成功，僅有原本 CookingOilIncident 的三個 CS0414。解壓後 236 個檔案一致，Single 交書一次結關，REVIEW_WATER_PASS
- 試玩位置 `Builds/DisplayMusic061/Windows/FireRescue.exe`，未發佈，畫面及聽感待作者確認

## 2026-12-29 v0.6.1 鍵鼠與手把同玩、火災收藏冊

- 在 v0.6.0 的 LocalPads 與 LocalPlayerInput 加入一組鍵鼠，保留四手把上限。鍵鼠先選角時保留選擇，手把先選時可按空白鍵加入。選角顯示鍵鼠玩家，全員準備後可用 Enter、☰ START 或點出發。各自移動、瞄準、接拔管和噴灑，保留斷線暫停
- 主選單與暫停選單共用 FireGuide。左頁對照普通火、油火、電器火的適用工具，列出電腦延燒與冰箱、電視的差異。右頁對照鍵鼠和手把。插畫原稿在 Tools/Art/fire-guide.svg，打包用 StreamingAssets/FireGuide.png
- 遊戲中按住 R 找補給，取消滑鼠側鍵，手把維持 LB。重來改到暫停或結算時按 R。暫停時 Tab 或 Y 打開收藏冊，關閉後留在暫停頁，翻閱時不接受重來
- 電腦桌兩邊的鏡像面重疊且部分法線朝內。用 Blender 在匯出副本清掉重疊面和兩片懸空底邊，重算法線，重匯 Desk.bytes。原始模型、貼圖與外框尺寸保留。桌體轉 180 度讓抽屜朝椅子。292 個三角面、438 條邊均成對，8 個頂面向上。桌面和鍵盤、螢幕、主機底部皆為 Y=0.61533，碰撞範圍未改
- Builds/Publish061 由 Git 暫存區匯出 Assets、Packages、ProjectSettings。Unity 6000.5.0b9 缺有效 Editor 授權，建置退出 198。沿用已發布的 x64 Mono 播放器（內部 0.4），用 Unity 隨附 Roslyn 編譯專案及播放器相容版，後者保留舊機器人眼睛的修正。兩者只有 CookingOilIncident 既有的三個 CS0414 警告
- 全部測試加 -noaudio。PadFirstFinal、KeyFirstFinal、WindowsFinal、PadsFinal 及 GuideFinal 涵蓋兩種加入順序、選角鎖定、滑鼠出發、同時噴水、單獨拔管、斷線、重開、查冊、側鍵停用與 R 按放。Windows 輸入訊息送到獨立遊戲視窗，手把以模擬輸入測試，測試程式未打包
- 下載包在本機解壓後比對 236 個檔案均相同。Single 用解壓版跑單人流程，RouteFinal 用另一份測試玩家版讓 2P 鍵鼠槽走通雙人流程，皆交書一次結關並輸出 REVIEW_WATER_PASS
- 看過收藏冊、四人選角、補給高亮及電腦桌近景。Film 為遊戲畫面直接錄製的 1920×1080、60 fps、1515 幀無聲影片，鍵鼠和三支模擬手把分頭打開浴室與廚房門。影片完整解碼無誤。實體手把合玩與作者畫面確認待補
- Windows ZIP SHA-256 `1cb238802df9ca59552401e21e6856bbac2f9eb3b2e7e10e4c4684b691825449`

## 2026-12-29 v0.6.0 同機多人預覽版

- 以 v0.5.1 為基準，收錄同機合作、多人選角與提示、手把斷線暫停、玫瑰雕像和電腦主機。README 與 GitHub Release 共用操作表、選角截圖和四人操作影片
- 從 Git 暫存區匯出 Assets、Packages、ProjectSettings，確認啟用 MainMenu 與 FirstReview1027。Unity 6000.5.0b9 執行 -buildWindows64Player 因缺少有效 Editor 授權退出 198，未產生新播放器
- Builds/Publish060 使用 v0.5.1 的 Windows x64 Mono 播放器（內部 0.4）和這次的 StreamingAssets。以 Unity 隨附 Roslyn 分別編譯原始碼與相容舊播放器的版本，後者補回 Robot.prefab 的眼睛位置與縮放。兩次都只有 CookingOilIncident 既有的三個 CS0414 警告
- ZIP 排除符號和測試程式，解壓後逐檔核對 235 個檔案，靜音執行 --verify-water --no-capture 通關。另用獨立副本模擬四支手把同時噴水、斷線、重開、返回選角及 2P 交書。紀錄在 Single/results.txt、CrewCheck/run.log、Route/results.txt。未接四支實體手把
- 操作影片取自遊戲，使用模擬手把輸入，無聲，1080p 60 fps。ZIP SHA-256 為 5365f97617a2731508bdaf11574e1329c29dc5411f3b5c0173382b3deedd1ff1

## 2026-12-29 同機多人 Liquid Glass 介面

- CrewSelection、CrewGlass 與 FireRescueMainMenu 沿用車庫底圖、四張角色插畫與玻璃折射。加入、換角、準備和取消會壓下再回彈。色彩跟著玩家編號移動，三張卡鎖定後收起選角箭頭，全員準備好才顯示 START 出發
- CrewHud、ReviewMissionHud、PickupContextView、HudGlass 與 LocalPlayerInput 集中排列玩家編號，閒置時淡出準星，接管、拔管等相同動作合併顯示。FirstLevelPause 顯示隊伍頭像、標出斷線者，接回手把後才能繼續
- 本機 Builds/CrewGlass/Windows/FireRescue.exe 沿用 12/28 試玩版播放器和資產，重編 C#。已確認包含 XInput、沒有測試輸入。未改關卡與音量，未發布
- 靜音測試用獨立的模擬手把版本。Test/edge.log 記錄四人同時加入、鎖角、未準備不能出發、退出與重新加入。Test/run.log 記錄斷線暫停、重接、四人同時噴射、重來與返回選角。浴室擁擠測試直接把四人放到馬桶旁
- Builds/CrewGlass/Single/results.txt 單人通關。Route/results.txt 用四人場的 2P 跑第一關，測試起點對齊大門並讀取 2P 氣流，交書只結算一次。已檢視 1024×768 選角、1280×720 浴室與結局、1920×1080 選角與斷線畫面
- Builds/CrewGlass/CrewGlass.mp4 為遊戲畫面，1080p、60 fps、15 秒、無聲。未接實體手把，四人操作手感與畫面仍待使用者確認

## 2026-12-28 主機與倉庫雕像

- 從 drive-download-20261228T153821Z-1-001.zip 的主機、雕像 .blend 匯出 Tower.bytes 和 Statue.bytes，保留內嵌貼圖。主機擺在螢幕左邊，沿用電腦起火事件
- FirstLevelFurniture 與 SupplyContents 把倉庫粉袋改成玫瑰雕像，底座顯示粉量。保留原補給點、接頭、容量、粉末噴射與滅火規則
- 本機 Builds/Dec28/Windows/FireRescue.exe 沿用四人試玩版播放器，重編程式。靜音檢查 level.png、statue.png、pc.png，補給測試見 supply.txt，確認半量、耗盡、重接不補充

## 2026-12-26 同機手把合作試玩

- Windows XInput 1–4 支，共用固定鏡頭。LocalPads 管理加入和選角，LocalCrew 建立各自的角色、工具與準星。未加入手把可沿用單人鍵鼠
- 任一人可進屋啟動劇情，積水、資源與任務共用，汽水和書各一份。有人倒下全隊重來
- 本機 Builds/Couch/Windows/FireRescue.exe 沿用 Publish051 的 0.4 播放器和資產，重編程式並保留舊播放器眼睛修正，未發布
- 靜音測試記錄在 Builds/Couch。Test/run.log 模擬四組輸入，檢查選角、四個模型、移動、暫停與同時接水噴射。Single/results.txt 單人通關。Route/Single/results.txt 四人場由 2P 走完全程，測試將 2P 對齊門中央、停用斷線暫停並讀取 2P 的氣流元件，交書只完成一次
- 已看選角、屋外與浴室截圖，四人擠在浴室時標記會重疊。未接實體手把，待四人確認瞄準、重連與難度

## 2026-12-16 v0.5.1 Windows 預覽版

- 主旋律預設增益由 0.42 改為 0.084，通關時降至 0.017，保留原本淡入淡出時間及主音量。開場沒有配樂，配音和音效增益不變。
- 專案版本 0.5.1。Unity 6000.5.0b9 批次建置因沒有有效 Editor 授權退出 198，沿用 0.4 播放器重編腳本並更新資產。Builds/Publish051 排除符號與 meta，ZIP 解壓比對 234 個檔案，靜音跑完第一關至交書一次通關。
- README 與 Release 共用配音、音效及操作說明，附上開場影片。ZIP SHA-256 為 3438f85af0b5f736cbadbf20900bf4e9093a63c248b3cd4bf089aa29d45ee5fb

## 2026-12-16 第一關音效與測試靜音

- GameplayAudio 使用 15 份素材。水柱混合噴霧與水滴，蒸汽只接收熱接觸產生的白煙，兩組嘶聲交替。殘水蒸發降低音量及頻率。火場共用燃燒底聲，另接上粉、汽水、延燒、門、接頭、訊息、封鎖、電腦、花瓣與通關音。
- 自動測試用 -noaudio 或 --verify-water 將 AudioListener 設為零，正常遊玩沿用玩家音量。測試時不外放或播放音訊預覽。
- Builds/GameSound/Windows 更新本機組件和資產。QA 版在觸發音源時檢查靜音，通關重播通過，14 種聲音皆觸發，花瓣及通關各一次。未做有聲混音驗收。

## 2026-12-16 開場完整音效

- OpeningStory 共用字幕時間軸，新增引擎 591857、輪胎 202577、飛出 185326、撞車 376874、金屬管 329305、爆管 69945、水流 556155、蟋蟀 101026、重擊 487858。取代開場合成撞擊，保留其他場景的 CreateHit。
- 靜音玩家完整觸發 22 次，重播時在引擎和警笛播放中跳過，開場音源歸零。Builds/Dub/FireRescue-Opening-Full.mp4 沿用開場畫面，按同一份時間表混音，離線試聽並抽查轉場，峰值 -2.0 dB。

## 2026-12-16 開場鳥鳴與警笛

- MorningBirds 取自 zehendrew 173695 的 0.65 至 3.05 秒。PassingSiren 取自 virtual_vibes 377435 的 0.29 至 6.39 秒，從「才怪」開始，雪人出聲前降低音量。
- 靜音測試記錄兩段環境音與八段配音，跳過後音源歸零。另輸出 Builds/Dub/FireRescue-Morning.mp4，離線試聽前九秒。

## 2026-12-16 開場角色配音

- OpeningStory 依字幕播放雪人、貓娘、隊長與民眾的短語音，雪人分三段，其餘保留原音調。六份單聲道 32 kHz PCM 放在 StreamingAssets/Prologue。撞車補撞擊音，主旋律從主選單開始。
- Builds/Dub 沿用 Windows 玩家更新組件與素材。靜音測試記錄八次觸發、主選單建立音樂物件及跳過後釋放音源。另以原開場畫面重混 33 秒無配樂 MP4，離線試聽，未開啟遊戲喇叭輸出。

## 2026-12-16 油男冰箱提示與拉環求婚

- 無糖汽水台詞後加入「想喝嗎？」滅火提示，保留十秒。潑水回話期間暫停冰箱訊息計時。白頭偕老後接拉環求婚，不更動交付時機。
- Builds/Proposal/Windows 為本機試玩版，Hint 靜音測試確認油男還在燃燒、汽水尚未交付時出現提示。待團隊確認文案。

## 2026-12-16 汽水用詞與測試靜音

- 遊戲對話、物品名、操作提示及 v0.5.0 公開文案統一寫「汽水」。保留原有物品 ID、先前紀錄與玩家提供的通關原片，改用沒有舊文字的封面。
- Builds/Soda050/Windows 跑完第一關交書，查看手持汽水提示，核對 ZIP 內 201 個檔案。自動試玩及擷取畫面一律加 -noaudio，正常遊玩音量不變。

## 2026-12-16 GitHub v0.5.0 預覽版

- 與 v0.4.2 比較，README 和 Release 共用下載、操作、第一關與其他改動。附上使用者 2 分 08 秒通關原片、主畫面短片與 Windows x64 ZIP。影片內的主畫面為錄影當時版本，分層動畫另見短片。
- Builds/TitleMotion/Windows 的正式腳本走完 ReleaseCheck，交書一次通關。沿用既有 0.4 Windows 播放器，未重新匯出 Unity 場景。Builds/Publish050 打包排除偵錯符號，逐檔比對 201 個檔案。未包含工作區的舊實驗、素材原稿和測試錄影。

## 2026-12-16 主畫面分層動畫

- 從主視覺_拆.psd 擷取街景、車輛、栓口、兩道水柱、栓體、前景水管與角色，搭配 1.png 標題。TitleArtwork 依原畫位置合成後交給選單玻璃效果，前導收尾改為暖色轉場。右側人物與水管共用一層，水珠取自原水花。
- Builds/TitleMotion/Take3 查看轉場、進場、設定、選角和返回。Title.mp4 為遊戲畫面另配 Theme.wav，完整解碼 312 幀。Windows 沿用玩家版更新素材及重編正式腳本，未重建 Editor 專案。待使用者確認。

## 2026-12-16 藍火用水提示

- 移除書櫃起火時的頭頂與操作提示，保留安全取書條件。水滴命中正在燃燒的電器火才顯示「電器火災不能用水撲滅」，最後一次命中後保留三秒。
- Builds/BlueWarning/Windows 沿用 Windows 玩家版更新腳本。Blue、View 以電視藍火測得水命中、火勢未減、提示出現及清除，普通沙發不觸發。已查看 View/blue-water-hud.png。Shelf 確認書櫃燃燒時不標示且不能取書，滅火後可取書交付。主視覺僅比對，未替換。

## 2026-12-16 消防栓設定圖示

- 重畫紅色消防栓雙手握白扳手的平面圖示，去除陰影和金屬反光，保留滑鼠移入動作、點擊範圍與 Esc。圖形來源在 ArtSource/Tools/build_settings_icon.ps1，輸出到 StreamingAssets/SettingsMascot.png。
- Builds/FlatMascot/Windows 沿用前版更新腳本和圖檔，Check 開場測試通過，已看 1024×576 第一關畫面，未另測點擊，造型待確認。

## 2026-12-16 心動配對網頁與主旋律

- 開場對話換成桌面瀏覽器，封鎖時顯示離線並替換輸入欄。設定簡化為白扳手。延長油男訊息，白頭偕老台詞改為玩家提供的版本，顯示 7.5 秒，不延後遞可樂。
- 主旋律 (2).aac 原始 16 kHz 單聲道 4.16 秒，兩遍間距 34909 樣本。第二遍末尾截斷，從第一遍交叉接回尾音，調整增益與均衡，輸出 StreamingAssets/Theme.wav。ThemeMusic 跨場景循環，跟隨主音量。
- Builds/Melody/Windows 沿用原 Windows 玩家版更新腳本與音檔。聽過原檔及兩輪循環，Probe 記錄主選單、關卡、返回選角與暫停時播放位置，兩次循環、單一音源與監聽器。已查看 Look 的對話、封鎖與白頭偕老畫面。Reply、Complete 兩條路線交書通過。待玩家確認音量及畫面。

## 2026-12-16 客廳動線、扳手設定與第一關通關影片

- 圓桌往右移，單椅放在大門左側，原位置盆栽移到門右。第一次擺放擋住玩家進門左轉，椅子再往南靠後恢復通行，保留碰撞。
- 任務書本去白邊並明確填入透明背景，太白粉袋改標「粉」，設定改消防栓雙手握大扳手。
- Builds/WrenchReview/Windows 使用現有 Windows 玩家版重編腳本。Entry、Route2、FinalRoute 通過，包含從門口繞往浴室、電腦仍燃燒時取書與一般通關。Clear 另用錄影副本以自動操作路線錄下第一關，已抽看開場、取粉、滅火、交書及花瓣結尾。FirstLevel.mp4 共 3465 幀，720p 30 fps，完整解碼通過，僅另配原撞擊聲。待使用者確認。

## 2026-12-16 砸電腦起火、白小咪與設定圖示

- 油男蓄力打向螢幕，撞擊後螢幕歪斜、裂開並迸出電火花，隔 0.21 秒冒藍火再拉遠鏡頭。跳過仍保留損壞與電腦火，玩家進屋才開始延燒與油男移動。
- 白小咪高潮分三拍放大字幕、震動與重音。設定圖示用消防栓角色搭白色齒輪。
- Builds/HydrantSettings 用現有 Windows 玩家版搭配重編腳本。SlamFinal、Entry、Skip、Route 通過，已查看重擊、起火與前導畫面。Computer.mp4 和 BaiXiaoMi.mp4 可完整解碼，音效用遊戲同源音檔另行對時，未聽測遊戲混音。待使用者確認。

## 2026-12-16 前導字幕與床尾玫瑰

- 移除油男請玩家拿《如何正常跟人說話》的台詞，交友訊息與頭上目標保留。OpeningStory 用字幕尺寸產生淡黃玻璃鏡片，文字留在折射層上方。床尾玫瑰繞垂直軸轉 180 度
- Builds/HoneyCaption/Test3 擷取前導單行、雙行、無字幕片段和跳過後的主畫面。Rose180 檢查床尾位置。試玩版在 Builds/HoneyCaption/Windows，沿用本機 0.4 玩家副本重編腳本

## 2026-12-16 玻璃按鈕、電腦仍起火時拿書、玫瑰結尾

- HudGlass 共用霧白底、亮邊與按下效果，離開用紅色，四張選角卡共用淡金選中色，設定齒輪改白色。前導及關卡對話可按空白鍵或點按鈕跳過
- BookRescueSequence 以救人後交出可樂及書櫃自身狀態判定拿書，電腦仍在燃燒也能交書。RoseFinale 從油男位置散出 800 片花瓣，落在地坪高度並保留到離開關卡
- Builds/GlassMenu/Test1 用暫時的選單測試腳本模擬空白鍵並擷取前導、主選單、設定及四張選角畫面。重編正式腳本後 Gear 檢查白齒輪，Standard 與 Finale 分別跑通熄滅電腦和保留電腦火的路線。後者先清理附近火格和書櫃，錄影只含關卡相機，不含 IMGUI。試玩版為 Builds/GlassMenu/Windows/FireRescue.exe，本機 0.4 玩家副本

## 2026-12-16 接管提示與臥室玫瑰

- ReviewMissionHud 在接管期間持續顯示 E 拔管，靠近可拿物件時合併拿取提示，粉用完時另列警告。FirstLevelFurniture 將戶外六朵玫瑰換成臥室床尾一朵，尺寸放大兩倍並減淡玻璃罩
- Builds/BedroomRose/Check2 通過水與粉供應測試，檢查遠離馬桶、拔管後、粉用完的畫面。沿用本機 0.4 玩家副本重編腳本，試玩檔在 Builds/BedroomRose/Windows

## 2026-12-16 右下操作提示

- ReviewMissionHud 將按鍵和情境提示移至右下，左下留給劇情。第一次按下時鍵帽下沉、回彈、整列淡出，面板隨剩餘項目收合。未按的操作保留，重新開始重設
- Builds/BookBadge/Hint7 使用 --verify-hints 模擬六種輸入並擷取玩家畫面。檢查暫停、長按、收合與最後一列消失，修正淡出時白色鍵帽殘留。Controls.mp4 是介面動畫演示，沒有操作實體裝置

## 2026-12-16 交書結尾、太白粉與氣流

- BookObjective 把方框換成紅書和黃書籤，交書翻成綠勾。RoseFinale 在交書後隱藏油男，以單一動態網格繪製 96 片翻轉的玫瑰花瓣，落下時顯示「恭喜你完成本作所有內容!」。開場封鎖訊息從 7.85 秒移至 8.35 秒
- FirefighterTools 沿用場景斧頭距離加長 35%，不變更命中半徑和遮擋。ObjectFire 和 ElementReaction 接受可樂氣流撲滅三類火，FireField 地面命中不留殘粉或濕地。SupplyContents 沿用原資源點和描邊對象，執行時改成紅封口的太白粉袋網格
- Builds/BookBadge/Windows/FireRescue.exe 使用 0.4 Windows 副本重編腳本。Limits 測到斧頭在掃掠距離 1.52 命中大門，三類火和地面反應通過，高處命中不會撲滅下方火格。SupplyFinal 檢查供給耗盡、回補與粉袋縮扁。保留舊模型和先前開啟的玩家版

## 2026-12-16 油男頭上的通關目標與容器存量

- BookObjective 在開場結束後持續跟著油男顯示「□ 把書交給油膩男子」，交付才改綠色勾。ReviewMissionHud 移除右上資源框、圖示和數字，完成提示縮窄以免遮住勾選文字
- SupplyContents 讀取各 FluidSource 的 RemainingFraction。水箱正面和馬桶內的水位隨供水與回補升降，粉袋逐漸收扁，可樂瓶身的深色液體及泡沫隨剩餘氣量降低。裝飾不參與碰撞，保留原模型、供給規則與操作鍵
- Builds/Containers/Tank2 在滿水、半滿、用完和斷管回補時比對模型與存量，粉袋從滿到半袋及用完也一致。Goal2 查看門口、移動、冰箱、交書畫面，原本過關玻璃框遮到部分文字，後續縮窄。正常視距下，瓶身較小且部分角度會被安全帽擋住
- 本機試玩移到 Builds/Containers/Windows/FireRescue.exe，避免覆蓋當時正在使用的 OilReply 玩家。沿用 Unity 6000.5.0b9 及 0.4 玩家副本，重編遊戲腳本，沒有修改關卡檔或發布

## 2026-12-16 書櫃拿書、Q 放下與 E 交換

- ShelfProbe 在 (3.58, 0.12, 2.88) 距書約 2.16 公尺，原本範圍 2.1 公尺找不到目標。PlayerCarryInteraction 只將書放寬到 2.55 公尺，沿用原本的遮擋檢查。BookRescueSequence 和 PickupContextView 在書房直接標出電腦、書櫃尚未熄滅或可拿取的狀態，手持書時收起地上可樂的浮動 E 提示
- ReviewMissionHud 右上角分列水、蘇打粉與可樂，顯示剩餘百分比、量條、使用和回補狀態，拿到書後加上交書提醒
- Builds/OilReply/ShelfRange 五個站位皆可辨識書，原本失敗站位一次 E 可換書並完成交付。ShelfHot 測過書櫃起火提示和其他家具仍燃燒時交書，SupplyRows 通過補給流程。看過 book-in-hand.png 中手上的書、地上的可樂與玻璃位置。隱藏錄影不包含 IMGUI 文字及圖示，排版待玩家確認。沿用本機 0.4 玩家重編腳本，未發布

## 2026-12-16 書櫃拿書、Q 放下與 E 交換

- Builds/OilReply/BookBefore 重現電腦、書櫃和地面藍火全滅後，床或電腦桌還在燒就拿不到書。BookRescueSequence 和 FurnitureIgnition 改看電腦本體及書櫃，其他火仍有危險，拿書不用先滅光整間房
- 第一關的 LocalPlayerInput 和 PlayerCarryInteraction 改用 Q 放下可樂或書，E 優先交書，其次拿取或交換，沒目標時保留手上物品。放下的物品留在玩家附近，撿回可樂延續原本剩餘量。空手時 E 仍可接管或拔管。ReviewMissionHud 和 PickupContextView 同步調整按鍵表及提示
- 油男送可樂後改說「這罐可樂開慢點喔，剛剛妳靠太近，我心跳把它搖過了」
- BookSwap 用第一關腳本走過 Q 放下、E 拿回、書與可樂雙向交換、暫停擋下 Q、留著其他家具火拿書及交書一次通關。測試用指令驅動，沒有人工按鍵或確認介面排版。試玩沿用 Builds/OilReply/Windows/FireRescue.exe 的 0.4 本機玩家，重編遊戲腳本，未發布

## 2026-12-16 進屋才起火，還原水火外觀

- 依最後的回饋撤回菱形、三角切面和圓弧火焰試作。FireAirflowFlameView、FireWaterArtView、WorldOutlineView 與這輪開始前 Builds/OilReply/Before 的副本逐檔相同。移除試作的 ToonEffects 和額外的渲染路徑，水束、飛濺、積水、紅橘藍火及牆後線框沿用原版。這輪的美術試作未採用
- BookRescueSequence 保留砸電腦及拉遠鏡頭，記住南門碰撞範圍。劈門後仍須角色中心跨過內緣才點燃電腦和油男。離屋後不重置。調正椅子與除草機，開頭對話點出電腦旁的書櫃。蘇打粉容量從 14 調為 24，潑到油男才會觸發兩段回話，連續噴灑不洗訊息
- FireField、WaterLabSurface 讓相鄰燃燒格慢慢蒸發地面水量並冒白煙。牆體阻隔熱傳，水乾後仍要有相鄰旺火才能重新點燃。FurnitureIgnition 依家具分類處理受熱、燃燒位置和時間。電視過熱會爆出一次電火花，先滅火可避免。只有書房的火影響拿書
- HudGlass 沿用選單玻璃材質處理齒輪、補給、操作表、撿取提示及完成提示。隱藏視窗的相機錄影能看到玻璃折射，IMGUI 沒有重繪，未確認最終文字和圖示疊合
- 本機試玩 Builds/OilReply/Windows/FireRescue.exe 沿用 FrontDoor 玩家副本及 Unity 6000.5.0b9 的編譯工具重編 Assembly-CSharp，內部版本 0.4。Editor 先前因授權不足回傳 198，這輪未從 Editor 重新打包。未修改場景、提交或發布
- GateFinal 在門外破門後等 20 秒，屋內維持無火，進門後能繞沙發到馬桶。StudyFinal 確認回到屋外仍繼續延燒。HotFinal 確認熱邊蒸發、冷地不冒煙和隔牆阻擋。GridFinal 確認電視起火只爆一次，TvEarly12 測過提早滅火。WasteFinal 確認亂噴耗盡後不能取得可樂
- Restored 與 OilFinal 兩條路線皆完成交書。一般路線用粉 12.32，兩次噴水加重油火後用粉 18.40。已看過門外、進屋、噴水、殘水、二氧化碳和交書畫面。RestoredRoute.mp4 從門外連續錄到交書，1024×576、15 fps，已完整解碼。水火回復後的畫面待玩家確認

## 2026-12-16 破門觸發、精簡操作提示與蘇打粉用量

- ReviewMissionHud 移除消防貓逐步提示和路線解答。門外只列 WASD、左右鍵、E 與滑鼠側鍵，側鍵以金色標出。破門後最多再留 5 秒，靠近補給時改用短操作提示。按住滑鼠側鍵仍會標金補給，並再次顯示按鍵表
- BookRescueSequence 讓男子留在電腦前，正門 door.001 被劈開才起身、推開椅子和走往冰箱。電腦藍火照常延燒。FurnitureIgnition 在椅子歸位後才用其落點計算受熱。刪除試冰與全身發熱兩句，喝可樂時改說「可樂我拿無糖的，有妳就夠甜了」，保留白頭偕老、邀請共飲與交書
- Builds/FrontDoor 的 Closer01、Aim01、Off01、Far01 實際扇形噴灑消耗 11.20、12.32、12.32、12.48。第一關啟動時把倉庫粉量由 80 設成 14，不回補，不改流速或傷害。Route06 從廚房走道用掉 12.32，剩 1.68，拿到可樂並交書通關
- 舊版搶粉測試一回廚房就對隔牆的男子噴，縮量後失敗。分成 Waste05 提早噴完無法拿可樂，以及 Rush05 側身等他走出遮擋再噴。後者可救人，但客廳已無安全回程。Supply02 耗盡後重接不補粉，Wait02 門外等約 19 秒仍無紅火。Sofa05 太早到冰箱，錯把新台詞還在顯示判成失敗，Sofa06 改查新台詞與粉滅沙發，完整路線另查台詞會收起
- 已看過 Hold06 門外等候、破門起身及 Route06 噴粉和交書畫面。Entry.mp4、Route.mp4 可完整解碼。隱藏模式不繪製 IMGUI，五列按鍵以微軟正黑體量測可放入，最終排版與容錯手感待玩家確認
- 試玩在 Builds/FrontDoor/Windows/FireRescue.exe。沿用 SlowSpread 本機玩家副本，以 Unity 6000.5.0b9 工具重編 Assembly-CSharp，內部版本仍為 0.4，未改場景或發布

## 2026-12-16 放慢第一關延燒，藍火從電腦往書櫃蔓延

- FireField 的逐格生長時間由 2.4 秒改為 3.2 秒，沙發傳熱和電腦藍火沿用同一節奏。FurnitureIgnition 同步放慢家具累積熱量和起火後的成長。保留油男步速、走過點火、滅火量、供應量和門的位置
- ComputerFireSpread 從電腦下方往桌前和兩側延伸，地面由 5 格擴為 8 格，靠書櫃一側也會延燒。保留椅子的位置與南側走道。開場砸電腦時只有電腦與男子起火，取得控制後才計算第一波
- Builds/SlowSpread 的 Before01 與 Grid02 都在正門外等待。取得控制後第 12 秒地面紅火由 50 格降為 37 格，第 16 秒由 90 格降為 71 格。Computer02 在 3.22、6.43、9.65、12.87、16.08 秒記到 1、2、4、7、8 格地面藍火。Cut02 撲熄第二格後，後方沒有繼續點火
- Grace02 慢 3 秒起步仍能接水，Rush02 先拿粉取得可樂時有 79 格紅火，當下與 5 秒後都沒有安全回書房的路。Sofa02 能用粉滅滿火沙發。Walk02 與 Route02 走完接水、清路、換粉、救人、可樂滅電腦與周圍藍火、取書、交書，清完書房剩 16.2 / 46 的可樂
- 已看過固定視距的延燒、入房、清完藍火畫面。Spread.mp4 左邊為上版，右邊為本版。Route.mp4 從電腦起火錄到交書，兩段都已完整解碼，不含 IMGUI，手感待玩家確認。主選單有總音量，未找到 BGM 音檔或播放程式，本輪未新增音樂
- 試玩在 Builds/SlowSpread/Windows/FireRescue.exe，沿用 BookDoor 的 Windows 玩家副本與 Unity 6000.5.0b9 編譯工具重編 Assembly-CSharp，內部版本 0.4。未改場景或發布

## 2026-12-16 下牆正門與交書結局

- 依手繪 Door 記號，FirstLevelFurniture 在第一關載入時把 door.001、把手與門板碰撞轉到下牆偏右，中心 x 4.50、z -5.87。沿用團隊的牆面與碰撞模型，各自切出門洞並封住舊右牆入口。盆栽移到電視與門之間。玩家站在門外正對門板，固定遊戲鏡頭不變。場景檔與原模型保留，非播放狀態下的編輯器仍會顯示舊門位
- 開場小芸接著油話回「好油喔，我宵夜都快吐出來了」，推薦《如何正常跟人說話》後封鎖。開場可按空白鍵略過。BookRescueSequence 清完書房藍火才開放拿書，放下可樂後 E 優先拿旁邊的書。帶書回冰箱旁，油男伸手接書，E 交付才過關。同步更新 ReviewWaterSmoke 和 Tools/Review-FirstLevel.ps1 的通關條件
- Builds/BookDoor 的 Film07、Book07 完成破門、接水、清路、換粉、救人、噴氣、取書與交書，重複按 E 僅完成一次。檢查相機射線可先碰門板、舊洞被牆擋住、劈門後兩側仍是牆。Grace06 等 3 秒出發仍接到水，Rush06 先拿粉得到可樂時有 91 格紅火，當下與再等 5 秒都找不到安全回書房的路。Supply06 補水與粉量測試通過
- 已看過正常視距的門板、把手、進屋、書櫃取書與男子接書畫面。BookRescue.mp4 從電腦起火錄到交書，影片可完整解碼。隱藏視窗和批次模式未繪製 IMGUI，影片不含訊息與通關字樣。五則訊息用 Windows 微軟正黑體量測可放入氣泡，遊戲中的文字排版與玩家體感仍待確認
- 本機試玩在 Builds/BookDoor/Windows/FireRescue.exe。沿用前次編輯器缺少授權時的做法，複製 GridFire 玩家版並用 Unity 6000.5.0b9 的工具重編 Assembly-CSharp，內部版本 0.4。未覆寫前版、未發布

## 2026-12-16 第一關逐格延燒與浴室路線

- 前版的點火只涵蓋部分走道，每隔 0.88 公尺落一次火，旁支只能延燒一圈且另外縮小。原場景最多畫 54 格，超過後依格子雜湊排序取捨，造成有火的地板沒有對應火焰
- BookRescueSequence 移除等玩家進門、指定橫向點火區和固定無火通道。油男步速從 2.03 改成 1.16，走出書房後每走進一格點一次普通火。正門保留在右下側，玩家從沙發下方往左再往上進浴室。消防貓提醒先清通往右上書房的路
- FireField 將第一關既有地面範圍重採樣為 27 × 27，每格約 0.63 公尺，沿用障礙與燃料遮罩。每格從兩成長到全滿約 2.4 秒，長滿才傳給上下左右，兩邊同時點到也不加速。未撲滅的地板火不再因等待自行耗盡。WaterLabSurface 以格心的實際水膜阻擋新火，滅火仍按汽化量扣水。其他關卡沿用舊規則
- FireAirflowFlameView 依本關可燃格數準備顯示物件，取消格間隨機尺寸。書房藍火保留桌前五格與門口空間，每格只有一朵主火，上一格長滿才點下一格，切斷後方不會繼續生成
- Builds/GridFire 的 Film08 從開場跑到通關，取得操作後約 6.6 秒接到水，先清書房門前和倉庫兩條通道，換粉救人後帶可樂回書房，過關剩 22.9 / 46。Grace08 晚 3 秒起步仍趕得上。Rush08 直接衝倉庫並追噴油男，取得可樂時有 91 格紅火，當下與再過 5 秒都找不到安全步行路線。沒有鎖倉庫或強制判敗，此測試只代表這條走法
- Grid08 不滅火時觀察 40 秒，地面火最多 155 格，每 2 秒檢查的有效火焰數與燃燒格數一致。Computer08、Cut08、Sofa08、Supply08 分別檢查藍火範圍、截斷延燒、滿火沙發用粉熄滅、補水與耗粉。已檢查相機畫面與影片解碼，未包含 IMGUI，玩家手感待確認
- 試玩在 Builds/GridFire/Windows/FireRescue.exe。Routes.mp4 左側先接水、右側先拿粉，WaterRoute.mp4 為完整通關。使用上回 Windows 玩家副本與 Unity 6000.5.0b9 的編譯工具重編 Assembly-CSharp，內部仍是 0.4。沿用前次授權受限的建置方式，這次未在編輯器整包重建，未改場景或發布

## 2026-12-16 第一關交友軟體、冰箱救人與手持可樂

- 開場在書房用交友軟體，油膩男子叫錯名字被封鎖，砸桌後電腦起藍火、男子起橘火。空白鍵可略過，鏡頭回到原本視角後從右下屋外操作。男子開關房門，等玩家進屋後跑到冰箱喝汽水，直到獲救都留在冰箱旁
- 移動距離決定沿途普通紅火，沙發和家具仍會受熱。對話不會觸發爆炸或延燒，地上不留油，冰箱不再額外起藍火
- 蘇打粉撲滅橘火後，男子說白頭偕老和共飲可樂的台詞並遞瓶。自動拔管，重新按右鍵由瓶口噴氣，手持時不可接管、拿斧或持有第二件物品。E 放下，再按 E 撿回原瓶，容量不重置。書房門仍關著時先放瓶再破門
- 這版將通關條件改為救人後清完書房的藍火，包含電腦附近的地面和著火家具。沒有取書、交書或清空全屋紅火的要求。保留舊場景的序列化欄位，未改動關卡檔與團隊模型
- 更新 ReviewWaterSmoke 與 Tools/Review-FirstLevel.ps1，讓測試從主選單載入第一關，調整破門、風線及完成條件。Builds/ColaWork/PlayerFinal19/results.txt 記錄完整路線，持瓶走到馬桶旁無法接管，丟下再撿回容量一致，書房清完餘 24.4 / 46。PlayerGas20 風線釋放、Test13 補水和耗粉、Test14 滿火沙發用粉熄滅通過。PlayerStudy18 發現舊玩家讀取冰箱欄位長度不合，保留舊欄位後 PlayerFinal19 與 PlayerGas20 無此警告
- 已檢查開場、著火、跑動、冰箱、噴水、噴粉、持瓶及書房的相機畫面。Builds/ColaWork/ColaRescue.mp4 是自動操作的遊戲相機回放，已完整解碼。背景錄製不含 IMGUI，對話框、容量與操作提示的排版及玩家手感還需試玩確認
- 試玩在 Builds/ColaWork/Windows/FireRescue.exe。Unity 6000.5.0b9 編輯器未取得有效授權，複製 EmberPreview Windows 播放器並重編一般入口的 Assembly-CSharp，內部版號沿用 0.4。未整包重建、未發布

## 2026-12-15 第一關無限時、家具引燃與救援表現

- FirstReviewMission、ReviewMissionHud 移除取書關倒數、逾時失敗與交書時限。ComputerFireSpread 限定桌前 5 點，移除門口火和阻擋碰撞。一般地板主火最多再傳一圈小火，男子折返不密集重複點火
- FurnitureIgnition 根據 16 件家具碰撞範圍、距離、遮擋及累積熱量引燃。每件每回合只引燃一次，可直接噴滅。桌角與螢幕分開，通關仍以救人交書為準，不要求清空家具火
- BookRescueManPose 調整受驚、步態、求救、喘氣與遞瓶動作。風線加深輪廓與亮芯，蘇打粉扇霧和碰撞粉塵加大。相同試跑路線沙發受粉後約 3.8 秒縮至 1.4 秒，水約 1.67 秒
- EmberTime 驗證三向蔓延、家具受熱、使命計時推過 120 秒仍可交書。EmberWater 水滅沙發通過。EmberFilm3 實際穿門、噴熄椅子、桌角、書櫃，取書與交付通過。檢查正常視距截圖，待使用者試玩
- Builds/EmberPreview/FireRescue.exe 為既有 Windows 玩家重編一般入口與程式，未整包重建、未發布。Builds/EmberRescue.mp4 為約 72 秒自動通關影片

## 2026-12-15 三向延燒與左側訊息

- 第一關普通地火只向畫面下、左、右傳熱。冰箱和電腦各自在有限區域內逐波尋找已連通的相鄰火點，沿用來源火種，冰箱藍火分支可用粉。油男身上橘火沿衣物展開，沿路點燃的是普通地板，保留用水開路
- 消防貓教學和油男訊息放左側。油男回座逐字傳訊，4 秒後頭上才顯示書本要求。結算仍會打勾
- 第一版左側近門火點會被門框擋住，移除該位置並讓玩家清門後走到門檻向左右噴。SignalWalk3 交書通關，SignalDirections、SignalCut、SignalWater 通過。檢視開場、傳訊中及請求出現畫面
- Builds/Signal.mp4（960×540，25 秒）及 Builds/SignalPreview/FireRescue.exe。Windows 舊播放器更新腳本，無發布，待玩家確認

## 2026-12-15 沙發與書房延燒、設定白底

- 開局錄影顯示原來沙發只有三個固定火苗，書房電腦搬到北牆後三處藍火相距過遠。現在沙發兩側逐步燒向坐墊與前方地面，保留後方通道，濕地與粉末能阻斷新火
- 書房以目前桌椅位置安排八處相連的電器火，約 9.2 秒抵達門口，提早清除中段可阻斷後續蔓延。桌椅換位需重看路徑。設定改白底並保留淡色頭像
- 舊水測試把沙發外 z=-3 的地面算成本體，拆成兩次噴射檢查。SpreadWater2、SpreadCut（直接對火點施加 CO2 測傳播）、SpreadWalk（實際噴射與交書）皆通過
- 檢視 960×540 畫面，Builds/FireSpread.mp4 開局 25 秒無操作。Builds/SpreadPreview/FireRescue.exe 沿用 Windows 播放器重新編譯正常入口，待玩家回饋

## 2026-12-15 選角與暫停選單

- Garage.jpg 使用提供的底圖，Crew.png 依參考重繪。四張圓角卡共用 MenuLiquidGlass，移除名字，畫面順序對應原模型 1、0、3、2
- 暫停面板兩側加淡色頭像。Windows 舊播放器重編腳本及加入素材，Builds/PortraitPreview/FireRescue.exe
- 960×540 逐張切換並檢查選角與第一關暫停畫面，未逐一進關檢查模型。移除測試流程後重新編譯，待使用者看過

## 2026-12-15 — 第一關庭院、家具動線與任務提示

- 新 ZIP 內 33 個檔案與原房子上色資料夾逐檔雜湊相同。17 個室內 Blender 模型沿用團隊素材，客廳及臥室木紋、浴室和廚房磁磚、草地與石板路由程式補上
- 電腦桌組和火源轉到北牆，椅子面向電腦，電視前放圓桌，兩桶靠牆並排。底部提示依接管、藍火、取書和交書狀態改變
- 原路線在門外滅電腦失敗，改成先清藍火、再進書房噴電腦。Builds/GardenSmoke3/results.txt 完成交書，微調浴室地板和提示後另看開局與延燒畫面。試玩入口 Builds/GardenPreview/FireRescue.exe

## 2026-12-15 — 前導劇情與第一關上色

- 依 Canva「炎隊(故事)」及七張原畫製作開場，Esc、空白鍵或跳過按鈕可略過，退出第一關直接回選角
- 以 Blender 5.1 從 12/15 的壓縮檔轉出 25 組模型，轉檔工具在 Tools/Art/export_first_level_furniture.py。第一關載入時替換模型並沿用原本互動點。MAN 使用四張內嵌貼圖和原骨架權重。電腦及椅腳缺外部貼圖，暫用灰色
- 北牆酒櫃與書房椅子各阻擋過一次回程，調整後 Builds/DecorSmoke3/results.txt 完成取書與交書。Windows 本機預覽 Builds/StoryPreview，沿用原玩家版更新程序集和 StreamingAssets

## 2026-12-15 — 機器人轉頭時的巨大黑圓

- 接水旋轉後重現黑圓。Robot Eye 1、2 間距約 20，依原始眼睛中心及尺寸校正 Robot.prefab 後間距回到 0.30。先前只量相對位移，漏查眼睛大小及與臉的距離
- 本機 Builds/GunTest 沿用 Windows 預覽版，載入時套用同一組眼睛位置和比例。檢查轉向停噴畫面後移除測試腳本並恢復選角

## 2026-12-15 — 第一關設定

- 點左上齒輪或按 Esc 暫停，返回繼續本局，重新開始重載第一關，退出回選角
- Windows 預覽版測試三個按鈕，重開回到 02:00。齒輪移至左上，避開右上汽水容量

## 2026-12-12 — 消防車庫選角

- 換成團隊提供的車庫插畫，四欄同時顯示四個消防員。可點角色卡或用左右箭頭循環選擇，選中的角色會放大並顯示外框。
- Unity Editor 授權仍無法完成正式建置。本機預覽沿用 v0.4.1 的 Windows 玩家版，重新編譯選角程式並載入新圖，實測卡片、箭頭、循環切換與進關造型。[實機畫面](../Builds/SelectionGarage/Selection.jpg)
- 打包該預覽作為 v0.4.2 GitHub 測試版，沿用內部版本 0.4。[Windows x64 預覽版](https://github.com/xin-hw/Enjo-Fire-Brigade/releases/tag/v0.4.2)

## 2026-12-12 — v0.4.1 GitHub 測試版

- Windows ZIP 使用已完成眼睛修正與出水回放的玩家版。重新建置時 Unity Editor 授權驗證失敗，執行檔保留內部版本 0.4，GitHub 發佈版本為 v0.4.1。

## 2026-12-09 — 機器人眼睛跟隨頭骨

- 修正眼睛在持槍時浮出臉側。用原始眼睛網格與 UV，在 Unity prefab 將兩眼固定於頭骨，轉頭和持槍共用同一個頭部動作。
- Windows v0.4 建置與出水回放通過，眼睛相對頭骨的位移為零。已檢查固定鏡頭的站立和出水畫面。[試玩版](../Builds/RobotEyes/Windows-Fixed/FireRescue.exe) · [實機畫面](../Builds/RobotEyes/rigid-review/2-spray-15.png)

## 2026-12-09 — 噴槍握持姿勢

- 右手握後段、左手托槍身，手肘收低。頭部稍微後移，從固定鏡頭更容易看清噴口。噴射時角色前後錯步，噴槍沿槍管軸微幅轉動，槍口仍對準出水點。
- Windows v0.4 建置成功，四款模型都通過握持和實際出水測試。正常視距檢查了持槍、出水、碰撞和停噴。[試玩版](../Builds/NozzlePose/Windows/FireRescue.exe) · [實機影片](../Builds/NozzlePose/NozzlePose.mp4)

## 2026-12-09 — 四款角色模型與動作

- 換上團隊提供的消防員、消防貓女、機器人和凸鼻子模型，沿用各自的 UV 和骨架。油膩男子頭上原本的花瓣網格改紅。
- 依照角色座標對齊左右肢體。四款模型使用自己的骨長解算手腕與落腳位置，讓站立、走路、持斧和拿水槍時的姿勢跟上原本的遊戲動作。
- Windows v0.4 建置成功。四款動作測試通過，並用正常固定鏡頭檢查貓女和機器人。[試玩版](../Builds/ModelMotion/Windows/FireRescue.exe) · [實機影片](../Builds/ModelMotion/ModelMotion.mp4) · [驗證結果](../Builds/ModelMotion/verified/results.txt)

## 2026-12-09 — 選角與暫停試玩修正

- 第一關按 Esc 暫停倒數和遊戲操作，可繼續或結束本局返回選角。重新進關會開始新一局。
- 點選造型後，方向鍵從當前位置依畫面的左右及上下移動。使用遊戲原模型和材質輸出四款預覽，選到哪一款就顯示哪一款。
- Windows v0.4 建置完成。用滑鼠選深海藍後按右方向鍵與 Enter 選到森林綠，確認預覽和進關配色一致，也確認暫停、繼續、返回選角和重新進關。[試玩版](../Builds/PauseAndPreview/Windows/FireRescue.exe) · [選角畫面](../Builds/PauseAndPreview/Selection.jpg) · [暫停畫面](../Builds/PauseAndPreview/Pause.jpg)

## 2026-12-09 — 選角與油膩男子玫瑰

- 「開始遊玩」先進入選角。沿用開始畫面的插畫與透明膠囊，提供經典黃、火焰紅、深海藍、森林綠。確認後將配色帶入第一關，並記住上次選擇。
- 四款使用同一套角色骨架，替換外套與頭盔配色。油膩男子的玫瑰花瓣與花心改為更明顯的紅色。
- Windows v0.4 建置成功，四種配色各自進入第一關的自動驗證通過。已檢查選角與固定視角下的遊戲畫面，使用者驗收待確認。[試玩版](../Builds/SkinSelect/Windows/FireRescue.exe) · [選角畫面](../Builds/SkinSelect/verified/select-2.png) · [驗證結果](../Builds/SkinSelect/verified/results.txt)

## 2026-12-09 — 主選單無色玻璃按鈕

- 去掉膠囊的藍色和乳白底，保留無色折射、薄邊高光和按壓回彈。首頁文字加細描邊，在插畫明暗交界仍能讀清楚。
- Windows v0.4 建置及自動回放通過，已檢查靜止、按壓與回彈的實機畫面。[試玩版](../Builds/MainMenuUntinted/Windows/FireRescue.exe) · [實機動圖](../Builds/MainMenuUntinted/ClearGlass.gif)

## 2026-12-09 — 書房家具擺位

- 雙人床轉 180 度移到固定視角的書房左上，床頭朝上方牆面。電腦移到桌後方，鍵盤置於正前方，兩者落在桌面且各自留有間距。電腦的藍火判定一併微調。
- Windows v0.4 建置成功。完整回放確認可用二氧化碳滅電腦火、進書房拿書並交書結關。已檢查固定視角的家具擺放，使用者驗收待確認。[試玩版](../Builds/StudyLayout/Windows/FireRescue.exe) · [固定視角畫面](../Builds/StudyLayout/review/01-start.png) · [驗證結果](../Builds/StudyLayout/review/results.txt)

## 2026-12-09 — 主選單 Liquid Glass

- 參考 Apple WWDC 的折射、邊緣高光與按壓回彈。在 Unity 讓玻璃直接取樣標題插畫，開始按鈕以深水藍區分，其餘降低白霧。按下時玻璃向接觸位置膨脹，底色與模糊同步減淡，放開後回彈。
- 首頁與設定頁共用玻璃與動態。滑鼠和鍵盤仍操作原本的三個功能，按鈕以靜止範圍處理點擊。
- Windows v0.4 建置通過。用玩家版自動觸發按壓，確認設定按鈕高度從 72 增至 88.53，再回到 72，可往返設定並進入第一關。已檢查正常視距的靜止、按壓和回彈畫面，使用者驗收待確認。[試玩版](../Builds/MainMenuGlass/Windows-Clear/FireRescue.exe) · [實機影片](../Builds/MainMenuGlass/LiquidGlass-Clear.mp4)

## 2026-12-08 — 開始畫面

- 使用團隊提供的 PDF 主視覺，左側放入「開始遊玩」「設定」「離開遊戲」三顆膠囊按鈕。主選單支援滑鼠及方向鍵與 Enter，畫面等比例縮放。
- 「設定」可調整總音量與切換全螢幕，並儲存選擇。一般 Windows 建置先開主選單，第一關驗收工具仍可直接啟動關卡。
- Windows v0.4 建置通過。驗證用玩家版直接觸發選單功能，確認進入第一關與正常退出，並擷取 16:9 和 4:3 的遊戲畫面。[試玩版](../Builds/MainMenu/Windows/FireRescue.exe) · [主選單](../Builds/MainMenu/captured/01-start.png) · [設定](../Builds/MainMenu/captured/03-adjusted-settings.png)

## 2026-12-08 — 第一關家具與角色素材

- 在第一關更新淋浴間與洗手台，將雙人床、電腦桌、電腦與鍵盤放進書房。保留原檔已有的底色，只替未上色的部件補色。電腦沿用原本的藍火目標，桌面與床加入碰撞。
- 匯入四個已綁骨架的消防員模型，放在場景的 `Team 1208 - Rigged alternatives`。第一關玩家仍使用既有動畫骨架。油膩男子肩前補上紅色玫瑰胸花，跟著骨架移動。
- 本機 Windows 玩家版維持 v0.4。[試玩版](../Builds/Art1208/Windows-Review/FireRescue.exe) · [建置紀錄](../Builds/Art1208/build-review.log)
- Windows 通關回放通過，確認可用二氧化碳滅電腦火、進書房拿書並交書結關。已檢查原固定視角畫面，玫瑰在油膩男子坐下時會被頭髮遮住一部分。使用者驗收待確認。[回放結果](../Builds/Art1208/release-review/results.txt) · [實機畫面](../Builds/Art1208/release-review/08-computer-out-hud.png)

## 2026-11-29 — 收攏汽水風線並放慢筆畫

- 呼應風線太散、太快的回饋。短線沿氣團已走過的路徑，以 0.68 倍時間進度取樣。筆畫間距縮小，外弧較晚成形，外弧的橫向位移縮為上一版的 0.56 倍。
- `GasFlow` 接進第一關驗收入口。兩版用同一段客廳掃射輸出並排影片，正常視距確認新版筆畫更集中，進入掃射和停噴的畫面都已檢查。[並排實機](../Builds/FirstLevelReview/20261129-174536-05a6a2/GasFlow/comparison.mp4) · [執行方法](Design/FIRST_LEVEL_REVIEW_WORKFLOW.md)
- v0.4 Windows 玩家版客廳重播與書房檢查通過。門口與兩處延燒點命中數為 37、26、22，電腦為 74，與上一版相同。確認藍火熄滅後可進房，使用者驗收待確認。[驗證報告](../Builds/FirstLevelReview/20261129-174536-05a6a2/review.json)

## 2026-11-29 — 汽水風線改成手繪短線與開口弧

- 參考使用者畫的風線。噴口前是錯落的青灰短線，離開噴口後部分向兩側漸漸彎成開口弧。筆畫跟著各自飛行的二氧化碳氣團，碰撞與停噴後會隨氣團消失。彎出去的筆畫使用既有遮擋查詢。
- v0.4 Windows 玩家版在相同固定視角跑書房前後對照。門口與兩處延燒點的二氧化碳命中數為 37、26、22，電腦為 74，和基準版相同。火焰會隨氣流偏移，清完藍火後可進房。[書房並排](../Builds/FirstLevelReview/20261129-155256-590573/StudyDoor/comparison.mp4) · [程式報告](../Builds/FirstLevelReview/20261129-155256-590573/review.json)
- 用 `--verify-gas-flow-view` 跑正常接汽水的流程，從客廳空地錄開始噴、掃過右側及停噴散去。兩段 MP4 已解碼，正常遊戲視距的畫面已檢查，使用者驗收待確認。[客廳風線](../Builds/FirstLevelReview/20261129-155256-590573/GasFlow/wind-sweep.mp4) · [Windows 試玩版](../Builds/FirstLevelReview/20261129-155256-590573/Windows/FireRescue.exe)

## 2026-11-27 — 同案例並排重播對照

- 第一關驗收入口新增 `-BaselinePlayer`，使用已驗證的 v0.4 玩家版作基準，只建置當前候選版。兩邊走相同案例，分別保留程式紀錄，版本與 `-ChangeSummary` 指定的差異寫在影片連結下方。[執行方法](Design/FIRST_LEVEL_REVIEW_WORKFLOW.md)
- 書房藍火封門以同版試跑，基準與候選都實際被藍火擋住、用汽水清掉火源，再走進書房。兩側程式測試通過，正常視距的三段實機畫面已檢查。另用長短不同的書房分段確認較早結束的一側會在該段最後畫面停留。使用者驗收待確認。[並排影片](../Builds/FirstLevelReview/20261127-180840-6286de/StudyDoor/comparison.mp4) · [影片說明](../Builds/FirstLevelReview/20261127-180840-6286de/comparison.md) · [驗證報告](../Builds/FirstLevelReview/20261127-180840-6286de/review.json)

## 2026-11-27 — 第一關建置與驗收工作流

- `Tools/Review-FirstLevel.ps1` 從專案讀取 Unity 版本，建置第一關一次，再依名稱跑指定案例。第一關的建置入口改讀實際遊戲版本，產出建置紀錄和版本資訊。[工作流](Design/FIRST_LEVEL_REVIEW_WORKFLOW.md)
- 本輪 Unity 6000.5.0b9 Windows x64 v0.4 玩家版驗證通過。用粉從回程站位熄滅沙發右扶手、劈門後被書房藍火擋住直到用二氧化碳清掉火源、在廚房牆角按 E 立即收管後穿門轉彎，另走完整關至交書結關。[報告](../Builds/FirstLevelReview/20261127-170449-d1abce/review.json)
- 三個指定案例的 MP4 已解碼檢查，並檢視正常固定視角下的開始、反應與結束。使用者驗收待確認。[沙發](../Builds/FirstLevelReview/20261127-170449-d1abce/Sofa/replay.mp4) · [書房](../Builds/FirstLevelReview/20261127-170449-d1abce/StudyDoor/replay.mp4) · [牆角](../Builds/FirstLevelReview/20261127-170449-d1abce/HoseCorner/replay.mp4)

## 2026-11-25 — v0.4 Windows 試玩版發佈

- v0.4 對應提交 `2e36e78`，已推送到 GitHub 的 `master`。README 與 Release 使用同一份說明，依 v0.3.1 列出操作、下載和玩法改動。[GitHub Release](https://github.com/xin-hw/Enjo-Fire-Brigade/releases/tag/v0.4)
- Unity 6000.5.0b9 建置 Windows x64。發佈前從 ZIP 解壓執行玩家版，確認版本 0.4，走通第一關至交書結關。[建置](../Logs/Release040/build.log) · [玩家版驗證](../Logs/Release040/verified-zip-player/results.txt)
- 使用者提供的通關影片完整內嵌在 README 和 Release，並附上原始 MP4。以未登入請求驗證兩頁的播放器、Windows ZIP 與原始影片下載。[播放檢查](../Logs/Release040/public-playback.json) · [發佈紀錄](../Logs/Release040/release-receipt.json)

## 2026-11-25 — 常駐容量圖示與沙發粉霧命中

- 水滴、蘇打粉袋、汽水瓶固定顯示在右上角，圖示由下往上填色表示剩餘量。未接管、拔管後及結關仍顯示，接管時在該來源下方加一條短線。馬桶補水時水滴旁出現上箭頭，汽水接點開放前顯示鎖頭。[容量驗證](../Logs/SofaCapacity1125/reserve-footprint-final/results.txt) · [拔管補水](../Logs/SofaCapacity1125/reserve-footprint-final/water-refilling-detached.png)
- 「把書交給油膩男子」從開場起常駐在男子頭上，保留無底板的方格和交書後的綠勾。對白在男子獲救、玩家靠近時出現。[浴室遠看](../Logs/SofaCapacity1125/route-footprint-final/02-returned-burning-hud.png) · [交書完成](../Logs/SofaCapacity1125/route-footprint-final/10-finished-hud.png)
- 從倉庫回到客廳後，用正常游標投影點右扶手重現粉先落地。舊版四秒內只有 24 個粉包打到沙發、95 個打到地板。單獨拉長射程時，同一角度先撞到男子。提高第一關粉霧初速和有效射程，再依瞄準距離選擇出射方向，讓較遠的粉束走稍高的實際拋物線。相同的四秒取樣得到 77 次沙發命中、19 次地板命中。[修改前](../Logs/SofaCapacity1125/click-before/sofa-clicks.txt) · [只調射程](../Logs/SofaCapacity1125/click-range/sofa-clicks.txt) · [調整後](../Logs/SofaCapacity1125/click-loft/sofa-clicks.txt)
- 沙發佔地的 44 個格子標記為無地火燃料，沙發本體火和附近地火各自反應。Windows 玩家版完整重播從相同回程站位持續瞄右扶手，單用粉把沙發熄滅，交書時沙發仍維持熄滅。另跑水熄沙發及油火遇水的反應檢查。[完整流程](../Logs/SofaCapacity1125/route-footprint-final/results.txt) · [水火反應](../Logs/SofaCapacity1125/water-footprint-final/results.txt)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 已建置，原固定視角確認容量、交書要求與沙發滅火，使用者驗收待確認。[本機試玩版](../Builds/SofaCapacity1125/Current/FireRescue.exe) · [實機片段](../Logs/SofaCapacity1125/sofa-capacity-in-level.gif) · [建置紀錄](../Logs/SofaCapacity1125/build-Current.log)

## 2026-11-25 — 男子交書提示、沙發滅火與書房藍火延燒

- 移除男子頭上對白與交書提示的黑色底板，改用深色文字加細淺色描邊。交書後方格打勾。正常固定視距已檢查對白、方格與交書完成的綠勾。[交書前](../Logs/StudyFire1125/complete-final/06-soda-and-request-hud.png) · [交書後](../Logs/StudyFire1125/complete-final/10-finished-hud.png)
- 完整重播先繞開沙發用水清路，保留沙發火的初始強度 2.25，再用蘇打粉實際命中 89 次熄滅沙發本體。另跑水滅沙發試驗，確認水命中仍會降火並冒出白蒸汽。[蘇打粉測試](../Logs/StudyFire1125/complete-final/results.txt) · [水測試](../Logs/StudyFire1125/sofa-water-final/results.txt)
- 男子坐下後，電腦由小藍火長大，每 2.8 秒往門口引燃一處，第三處約 8.4 秒後到達門檻。被牆遮擋的藍火沿用細線框並改成深藍。首輪有一處火靠右牆，門外實射打不到，調整至能從門外瞄準的延燒路線。[延燒測試](../Logs/StudyFire1125/spread-final/results.txt)
- 實際劈開書房門後持續往前，角色確實被門檻的藍火擋住。從門外用汽水的二氧化碳依序熄滅門檻、室內兩處藍火和電腦，角色便能走過門口取書，回沙發交書後結關。[完整流程](../Logs/StudyFire1125/complete-final/results.txt)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 已建置。固定視角實機重播已確認延燒、滅火與交書畫面，使用者驗收待確認。[試玩版](../Builds/StudyFire1125/FireRescue.exe) · [實機片段](../Logs/StudyFire1125/study-fire-in-level.gif) · [建置紀錄](../Logs/StudyFire1125/build-final.log)

## 2026-11-25 — 沙發起火點、男子救援反應與資源提示

- 舊版以實際水滴命中沙發後，沙發本體火勢為 0，座位前的開場地火仍為 1。移除座位前的重複開場點火，讓沙發本體成為開場起火點。玩家版確認水能熄滅沙發並冒蒸汽，原先的座位前火格維持熄滅。完整流程也檢查蘇打粉熄滅沙發、冰箱仍可延燒與交書結關。[修改前](../Logs/ResourceFocus1125/sofa-before/results.txt) · [水滅火](../Logs/ResourceFocus1125/sofa-water/results.txt) · [完整流程](../Logs/ResourceFocus1125/complete/results.txt)
- 男子身上起火時用實際火勢驅動抬手、縮身、轉頭與急步。熄滅後放下手、低頭吐氣，再伸手遞出汽水。實際蘇打粉命中後，重播取樣的左手高度下降 0.94 m，汽水接頭隨遞出動作開放。[救援動作](../Logs/ResourceFocus1125/resource-focus-in-level.gif) · [救援後](../Logs/ResourceFocus1125/complete/05-man-rescued-hud.png)
- 兩顆滑鼠側鍵都綁定按住顯示資源。按住約 0.40 秒漸入灰階，放開約 0.48 秒恢復色彩。金光沿用實體模型的深度遮擋，可用的馬桶、蘇打粉與汽水會亮起。畫面取樣確認救援前汽水金色像素為 0、開放後為 101，來源周圍之外沒有色彩殘留。Windows 玩家版用重播驗證按住與放開的漸變。桌面驗證視窗未取得前景焦點，實體側鍵操作待使用者試玩。[灰階取樣](../Logs/ResourceFocus1125/rendered-resource-colours.txt) · [汽水亮起](../Logs/ResourceFocus1125/complete/resource-ready-held.png)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 已建置。已檢查正常固定視角的火勢、救援動作與資源金光，完整走通第一關，使用者驗收待確認。[試玩版](../Builds/ResourceFocus1125/Current/FireRescue.exe) · [建置紀錄](../Logs/ResourceFocus1125/Current-build.log)

## 2026-11-25 — 冰箱延燒、家具靠牆與暫停收管動畫

- 沙發分兩次用實際噴射驗證，水能打到熄滅並冒白蒸汽，蘇打粉也能熄滅。冰箱燃燒時定期引燃前方仍有燃料的地板，沿用牆面阻隔及濕地的點火判定。完整重播抵達冰箱前記錄到 4 個由冰箱引燃的地面火格，熄滅冰箱後到結關沒有再由冰箱點火。[沙發水滅火](../Logs/FirstLevelTouchups1125/sofa-water/results.txt) · [完整流程](../Logs/FirstLevelTouchups1125/complete-final/results.txt)
- 淋浴間靠右後角，書櫃與書一起移到書房後牆，電腦靠右牆。量到淋浴間後側、書櫃後側與電腦右側各保留約 1.4、1.8 與 2.1 公分的碰撞間隙。玩家可在目前管長下走進原本的取書範圍，拿書時直接收起管線。男子頭上的方格及交書提示改為「把書交給油膩男子」，交書後顯示綠勾。[場景量測](../Logs/FirstLevelTouchups1125/build-final.log) · [拿書](../Logs/FirstLevelTouchups1125/complete-final/09-book-in-hand-hud.png) · [交書](../Logs/FirstLevelTouchups1125/complete-final/10-finished-hud.png)
- 第一關暫停水管收回動畫。拔管、拉脫或拿書時直接收起，立即釋放管節和接頭。廚房門角拔管後下一個繪製畫面即收起，角色可越過門角。10 公尺拉緊後仍會先限制移動，持續拉扯觸發一次脫開，來源停止供水，空中的 70 個水包仍沿軌跡飛行。[門角](../Logs/FirstLevelTouchups1125/corner-stow/results.txt) · [拉脫](../Logs/FirstLevelTouchups1125/taut-stow/results.txt)
- 容量已在右上角顯示。馬桶 120 單位，停噴後每秒補 1.2 單位，拔管後也會補水。蘇打粉 80 單位、汽水 46 單位，每輪各有固定存量。重播確認水和粉用空會停止噴射、馬桶補水後可再噴、粉等候及重新接管後仍是空量，二氧化碳命中電腦會扣除汽水存量。[容量驗證](../Logs/FirstLevelTouchups1125/reserve/results.txt) · [補水畫面](../Logs/FirstLevelTouchups1125/reserve/water-refilling.png)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 已建置，第一關交書結關仍剩 53 秒。已檢查正常視距的冰箱、沙發、牆角、家具和交書畫面，使用者驗收待確認。[本機試玩版](../Builds/FirstLevelTouchups1125/FireRescue.exe) · [實機片段](../Logs/FirstLevelTouchups1125/first-level-touchups.gif)

## 2026-11-25 — 廚房轉角收管、汽水與交書提示

- 第一關用馬桶放出 9.56 m 軟管，在廚房門口拔管後繞牆角。舊版有管節對折至 141.5 度及 0.083 m 的節間縫隙。收管時收窄 PhysX 關節的彎折範圍、提高阻尼，並讓接頭在進管遇阻減速時持續牽引。前一節靠到接頭且關節縫隙收合後，才捲入下一節。相同路線回收由 4.18 秒縮短至 3.40 秒，最大節間縫隙為 0.038 m。另用 10 m 拉緊、脫開一次、停止出水及完整收回確認接管流程。[修改前](../Logs/HoseCorner1125/corner-before/results.txt) · [轉角驗證](../Logs/HoseCorner1125/corner-verified/results.txt) · [拉脫驗證](../Logs/HoseCorner1125/taut-verified/results.txt) · [收管實機](../Logs/HoseCorner1125/corner-reel-in-level.gif)
- 男子放大 18%。量到原汽水模型的瓶身長軸橫放，重新按長軸轉正和縮放。瓶身由右手握住，喝汽水時朝嘴部傾斜，接頭定位到瓶蓋。原台詞移到男子頭上，下一行「拿一本書給我!」附方格，成功交書後變為綠色勾選。原視距擷取確認交書前方格內沒有綠色筆畫，交書後勾線留在方格內。[對話畫面](../Logs/HoseCorner1125/book-finish/06-soda-and-request-hud.png) · [交書畫面](../Logs/HoseCorner1125/book-finish/10-finished-hud.png)
- 倉庫來源顯示為蘇打粉。粉霧沿水平扇形飛行，中心較密。沙發和冰箱都能被蘇打粉命中並熄滅，電腦用汽水的二氧化碳熄滅。二氧化碳由在途氣流畫出收尖的曲線，實際命中會使電器藍火彎向氣流。第一關玩家版重播確認 72 次二氧化碳命中電腦，兩處粉霧命中、接汽水、取書和交書結關均通過。[完整流程](../Logs/HoseCorner1125/book-finish/results.txt) · [原視距實機片段](../Logs/HoseCorner1125/book-updates-in-level.gif)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 本機版已建置。已檢查原視距下收管、拿汽水、噴灑和交書勾選，使用者驗收待確認。[Windows 試玩版](../Builds/HoseCorner1125/Current/FireRescue.exe) · [建置紀錄](../Logs/HoseCorner1125/Current-build.log)

## 2026-11-25 — 第一關改為拿汽水與送書

- 第一關換上團隊提供的男子、汽水、書和書櫃。男子從起火的沙發起身，去冰箱拿汽水並沿途引燃地面。冰箱在他拿汽水時起火，右上房的方塊電腦在他回座喝汽水後起火。原本的布丁、油鍋和待救者已從這一關移除。
- 普通火用紅色，遇水縮小並在接觸處冒白蒸汽。男子身上的油火用橘色，遇水會變大並冒黑煙，須用太白粉。冰箱與電腦用藍火加白色電火花，二氧化碳的氣流線沿實際噴射方向移動，接觸時把火吹偏並熄滅。
- 玩家繞過沙發接馬桶水，噴出通往倉庫的路，換太白粉救男子。男子獲救後開放汽水接頭並開口要書。接汽水滅掉右上房的電腦後才可取書，靠近沙發按 E 交書即結關。
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 本機版建置成功。玩家版用實際移動、破門、接管和噴射重播至交書結關。測得 73 次二氧化碳命中電腦，確認太白粉命中冰箱時火勢未降低，積水帳目差額在 0.002 以內。轉接前一次短暫收管拉距警示，隨後正常收回並接上下一個來源。回程從沙發後方偏左避開擴散的地火，結關畫面剩 51 秒。[建置紀錄](../Logs/BookRescue1125/return-passage-build.log) · [流程驗證](../Logs/BookRescue1125/delivery-final/results.txt)
- 已檢查原視距、白地板與米色牆下的實機畫面，使用者驗收待確認。[本機試玩版](../Builds/BookRescue1125/FireRescue.exe) · [實機片段](../Logs/BookRescue1125/book-rescue-in-level.gif) · [結關畫面](../Logs/BookRescue1125/delivery-final/10-finished-hud.png)

## 2026-11-25 — 半透明粉霧、供應容量與描邊

- 蘇打粉改成沿實際飛行方向拉長、擴散的暖奶油色粉霧。命中表面後由撞擊位置揚起，停噴後餘霧逐漸散開。粉霧沿用原本的彈道及滅火判定。[原視距實機](../Logs/SupplyPreview1125/powder-in-level.gif)
- 來源各自保存已用掉的量。第一關馬桶容量 120、流量每秒 3，停噴後每秒補 1.2，拔管後照常補水。倉庫蘇打粉容量 80、流量每秒 3.2，用掉的量在同一輪關卡持續保留。右上角在靠近或連上來源時出現圖示、量條和百分比，用空時依來源顯示補水狀態或蘇打粉用完。[水量](../Logs/SupplyPreview1125/reserve-delivery/water-held.png) · [補水](../Logs/SupplyPreview1125/reserve-delivery/water-refilling.png) · [粉用完](../Logs/SupplyPreview1125/reserve-delivery/powder-empty.png)
- 描邊改用畫面像素距離估算線寬，沿物件本色加深。描線能辨識角色與後方水面的深度差，讓重疊時的頭盔輪廓接得起來。已在原視距與放大畫面核對明暗、接縫和牆後火線。[放大對照](../Logs/SupplyPreview1125/outline-comparison-5x.png)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 本機試玩版建置成功。供應測試確認歸零停止、接回後保留餘量、馬桶補水後能再噴，以及蘇打粉用完後等待或重新接管也維持空量。第一關重播完成救援，換粉前水剩 15.54，拔管前粉剩 17.55，最後的水量差額為零。已檢查 Windows 遊戲畫面，使用者驗收待確認。[試玩版](../Builds/SupplyPreview1125/FireRescue.exe) · [容量驗證](../Logs/SupplyPreview1125/reserve-delivery/results.txt) · [完整流程](../Logs/SupplyPreview1125/walkthrough-delivery/results.txt)

## 2026-11-25 — 牆前遮擋、外框白點與水火美術

- 固定鏡頭原先把較高的牆頂判成在角色前方，角色站在牆前時也會挖出一塊。現在先沿鏡頭的地面方向判斷牆的位置。同鏡頭 20 個牆前站位的誤改像素全歸零，角色確實被牆擋住時仍有局部退讓。[修改前](../Logs/HybridVfx1125/wall-before/front-14-cutaway.png) · [修改後](../Logs/HybridVfx1125/wall-final/front-14-cutaway.png) · [牆後](../Logs/HybridVfx1125/wall-final/behind-cutaway.png) · [取樣](../Logs/HybridVfx1125/wall-pixel-check.txt)
- 頭髮邊緣用多重取樣抗鋸齒收邊，原本的描線遮罩只看像素中心，讓部分白底留在髮緣與細線之間。遮罩改用相同的取樣數，依像素覆蓋比例把線接到輪廓。已比對原視距及十倍放大畫面，取樣確認髮緣白點被接起，髮束內部的色塊保留。關閉抗鋸齒、2x、4x 和縮回單取樣擷取目標均有驗證。[放大對照](../Logs/HybridVfx1125/outline-comparison-10x.png) · [取樣](../Logs/HybridVfx1125/outline-pixel-check.txt)
- 飛行水團沿實際水滴軌跡生成有厚度的網格，用曲面明暗和少量平面高光表現水形。碰撞的切向速度會帶動淺水波紋，停噴後由實際水深畫出水緣和色塊。普通火的曲面隨原有氣流彎曲，沿曲面帶出橘紅暗側和手繪亮芯，牆後仍畫細線。第一關以場景設定啟用這套效果。[固定視距實機片段](../Logs/HybridVfx1125/water-and-fire-in-level.gif) · [密集火區](../Logs/HybridVfx1125/walkthrough-outline/powder-014.png)
- Unity 6000.5.0b9／D3D11 Windows v0.3.1 本機版建置成功。玩家版確認地板水沒有蒸汽、水碰普通火會產生蒸汽、檯面積水與櫃下遮擋正確，並重播走通接水、換粉、滅油鍋、取布丁、破門與撤離。水火測試與完整流程的水量差額均為零。已檢查原視距下噴射、轉向、落水和停噴殘留的畫面，使用者驗收待確認。[本機試玩版](../Builds/HybridVfx1125/FireRescue.exe) · [水火驗證](../Logs/HybridVfx1125/art-outline/results.txt) · [完整流程](../Logs/HybridVfx1125/walkthrough-outline/results.txt)

## 2026-11-24 — v0.3.1 Windows 試玩版

- 公開比較左側使用 GitHub 已發布的 v0.3 玩家包，右側使用本輪的 v0.3.1 玩家包。兩邊錄製原相機下的噴水、收管與滅火，收管依各版實際脫開時刻對齊。影片畫面沒有另外加字，README 與 Release 使用同一份說明。[兩版對比](Validation/2026-11-24-v031/v030-v031-comparison.gif)
- v0.3.1 Windows x64 ZIP 以 Unity 6000.5.0b9 建置，解壓後在 D3D11 確認版本，第一關救援、積水與檯面、實體軟管拉脫和回收都通過。ZIP 共 37,139,693 bytes，SHA-256 為 `488afe9b9c2509c3d4b58dd53586015eb697084580c639e393a930207a5af130`。[GitHub Release](https://github.com/xin-hw/Enjo-Fire-Brigade/releases/tag/v0.3.1)

## 2026-11-24 — 牆後火焰改畫細外框

- 保留地面火和油鍋被牆遮住的實際形狀，改畫一個畫面像素寬的磚紅外輪廓。輪廓內看得見牆面，多簇火疊在一起時共用外緣。原視距取樣確認原先實色區域的 1,578 個像素都沒有再填色，油鍋與熄火後的顯示也通過。[上一版實色](../Logs/FireSilhouette1124/after/floor-on.png) · [同鏡頭線框](../Logs/FireContour1124/after/floor-on.png) · [取樣](../Logs/FireContour1124/pixel-checks.txt)
- 使用者看過本輪線框畫面後肯定效果，因此保留在第一關。Unity 6000.5.0b9／D3D11 Windows v0.3 已建置，已檢查實機畫面，接水到撤離的第一關重播通過。[試玩版](../Builds/FireContour1124/FireRescue.exe) · [實機片段](../Logs/FireContour1124/fire-contours-in-level.gif) · [流程驗證](../Logs/FireContour1124/windows/results.txt)

## 2026-11-24 — 牆後火焰改為單色剪影

- 第一關角色靠牆沿用原本的局部淡牆。地面火與油鍋只在火焰被牆蓋住的像素畫磚紅色剪影，剪影直接取實際火焰形狀。露出牆面的部分繼續用原火焰材質，牆段與地面灰燼維持完整的遮擋關係。[前版淡牆](../Logs/FireLighting1124/final/in-level.png) · [同鏡頭單色版](../Logs/FireSilhouette1124/after/floor-on.png)
- 實際畫面中，南牆只在五簇火的遮擋區新增 1,578 個同色像素。另測試前景物件遮住牆面、油鍋被牆遮住、全部熄火與角色貼牆的情況。熄火後畫面沒有剪影。[取樣](../Logs/FireSilhouette1124/pixel-checks.txt) · [角色淡牆](../Logs/FireSilhouette1124/after/player-cutaway.png)
- Unity 6000.5.0b9／D3D11 Windows v0.3 已建置，第一關接水、換粉、滅油鍋、取布丁及撤離的重播通過。已檢視原視距下的實機畫面，使用者畫面驗收待確認。[Windows 試玩版](../Builds/FireSilhouette1124/FireRescue.exe) · [實機片段](../Logs/FireSilhouette1124/fire-silhouettes-in-level.gif) · [流程驗證](../Logs/FireSilhouette1124/windows/results.txt)

## 2026-11-24 — 牆後火焰顯示與第一關打光

- 固定鏡頭下，南牆原本會完整遮住旁邊五簇正在燃燒的地面火。牆面現在也讀取實際顯示的火焰位置，局部讓出遮住地面火和油鍋的牆段，保留牆底邊界與實體碰撞。相同鏡頭的南牆範圍由零個可見火色像素增至 1,588 個。熄滅後測得牆段恢復，另用被遮住的油鍋驗證個別牆段。[修改前](../Logs/FireLighting1124/before/in-level.png) · [修改後](../Logs/FireLighting1124/final/in-level.png) · [取樣與定向驗證](../Logs/FireLighting1124/pixel-check.txt)
- 同場景試過不同主光角度與補光比例，選用較高的暖主光、偏冷的低強度補光和分方向環境光。陰影較短且較柔，白地板、米色牆和家具材質都能看出明暗。油鍋火亮時照亮附近檯面，熄滅時局部燈光跟著熄滅。[Lapsus Games 的燈光製作紀錄](https://unity.com/blog/how-to-create-atmospheric-environments-on-a-budget) · [熄滅後](../Logs/FireLighting1124/final/all-out.png)
- Unity 6000.5.0b9／D3D11 Windows v0.3 已建置。使用玩家版重播走通接馬桶水、換粉、滅油鍋、取布丁及撤離。已檢視固定鏡頭下的牆後火焰、積水、灰燼與蘇打粉實機畫面，使用者驗收待確認。[Windows 試玩版](../Builds/FireLighting1124/FireRescue.exe) · [實機片段](../Logs/FireLighting1124/fire-lighting-in-level.gif) · [流程驗證](../Logs/FireLighting1124/windows/results.txt)

## 2026-11-24 — 固定視角的牆面遮擋與布丁拾取

- 在第一關重現南側牆面遮到角色只剩頭盔。固定鏡頭現在會在角色投影周圍局部淡開前方牆面，保留牆底邊界，角色走開後牆面恢復實色。實際移動仍會在南牆前停止。[修改前畫面](../Logs/SightPickup1124/before/wall.png) · [遊玩片段](../Logs/SightPickup1124/wall-cutaway-in-level.gif) · [Windows 取樣](../Logs/SightPickup1124/windows-sight/sequence-00025.png)
- 布丁的平面拾取距離從 1.55 公尺加到 2.1 公尺，E 提示和拾取共用同一候選判定，交付距離維持 1.55 公尺。原本無遮擋也拿不到的兩個站位距離分別為 1.97 和 1.89 公尺，調整後兩處皆出現提示並成功拾取。隔牆、超出範圍和周圍仍有地面火的案例皆擋下拾取。[定向驗證](../Logs/SightPickup1124/after/results.txt)
- Unity 6000.5.0b9／D3D11 Windows v0.3 已建置。玩家版跑通接水、換粉、拿布丁、交付與救援，正常玩家迴圈的拉管回收也通過。已檢視原視距下角色靠牆與離牆的畫面，使用者驗收待確認。[試玩版](../Builds/SightPickup1124/FireRescue.exe) · [第一關流程](../Logs/SightPickup1124/windows/results.txt) · [玩家迴圈](../Logs/SightPickup1124/windows-sight/results.txt)

## 2026-11-24 — 火焰閃爍、灰燼、蘇打粉與收管

- 用第一關重現火苗大量跳位。燃燒從 54 格變 55 格時，舊做法移走 31 個原本顯示的火苗。改為固定的燃燒格排序，新火苗按燃燒強度長出。相同試驗中保留原本 54 個火苗裡的 53 個，火舌繼續隨氣流擺動。[重現](../Logs/FirePowder1124/flash-before/results.txt) · [修正後](../Logs/FirePowder1124/flash-after/results.txt)
- 火焰下方改為灰色灰燼，用固定的深淺灰塊和細碎屑表現。沿用實際燃燒區域，灰燼的高度及繪製順序都在地板水膜之下。同幀切換兩層，確認 184 個同時有灰燼與藍色積水的像素完全由水色覆蓋。[圖層取樣](../Logs/FirePowder1124/ash-layer-check.txt)
- 蘇打粉以奶油色粉團與深暖灰細線呈現，實際撞擊點出現短暫粉塵。原視距檢查從起噴、命中油鍋到停噴後散去。正常 Windows 玩家版已開啟並操作瞄準，使用者畫面驗收待確認。[原視距實機片段](../Logs/FirePowder1124/powder-in-level.gif)
- 調整 PhysX 接頭進管，無障礙時的最高持續進管速度由 3.67 m/s 到 7.11 m/s，10 m 直線回收由 3.06 秒到 1.66 秒。貼近牆與家具沿用標準速度，受阻或移動時使用較柔的拉力。第一關同路線脫開後回收由 3.10 秒到 2.35 秒。實測保留拉緊、脫開一次、停止供水及完全收回。[舊速對照](../Logs/FirePowder1124/native-control/results.txt) · [新速實機](../Logs/FirePowder1124/ash-native/results.txt) · [收管片段](../Logs/FirePowder1124/hose-in-level.gif)
- Unity 6000.5.0b9／D3D11 Windows v0.3 已建置。從馬桶取水、清路、換粉、熄滅油鍋、交付布丁及破門救援的玩家重播通過。另驗證冷地不冒蒸汽、噴水碰火及水量帳。[Windows 試玩版](../Builds/FirePowder1124/FireRescue.exe) · [完整流程](../Logs/FirePowder1124/ash-walkthrough/results.txt) · [水火驗證](../Logs/FirePowder1124/ash-art/results.txt)

## 2026-11-24 — 浴室配置與水火美術接入第一關

- 依配置圖把洗衣機放左上、淋浴間放右上、馬桶放左下、洗手台放右下。縮窄洗手台與馬桶的進深以留下中間走道。馬桶原供水元件與接頭一同移位，實測接管射線和軟管淨空。[浴室碰撞檢查](../Logs/BathFireWater1124/bath-geometry.txt)
- 第一關共用試作的畫法。水滴、水花和積水使用不透明藍色色塊和撞擊波紋，火舌依熱氣流偏轉並有紅橙外焰和金色內芯。地面熱區仍依實際燃燒格顯示。選擇性細描邊套在水火、角色、工具、軟管與水源，靠近可接水源顯示綠線。一般燃燒煙與碰水白蒸汽分別由燃燒和汽化觸發。
- 第一關使用真實牆、門和家具的碰撞體做氣流邊界。熱傳輸每步共用一次計算結果，火舌使用有上限的網格池。獨立試作的關門擋熱、開門傳熱、風向、煙、綠線和水量帳回歸通過。[試作回歸](../Logs/BathFireWater1124/lab-regression/results.txt)
- 固定鏡頭回看抓到廚房白色地板面層蓋住水色。水膜圖層貼到地板完成面上方，停噴後同位置取樣從白色改為可見的藍色水灘。[水膜取樣](../Logs/BathFireWater1124/floor-art-checks.txt)
- Unity 6000.5.0b9／D3D11 Windows v0.3 實跑通過從馬桶接水到換蘇打粉、交付布丁與 NPC 救援。定向驗證冷地板積水、碰火才冒白蒸汽、檯面真實碰撞以及水碰油鍋的錯誤反應。已檢視固定鏡頭下的浴室及水火起噴、掃射、接觸和停噴畫面，使用者驗收待確認。[Windows 試玩版](../Builds/BathFireWater1124/FireRescue.exe) · [配置畫面](../Logs/BathFireWater1124/walkthrough/layout.png) · [實機片段](../Logs/BathFireWater1124/fire-water-in-level.gif) · [流程驗證](../Logs/BathFireWater1124/walkthrough/results.txt) · [水火驗證](../Logs/BathFireWater1124/art/results.txt) · [檯面與油鍋驗證](../Logs/BathFireWater1124/counter/results.txt)

## 2026-11-24 — 第一關中央座位與固定鏡頭

- 依平面配置圖將沙發橫放於客廳中央、朝向南側，圓凳放在右前側。調整兩件模型的比例，保留實體碰撞及沙發西側往浴室的走道。
- 受困者改用第二版消防貓女。原布丁接收點移到新角色的手骨，沿用 Idle／Walk 驅動及受困者的任務設定。
- 第一關使用固定的正交俯視鏡頭。16:9 與 4:3 均涵蓋屋子、獨立倉庫與救援出口。Windows v0.3 通過從馬桶接水到交付布丁、NPC 撤離的流程，驗證鏡頭位置與角度、布丁手骨附著及世界尺寸。已檢視開場、交付與撤離畫面，使用者驗收待確認。[Windows 試玩版](../Builds/LivingRoom1124/FireRescue.exe) · [實機配置](../Logs/LivingRoom1124/windows/layout.png) · [流程驗證](../Logs/LivingRoom1124/windows/results.txt)
- 正常玩家迴圈的極限拉管、脫開與回收測試通過，最大重疊 0.0015 m。手動固定步進的同一探針在收管時量到地面重疊 0.0237 m，超過 0.020 m 門檻。舊配置的手動步進對照為 0.0038 m。[正常玩家迴圈](../Logs/LivingRoom1124/hose-native-loop/results.txt) · [手動步進](../Logs/LivingRoom1124/hose/results.txt) · [舊配置對照](../Logs/LivingRoom1124/hose-baseline/results.txt)

## 2026-11-24 — 第一關家具與第二版消防員

- 將沙發與圓凳擺在客廳，浴室加入洗手台、洗衣機與淋浴間，並換上新馬桶。新家具附對應的實體碰撞。九份團隊原檔保存在 `ArtSource/UserProvided/Team1124`，Unity 素材和 Prefab 在 `Assets/FireRescue/Art/UserProvided/Team1124`。
- 主角換成消防員第二版，沿用原繪貼圖、骨架、步態和工具動作。凸鼻子消防員、消防貓女第二版與機器人消防員各自做成有骨架及 Idle／Walk 的 Prefab，未上色的模型先配基礎材質。
- 實跑定位到淋浴間側板擋住馬桶互動。調整淋浴間、洗手台與洗衣機的配置，將新水箱接頭接到原供水座標，避免改變實體軟管在既有路線的拉扯。接管與管路淨空取樣通過。[接管檢查](../Logs/TeamAssets1124/connect-final.txt)
- Unity 6000.5.0b9／D3D11 驗證新主角走路、持槍及持斧，四款骨架皆能帶動模型。Windows v0.3 家具角色試玩版實跑通過接馬桶水、換粉滅油鍋、交付布丁及破門救援。已看過原視距下的家具、接管噴水與 NPC 撤離畫面，使用者畫面驗收待確認。[Windows 試玩版](../Builds/TeamAssets1124/FireRescue.exe) · [實機畫面](../Logs/TeamAssets1124/release-player/frame006.png) · [角色預覽](../Logs/TeamAssets1124/after-cast.png) · [流程驗證](../Logs/TeamAssets1124/release-player/results.txt)

## 2026-11-23 — 細化卡通水火

- 火的外焰加入長短不同的分岔，裡面有順著火舌走向的橙金色帶與小面積亮芯。參考火焰案例的明暗對比，在原視距分清外焰和內芯。[GDC 2025 火焰簡報](https://media.gdcvault.com/gdc2025/Slides/Hsieh_ChihYu_MathButMake.pdf)
- 水花加月牙形高光，積水依水量保有深淺色塊，向光處有淺色邊和幾道弧形反光。波紋選同位置當下最明顯的撞擊波峰，避免亮紋互相堆疊。[RiME 原作者的水效果](https://simont.artstation.com/projects/KOKkA4) · [Roystan 卡通水面圖](https://roystan.net/articles/toon-water/)
- 在同一幀切換材質擷取前後圖，檢視原視距下的火舌偏轉、碰水、掃射和積水。Unity 6000.5.0b9／D3D11 定向測試通過，[Windows 美術試玩版](../Builds/FireWaterArtReview/FireRescue.exe) 已建置並載入場景，更新後的美術待使用者驗收。[同幀前後對照](../Logs/FirePhysicsReview/art-polish/fire-water-art-comparison.png) · [完整實機片段](../Logs/FirePhysicsReview/art-polish/polished-fire-water.gif) · [驗證結果](../Logs/FirePhysicsReview/art-polish/results.txt)

## 2026-11-22 — 依物件底色描邊

- 依使用者喜歡的色塊方向延伸描邊。水取色盤加深成深藍，火取外焰色加深成深紅橙，角色、水管和道具取各自材質與貼圖的底色加深。統一使用一個畫面像素的實線，靠近可操作水源時換同寬綠線。
- Unity 6000.5.0b9／D3D11 定向測試通過。取樣確認飛行水滴與積水使用深藍，火使用深紅橙，頭髮是深棕，軟管依白布材質呈現灰線。火和水的填色以及場景牆門取樣區域零像素差異。已檢查原視距片段，更新後的描邊待使用者驗收。
- [Windows 材質描邊試玩版](../Builds/FirePigmentOutlineReview/FireRescue.exe) 已建置並載入場景。[實機片段](../Logs/FirePhysicsReview/pigment-outline/material-colored-outlines.gif) · [程式驗證](../Logs/FirePhysicsReview/pigment-outline/results.txt) · [像素檢查](../Logs/FirePhysicsReview/pigment-outline/material-outline-checks.txt)

## 2026-11-22 — 不透明水火色塊

- 獨立試玩場啟用不透明水火材質。水滴和水花用分層藍色，積水深淺取自實際水量，白色波紋由實際撞擊帶出。火舌用紅橙外焰和黃色內芯，形狀跟著熱氣流和燃燒強度。色塊遮罩也寫入深度，依場景遮擋繪製。
- 一個畫面像素的輪廓改為實色藍灰，靠近可操作水源時以原候選規則換綠色。原視距檢查了火舌偏轉、噴水接觸、掃射轉向與停噴留下的積水。取樣確認水、火與描邊為實色，場景牆門和地板的取樣區域零像素差異。
- Unity 6000.5.0b9／D3D11 定向測試通過，[Windows 色塊試玩版](../Builds/FireColorBlockReview/FireRescue.exe) 已建置並載入場景，使用者外觀驗收待確認。[實機片段](../Logs/FirePhysicsReview/color-blocks/cartoon-fire-water.gif) · [程式驗證](../Logs/FirePhysicsReview/color-blocks/results.txt) · [像素檢查](../Logs/FirePhysicsReview/color-blocks/opaque-palette-checks.txt)

## 2026-11-22 — 半透明描邊

- 一個畫面像素的輪廓改用深灰半透明混色。水滴、積水及火焰的輪廓也乘上材質本身的不透明度，在水滴變薄和火尖淡去時平滑減弱。靠近可操作水源時依既有候選換成綠線。
- Unity 6000.5.0b9／D3D11 定向測試通過，取樣確認火和積水的描邊比角色更淡，牆門與地板邊緣取樣區域零像素差異。已檢查原視距的噴水、接觸與停噴實機畫面，使用者畫面驗收待確認。
- [Windows 半透明描邊試玩版](../Builds/FireOutlineSoftReview/FireRescue.exe) 已建置並載入場景。[實機片段](../Logs/FirePhysicsReview/outline-soft/fire-and-water-soft-outline.gif) · [程式驗證](../Logs/FirePhysicsReview/outline-soft/results.txt) · [像素檢查](../Logs/FirePhysicsReview/outline-soft/outline-opacity-checks.txt)

## 2026-11-22 — 縮小描邊範圍並統一線寬

- 描邊只套用主角、工具、實體軟管、可操作水源、水與火。牆、門片、地板、檯面和純擺設使用原本的場景材質。角色模型、水和火寫入同一張可見輪廓遮罩，由相機畫出一個畫面像素的細線。綠色沿用黑線的輪廓寬度，依照現有接管候選切換。
- Unity 6000.5.0b9／D3D11 定向實跑通過。用相同時間點的實機畫面檢查，牆、門片、檯面與地板邊緣的取樣區域零像素差異，主角、火、水管和積水的取樣處各有一個全色描邊像素。馬桶改綠時 156 個變色像素皆落在原黑描邊位置。代理已檢視原視距片段，使用者畫面驗收待確認。
- [Windows 細描邊試玩版](../Builds/FireOutlineReview/FireRescue.exe) 已建置並實際載入場景。[無文字實機片段](../Logs/FirePhysicsReview/outline-uniform/fire-and-water-uniform-outline.gif) · [程式驗證](../Logs/FirePhysicsReview/outline-uniform/results.txt) · [像素檢查](../Logs/FirePhysicsReview/outline-uniform/rendered-outline-checks.txt)

## 2026-11-22 — 熱氣流與描邊試作

- 新增 `FirePhysicsReview.unity`，以原本水火測試場、角色模型、相機與照明驗收。普通地面火沿用 `FireField` 燃料與滅火，額外以固定時間步進計算熱量傳遞和浮升。真實牆門 Collider 約束傳熱，門打破後更新邊界。火舌各高度讀取流速改變輪廓，深色煙跟隨局部流場，水接觸的白蒸汽沿用既有水量反應。
- 主角、工具、實體軟管、牆門和道具使用細黑輪廓。火舌、在途水與積水依各自的透明遮罩描邊。水源沿用接管距離、遮擋與候選判定，玩家靠近時輪廓改綠，離開後回到黑色。
- Unity 6000.5.0b9／D3D11 定向實跑通過。驗證閉門擋熱與開門延燒、燃料耗盡、風向反轉、實際接管與噴水、積水留存與水量帳，以及靠近與離開時的描邊切換。代理已檢視原視距連續畫面。火舌仍可微調群聚輪廓，使用者畫面驗收待確認。[實機片段](../Logs/FirePhysicsReview/fire-and-outlines.gif) · [程式驗證](../Logs/FirePhysicsReview/results.txt)
- [獨立 Windows 試玩版](../Builds/FirePhysicsReview/FireRescue.exe) 已完成建置並載入場景，D3D11 與 PhysX 初始化通過。右鍵噴水，`1`、`2`、`3` 切換測試風向，`R` 重開試驗場。

## 2026-11-21 — v0.3 更新說明

- GitHub 版面先說明噴水的瞄準、碰撞和積水，以及水管改用物理引擎與收管動畫。火、布丁與室內模型列在最後的下版預計改善。[AGENTS.md](../AGENTS.md) 記錄往後撰寫 GitHub 更新說明的守則。

## 2026-11-21 — v0.3 試玩版命名與公開比較

- 目前玩家版命名為 v0.3，Windows ZIP 為 `Builds/FireRescue-v0.3-Windows-x64.zip`。解壓後確認版本 0.3，通過積水、蒸汽、檯面與實體收管，10 公尺回收實測 3.18 秒。
- GitHub README 比較 v0.2.1 與 v0.3。兩版皆以各自的第一關相機錄製，左側來自 v0.2.1 標籤的 Unity 場景，右側來自 v0.3 Windows 玩家版。影片為並排原畫面，版本與差異說明放在影片下方。[對比片段](Validation/2026-11-21-v03/v021-v03-comparison.gif) · [v0.3 下載](https://github.com/xin-hw/Enjo-Fire-Brigade/releases/tag/v0.3)

## 2026-11-21 — v0.2.7 加快收管

- 捲盤提高回收速度，快速移動或管身受阻時使用較柔和的牽引。Windows 玩家版原路線的 10 公尺收管由 8.90 秒縮短至 3.18 秒，前後版本畫面見 [收管對比](Validation/2026-11-21-fast-reel/reel-comparison.gif)。
- 解壓後的玩家版通過拉脫、回收和第一關救援。到倉庫後等 2.98 秒即可換源，交付布丁時剩 22.4 秒。代理檢查原視距連續畫面，使用者手感待試玩。
- [GitHub v0.2.7 試玩版](https://github.com/xin-hw/Enjo-Fire-Brigade/releases/tag/v0.2.7-prototype)。本機可攜包為 `Builds/FireRescue-v0.2.7-Windows-x64.zip`，驗證紀錄在 `Logs/Reel027/windows-hose-final`、`windows-rescue-final`。

## 2026-11-21 — v0.2.6 軟管實體化與第一關驗收

- 依試玩回饋處理管身不自然及提前卡住。第一關改用 Unity PhysX 管鏈。各節有剛體、關節、碰撞及摩擦，沿著重力、玩家移動和牆面接觸變形。10 公尺全展開並量到來源接頭拉力後才限制向外移動，持續施力才脫開。
- 拔除或脫開後，由角色端實際捲入管身。遇到門角會減速，材料抵達接頭才收進去。修正馬桶接管時管節出生在箱形碰撞體內、移動中管鏈失穩、失焦殘留拉扯及斧頭查詢命中自家軟管。物理解算採用 TGS 與 100Hz 步進，布丁期限仍為 120 秒。
- Windows v0.2.6 完整通過原關卡的拉管、回收、透明水、檯面、普通火蒸汽、油鍋反應與整關救援。玩家交付布丁時剩 17.3 秒，抵達出口外後再等 4.7 秒完成撤離。獨立場也通過切換與失去來源時的實體回收。第一關的 10 公尺管在已驗證路徑收回約 8.9 秒。
- 代理檢查正常視距的玩家版連續畫面，使用者試玩驗收待確認。玩家版位於 `Builds/Local-v0.2.6/FireRescue.exe`，可攜包位於 `Builds/FireRescue-v0.2.6-Windows-x64.zip`，細節見 [本輪驗證](Validation/2026-11-21-physx-hose/README.md)。

## 2026-11-20 — v0.2.5 表面水傳熱、粉末瞄準與回收接頭

- 先制定 `Docs/Design/PHYSICS_FINISH_2026-11-20.md` 的完成條件。實跑重現停噴六秒後仍有 6 單位水，遇到強度 0.65 的火兩秒後完全不反應。改為水滴／飛濺只把水量交給真實表面，再由靜止或流動水與實際火格傳熱；去除第一關落地時額外套用 0.9m 滅火範圍。水膜實際減量完整轉入蒸發帳，冷水持續保留，預燃熱不送入白蒸汽額度，真正燃燒接觸才出白蒸汽。
- 補齊薄牆穿過同一粗火格的遮擋，水格到火格中心使用實際物理查詢。單粗格與四細格同面積、同水量的蒸發均為 0.14222；多個預燃熱格合計蒸發 0.028444 單位水而仍無白蒸汽粒子。30／120Hz 水火耦合投入均為 6.00000、蒸發 0.10795、表面 5.89205，水量帳閉合。
- 整關進一步驗出蘇打粉固定仰角無法可靠處理近處火格。在採用新水系統的場景，粉末也由真實表面求出初始彈道，之後維持既有重力、阻力、射程與碰撞；出粉量及反應倍率不變，油鍋仍須使用蘇打粉。普通火只在實際粉末碰撞後受影響。
- 新增 15Hz 移動與快速轉向回收測試，抓到管端落後角色 1.860m。原因是回收接觸點本來已由自由接頭排到玩家，建路時卻再次反轉。保留正確順序後，49 次低頻可見管段檢查為零穿透、最大接頭誤差 0.0000m。原 10m 張力、放開、0.65s 脫開、1.3s 慢快慢回收及重接回歸亦通過。
- Windows x64／D3D11 v0.2.5 已重建並在玩家版通過表面傳熱、冷地板、白蒸汽、檯面、油鍋錯誤反應、管線及整關。此次在水階段保護相連的撤離走廊，再完成既有粉滅油鍋與布丁流程；交付時剩 27.0s，玩家抵達出口外後再等 4.9s 完成救援，完成事件一次。舊 266.5s 是未清撤離路而等燃料耗盡，本次差異不等同 NPC 速度修正。
- 第一關玩家版水模擬 CPU p95 0.318ms，峰值 201 主要水滴／75 飛濺；管身更新 p95 0.825ms。前者不含發射器、網格／貼圖更新及繪製，後者不含碰撞驗收與錄影；尚未量整機 GPU／FPS。場景檔 SHA256 維持 `A0426EC089414DCE09647A34BA75BC736FE3457F7DE89CC9F7A2B0FAC2696DC2`，保留既有關卡、模型、相機、光照、期限、管長、按鍵與其他未提交修改。
- 本機版 `Builds/Local-v0.2.5/FireRescue.exe`。玩家版原視距連續錄影、分項結果與限制見 `Docs/Validation/2026-11-20-physics-finish/README.md`，原始證據在 `Logs/Physics025/`。程式與玩家版驗證通過；代理已檢查實際畫面；使用者對本輪外觀及手感尚未接受。未提交或發布。

## 2026-11-20 — v0.2.4 管身碰撞、張力與自動收回

- 依使用者回報重現第一關水管穿模和拉緊前卡住。舊版在同一路徑的取樣中有 30 個畫面的可見管段碰到牆，權威路徑則維持清楚；首次長度提示時，可見管身的平面長度短於計長路徑約 25 公分。管身原本會把彎角攤平到地板，與接觸路徑產生落差。
- 第一關可見管身改為沿用實際繞角接觸點，每個彎角保留一個網格環；來源、接觸點與角色接頭共同計算 10 公尺三維長度。有餘量時保留小幅彎曲，拉緊時收直。固定家具也參與管線阻擋，粗碰撞膠囊會避開跨過牆角的弦線。嘗試強制降下牆角接觸點時，曾在 9.67 公尺碰到櫃邊而卡住，已移除該調整。
- 張力只在長度用盡且玩家繼續往外拉時累積，鬆開移動會解除。拉緊時轉向噴槍，角色可向最終接觸點補回接頭轉動所需的小幅位移；未通過牆面檢查的轉向維持上一個有效姿勢。
- 持續外拉約 0.65 秒後，來源端接頭脫開並停止供水，管身以約 1.3 秒的慢、快、慢節奏沿原路收回角色噴槍。回收時角色端繼續跟隨移動與轉向，空中的水繼續飛行、落地。回到同一來源能重新接管。
- Unity 6000.5.0b9／Windows x64／D3D11 的新版 v0.2.4 通過拉緊、放鬆、轉向、斷開、回收和重接。管身與計長路徑實測皆為 10.000 公尺，獨立查詢可見牆網格及原碰撞體均為零穿透管段。等長 0.25 秒區間的回收距離為 0.51／3.50／0.62 公尺。測試的管身 CPU 更新 p95 為 0.842 ms，未含畫面繪製、碰撞驗收與截圖。
- 玩家版水／檯面測試和命令式整關救援回歸通過，完整櫃體下方乾燥、水量帳閉合。NPC 此次仍等 266.5 秒才抵達出口，真人撤離節奏待驗收。已檢視正常遊戲視距的拉緊及回收連續畫面，使用者畫面接受待確認。
- 玩家版位於 `Builds/Local-v0.2.4/FireRescue.exe`，影片位於 `Docs/Validation/2026-11-20-hose-reel/taut-and-retract.gif`，驗證結果位於 `Logs/HoseReel024/final-player-hose`、`final-player-water` 和 `final-player-full`。第一關場景檔 SHA256 維持 `A0426EC089414DCE09647A34BA75BC736FE3457F7DE89CC9F7A2B0FAC2696DC2`。

## 2026-11-15 — v0.2.3 第一關水效與地面火光

- 用相同站位和火格重現灰塊，單獨關閉舊地面熱區渲染即消失，積水和火苗仍在。改由單一地面表面讀取燃燒格的強度與範圍，呈現邊緣柔化的暖橘火光與細碎餘燼。普通火熄滅後只留下積水，傷害判定、相機和關卡場景檔維持原樣。
- 在第一關原視距比對舊版和候選，調整透明水束的折射、破碎高光與短水片，讓水花的形狀隨實際入射方向、速度和反彈變化。受力較大時拆分少量飛濺，水量在各滴之間轉移。水灘保留底材與自然邊緣，漣漪只在有效撞擊附近出現並很快消散。開門時只重新檢查門口附近的積水連通格。
- Windows x64 v0.2.3 建置於 `Builds/Local-v0.2.3/FireRescue.exe`。D3D11 驗證冷地板無蒸汽、接觸普通火才出蒸汽、停噴後水落地、流理台積水、完整櫃體碰撞網格下方乾燥、油鍋遇水仍爆燃、水量帳閉合。整關腳本仍可完成，測試撤離等待為既有的 266.5 秒。真人遊玩與完整幀率量測仍待驗證。
- 獨立水場回歸確認水灘由兩區掃成一區、隔牆維持乾燥、停噴積水保留、30／120 Hz 投入與落地水量一致。該測試 CPU 步進與網格／貼圖更新的 p95 為 0.646 ms，未計入繪製和錄影。實拍對照和三段原視距過程在 `Docs/Validation/2026-11-15-water-finish/`，玩家版結果在 `Logs/WaterArt023/`。

## 2026-11-15 — 第一關整合透明水與可扯斷水管

- 使用者確認透明水試作後套用到 `FirstReview1027`。沿用右鍵瞄準與實際彈道，地板和流理台分開承接水量。普通火接觸水才產生短暫白蒸汽，油鍋仍由原本的反應接收者處理。以實際櫃體碰撞網格排除櫃底無法接觸的地板火格，避免布丁被櫃底火格持續鎖住。
- 水管維持 10 公尺及繞牆路徑，連續管體以既有 Verlet 節點變形，加入 24 段膠囊碰撞供動態道具接觸。到長度上限先擋住往外移動，放開即可解除張力，連續外拉約 0.65 秒後在槍口接頭脫開。管端回彈落地，來源停止供水，空中的水繼續飛行及落地。回到來源可以正常重接。
- Unity 6000.5.0b9 建置本機 Windows x64 v0.2.2，位置 `Builds/Local-v0.2.2/FireRescue.exe`。玩家版 D3D11 的斷管與流理台測試通過。檯面驗出 297 次真實碰撞、正下方地板維持乾燥，油鍋遇水爆燃一次。水量帳閉合。實際畫面以原遊戲視距檢視，錄影在 `Docs/Validation/2026-11-15-first-review-water/`。
- 第一關命令式走關通過，交付布丁時剩 58.4 秒，玩家破正門後在安全處等待火勢退去，NPC 走到原出口並只完成一次。此次路線的撤離等待約 266.5 秒，真人通關與撤離手感仍待驗收。工作紀錄與版本留在本機。

## 2026-11-14 — 試作水束與積水改為無色透明

- `WaterLab.shader` 改用中性透光與淡高光，套用到 WaterLab 和 WaterFireLab 共用的水束、水花與地板／檯面水膜。水膜保留底下材質顏色。
- Unity 6000.5.0b9／D3D11 的 `WaterLabValidation.BatchAim` 通過。已用原視距的白地板、米色牆檢視起噴、改瞄、停噴與殘留。錄影在 `Docs/Validation/2026-11-14-clear-water/clear-water.gif`。使用者畫面驗收待確認。

## 2026-11-14 — 右鍵指定落點與實際飛行時間

- 依使用者回饋調整試作的右鍵手感。按下時水從槍口出發，依落點距離選擇短飛行時間，使用既有重力、阻力和碰撞半徑反推出射速度。水束中心指向所選表面，周邊水滴保留散布。換方向只影響新發射的水滴，牆面仍會在途中攔截水滴。
- `WaterLabValidation.BatchAim` 的原視距錄影比較同一次按住右鍵時快速切換落點、停噴後水滴到達，以及檯面接觸。兩處地板與檯面到達時間分別為 0.183、0.317、0.433 秒，首個近落點接觸距游標 4.1 公分，其餘在 1 毫米內。牆面攔截、檯面下乾區和水量帳通過。
- 積水回歸通過。蒸汽回歸第一次沿用舊彈道的偏移瞄點，並在更大的油鍋受水劑量下提早停粉，兩項檢查失敗。驗證改為瞄準燃燒格本身，並延長油鍋的粉末噴射取樣，最後冷地板、大小火、隔牆、油鍋和粉末均通過。
- 本輪在 WaterLab 和 WaterFireLab 試作新手感。錄影在 `Docs/Validation/2026-11-14-water-aim/right-click-water-travel.gif`，測試紀錄在 `Logs/WaterLab/aim/results.txt`。使用者手感驗收待確認。

## 2026-11-14 — 水火接觸與白蒸汽試作

- 在 `WaterFireLab.unity` 沿用 A「集中但粗」18° 作為試作預設，並保留噴幅選擇。沿用原相機視距、白地板、米色牆及第一關油鍋、馬桶和蘇打粉來源。
- 落到普通火格的水份只對接觸格計算一次滅火，蒸發量從水量帳扣除，其餘沉積為水膜。飛濺只有在落地時處理自己攜帶的份量，水灘擴散只搬移水量。短命白灰色蒸汽來自蒸發份量，燃燒煙由既有火場效果呈現。油鍋仍由原本的接收者處理水爆燃與粉末滅火。
- Unity 6000.5.0b9／D3D11 的 `WaterLabValidation.BatchSteam` 通過。冷地板只有水花與積水，小火和大火逐步熄滅，蒸汽散去後仍有水膜。隔牆案例有 259 次實際牆面命中，背側火勢保持原強度。油鍋遇水爆燃一次，改用實際粉末噴射後，油鍋和普通火均熄滅。水量帳誤差低於 0.001 單位。第一關水流核心回歸 52 項通過。
- 實際檢視起噴、轉向、接觸、停噴與殘留。錄影在 `Docs/Validation/2026-11-14-water-steam/water-fire-steam.gif`，結果在 `Logs/WaterLab/steam/results.txt`。目前停在試作畫面驗收，使用者確認後進入第一關整合與救援流程驗證。

## 2026-11-10 — 同水量噴幅 A／B 選型

- `WaterLab` 的 Spray Width 提供 A「集中但粗」18° 與 B「較散較寬」34°。試作預設 A，開啟 Play 前可在 Water Lab 物件的 Inspector 選擇。兩者只調整水滴出射散布，流量、取樣數、重力、碰撞半徑、材質和水灘模型共用。
- Unity 6000.5.0b9／D3D11 跑 `WaterLabValidation.BatchCompareWidths` 得 `WATER_WIDTH_PASS`，exit 0。每次重載同一場景、同站位、同鏡頭與同瞄準腳本。各用水 9.000 單位、各發 728 個主水滴，水量帳閉合。B 的空中橫向 RMS 為 0.226 m，A 為 0.123 m。B 地板濕格 337、A 257；A 檯面留水 0.9153，B 0.6778。兩版都保有檯面水，櫃底與隔牆後側維持乾燥。
- 已檢視正常遊戲視距的同步起噴、掃射、停噴、檯面碰撞與水灘殘留。每版原始 166 幀在 `Logs/WaterLab/width-comparison`，並排錄影在 `Docs/Validation/2026-11-10-water-widths/spray-width-a-b.gif`。第一關與 WaterLab 場景檔雜湊均與本輪基準一致。
- 停在使用者選擇 A 或 B 的驗收點，下一輪以選定的噴幅試作水火蒸汽。

## 2026-11-10 — 獨立水滴與淺水灘試作（階段三）

- 新場景 `Assets/FireRescue/Scenes/WaterLab.unity` 沿用第一關消防員、噴槍、馬桶、正交尺寸 6 的相機與燈光。白地板、米色牆、檯面和隔牆以現有材質及簡單碰撞體組成。水滴和水膜為程序式 Mesh／Shader，這輪可用現有素材。
- 試作水源使用 120 單位起始水量記帳；每秒流量沿用馬桶水 3 單位。主束以有上限的球掃掠水滴飛行，水團從實際軌跡批次渲染。一次撞擊把劑量分給表面與在途飛濺；次級水滴落地再入帳，離開或失效的份量列排出。
- 地板與檯面各用獨立深度網格。水依水量差在可通行相鄰格之間轉移，保留薄膜。固定牆和櫃體腳印阻斷轉移，水膜也裁在可承接範圍。第一輪畫面水束偏細、格狀邊緣與亮紋明顯；第二輪在相同流量下加密束內取樣，水膜採平滑邊界及較淡的局部高光。
- Unity 6000.5.0b9／D3D11 定向 Play Mode `WATER_LAB_PASS`。兩灘分開後掃射合成連通水路；停止後水量保留。拔管／換斧後在途水繼續落完；檯面存水 1.526 單位，櫃底與牆後為零。30／120 Hz 各用水 6 單位且全部落地，重開時水量歸零。程式測試的主水滴峰值 114、次級峰值 53；輸入、碰撞與水表面更新的 CPU p95 為 0.523 ms（不含 GPU 渲染及錄影）。
- 已檢視白地米牆與正常視距的起噴、兩灘、掃向隔牆、檯面命中和停噴殘留。完整錄影在 `Docs/Validation/2026-11-10-water-lab/droplets-and-puddles.gif`，原始 361 幀與測試水量帳在 `Logs/WaterLab`。可開啟 WaterLab 按 Play，右鍵噴水，WASD 移動，E 拔管或接回；停止再 Play 可重置。
- 試作在獨立場景啟用，第一關場景 SHA-256 與階段二相同。共用噴射程式另跑第一關水流核心回歸，`PHYSICAL_WATER_PASS` 52 項通過。使用者行為驗收待確認；下一個驗收項目為同水量的兩種噴幅比較。

## 2026-11-10 — 第一關靜止朝向準星（階段二）

- 第一關開啟靜止朝準星。工具實際揮砍或噴射時，動作前先把角色根節點轉向準星；普通移動仍沿移動輸入轉向；放開移動並減速至 0.2 m/s 後，使用既有 Motor 平滑轉向。近身 0.55 m 與 2° 死區分別抑制準星跨過身體及小幅角度變化。已接水的噴槍待機與噴射使用同一個表面瞄準參考。
- 開關只寫入 `FirstReview1027` 的 LocalPlayerInput；移除新增欄位後場景 SHA-256 與階段一相同。歷史場景保留原本朝向模式。角色根節點繼續帶動行走／持握動畫、槍口與接頭，管線由原路徑約束更新。
- Unity 6000.5.0b9／D3D11 定向 Play Mode 驗證四向移動、減速、無按鍵轉向、死區、移動中揮斧與噴水、停噴水滴落完、工具／管線貼合、應用程式暫停與死亡後的輸入鎖定。廚房段用未接管角色驗走路與斧頭，浴室段就地接馬桶驗移動噴水。首次將接管角色直接移到廚房時，既有管線路由阻擋移動，調整驗證站位後再跑。
- 最終 `FACING_STAGE2_PASS`，35 項通過，exit 0。正常遊戲鏡頭共 96 幀，已檢視走路、鬆鍵轉向、移動揮斧及移動噴水到停噴。錄影在 `Docs/Validation/2026-11-10-character-facing/facing-playmode.gif`。持槍取樣中可見槍口與玩法槍口最大差 8.0 mm，管尾對準接頭，最大握點差 7.6 mm。定向結果在 `Logs/FacingQA/final/results.txt`。
- 使用者畫面驗收待確認。獨立水滴／積水試作與 Windows 玩家版留到後續階段。

## 2026-11-10 — 第一關廚房檯面實際命中修正（階段一）

- 在 Unity 6000.5.0b9／D3D11 用當前未提交內容的隔離快照跑 `FirstReview1027`。同一站位、同一檯面游標點，原本把游標投影至槍口平面，實射槍口高 0.955 m、主束初速 10 m/s、固定 18°、重力 16 m/s²、阻力 0.08、掃掠半徑 0.06 m。檯面高 0.950 m，主束先打到後牆的 1.215 m 高處，只有部分散射接觸檯面。油鍋游標點也被投影偏移，原先仍可能由散射觸發油鍋反應。
- 真實滑鼠噴水入口改以相機射線取得可見表面，僅供初始瞄準。用主束的低弧估算俯仰、補償碰撞半徑，並限制角度。實際命中仍由既有初速、重力、阻力、散布與掃掠判定。相同站位修後 10.74°，首擊檯面 `(-5.616, 0.950, -4.395)`，法向 `(0, 1, 0)`。
- 非凸網格的起始重疊改用碰撞分離或近距射線取回表面接觸，無法定位時仍擋住水滴。檯面水痕使用接觸高度，高處水滴不寫入下方地板火格。油鍋仍由原接收者處理水爆燃與蘇打粉反應。
- 定向 Play Mode `COUNTER_AIM_PASS`。地板普通火熄滅、正面實際阻擋、檯面與近接命中為正確高度、油鍋收到水並爆燃、牆後可見目標未收到水、停噴後在途水落完，以及蘇打粉反應入口仍能熄滅油鍋與普通火。原相機與白地米牆的 39 幀錄影在 `Docs/Validation/2026-11-10-counter-water/counter-to-pan.gif`，已檢視起噴、掃向油鍋、爆燃、停噴與暫時水痕。各案例座標及 Collider 在 `Logs/CounterQA/validated/results.txt`。
- 既有 `PhysicalWaterValidation.BatchRunCore` 首次被隔離編輯器啟動時的 Search 索引例外中斷。等待編輯器啟動完成後重跑，使用與工作區雜湊相同的正式 Runtime 檔，`PHYSICAL_WATER_PASS`、52 項通過、exit 0。結果在 `Logs/CounterQA/physical-water-core-recheck-results.txt`。
- 本輪以流理台問題為範圍，保留場景、模型與水源設定。靜止朝向、獨立水滴／積水試作及 Windows 玩家版留到後續階段。使用者畫面驗收尚未進行。

## 2026-11-10 — 彙整完整執行指令／新增檯面命中與靜止瞄準要求

- 依使用者最新截圖與要求撰寫 Docs/Design/FIRE_WATER_EXECUTION_BRIEF_2026-11-10.md，納入既定水滴→淺水灘→蒸汽計畫及各階段驗收／停點。
- 新優先事項：水噴不到廚房檯面需先重現，分辨彈道、瞄準、碰撞、反應與表面呈現；靜止時面向準星，普通移動仍朝移動方向、工具使用朝準星。靜態看到水平瞄準與固定來源仰角，只列調查線索，沒有宣稱根因。
- 本輪只寫指令與同步規劃文件，沒有程式／場景修改，沒有修復、測試、建置或發布。

## 2026-11-10 — 確定淺水灘／水滴束方向（計畫更新）

- 使用者選 A，不做房間水位上升：水滴累積成水灘、碰火有白煙，噴射不只單條管；「更閃」暫按更散／更粗理解。
- 計畫改為討論稿0.2，取代前稿單一道主水柱。未來要限水，先規劃同一份水量在來源、空中、積水、蒸發之間轉移；水珠是物理採樣，不強迫畫成一串獨立玻璃球。
- 下一個實作階段是獨立小水測試區，先驗證落地、合併、留下與阻擋，再做外觀／水火反應；本輪只改文件，沒有實作、建置或發布。

## 2026-11-10 — 水火體驗重整計畫（僅討論，未實作）

- 使用者指出目前水火呈現未達期待，要求先討論工作計畫。停止零碎外觀調整；確認先前19＋65項PASS僅代表程式契約，不代表使用者接受。
- 對照目前責任邊界：有彈道／碰撞／濕度計時，沒有可流動合併的積水體積狀態。新增 Docs/Design/WATER_FIRE_WORK_PLAN_2026-11-10.md，分目標確認、小水試作、外觀選型、水火蒸汽、回關卡、試玩交付，設三個使用者確認點。
- 待確認留水是淺水灘或房間水位上升。只修改計畫與上下文文件；沒有新程式／場景／套件／建置／發布。

## 2026-11-10 — 火／水視覺與接觸物理續修（本機未發布）

- 沿用既有 Unity 功能／MCP 工作流與驗證流程；沒安裝套件、沒操作使用者畫面。先比對實際舊渲染與案例紀錄，分工僅限火 Shader／鍋火呈現，主代理負責水、物理、diff 與執行驗證；保留所有舊未提交變更。
- 火根部與色彩層次微調，鍋火五舌比例有固定差異；第一版呈現出不自然水平斷層，審圖後移除，改局部非對稱侵蝕／向上消散。水補 UV seam、順流高光與真正的切線座標、低對比接觸弧與漸淡濕膜。沒有增加玻璃珠模型或大量粒子。
- 新 ApplyBallisticSurfaceImpact 區分法向動量和切向滑動，碰撞點推力／扭矩保留；SprayWallOcclusion 新增回傳真法向的相容 overload。劑量與粉水滅火不變，96 個次級飛濺上限，飛濺不重複滅火。碼審發現的高光座標混用已修。
- 最終原專案 D3D11：FireWaterPolishValidation 19 項、PhysicalWaterValidation 新回歸入口 65 項通過，兩者 exit 0；已檢視實際關卡與接觸測試圖／動畫取樣。詳細報告與各 48 幀 GIF：Docs/Validation/2026-11-09-fire-water-polish。工作跨日，保留開始日的證據路徑。
- Scene／ReviewWater／FireField／CookingOilIncident／FirefighterCartoonMotion 與本輪前 SHA 相同。沒改關卡規則、相機、動畫、10m管長、02:00。既有 Editor 警告不擴大處理。
- 原先開著 Editor 時曾使用 Temp 下副本；關閉 Editor 清掉該副本，最後已在原專案重跑，未依賴副本作交付。沒有建 Windows／WebGL 或發布、push、commit；舊玩家版不含這輪更新。不是完整流體或四人效能／人工全關驗收。

## 2026-11-01 — 噴槍／持斧與揮砍動作打磨（本機未發布）

- 使用者要求拿噴槍與斧頭的動作完成度更高。使用Unity動畫／功能流程，沿用程序式骨架與原團隊FBX，保持 gameplay state 與 View 分離；先以實際場景定位工具模型、短臂、持握與遊戲anchor，唯讀探索代理負責模型資料／限定審查，主代理負責修改、所有Unity執行與審圖。
- 初查兩段程式都寫斧頭，但實際scene中舊FirefighterToolsView已disabled，ReviewToolVisibility只做顯隱，排除雙寫主因，未改舊View。主因為actor-space握點與工具不貼合、揮砍時左腕跨軀幹不可達、手腕無持握方向、單一sin擺動缺乏階段。
- FirefighterCartoonMotion改工具局部腕點與掌向校準、姿勢權重平滑拿起／收回。噴槍雙手支撐、上身挺起.06m避開頸部、行走穩定持槍；實際噴射才有支撐與<1cm的受控視覺反作用，不改獨立噴嘴／管線入口。
- 斧頭採右手持柄、左手反向平衡，避免大頭短臂角色硬做不可達雙手握斧。曲線分蓄力／接觸（現有.45）／隨勢／回收，胸肩及頭部配合，仍沿用原.55s、一刀一次及按住連砍的Tools權威。足部distance-driven步態與移動速度不變，不拉骨骼scale。
- 首輪審圖調整噴槍握點與上身高度；保留baseline及first-pass。初次截圖未等顯隱LateUpdate導致工具未出現，之後修fixture逐幀等待，沒有把無工具圖片當完成證據。近景加入僅測試用補光；砍擊暫時目標只關Renderer不關碰撞，避免GIF只看到目標背板。
- 獨立審查與主代理均確認Initialize前Awake的spine初始化缺口，補Initialize重建basis；OnDisable還原rest、重啟清採樣。所有原模型／Scene／ToolsView保留，本輪runtime只改Motion，新增Editor驗證工具。
- 最終Unity6000.5.0b9／D3D11編譯、22項定點PASS，退出0；已檢視正面／側面與兩段48幀實際Unity動畫。移動握點最大.01881416m、可見槍口與判定差.004315734m、斧柄腕點最大.000005525m；實際工具單擊扣一次、連砍破門、啟停／重初始化、骨骼scale與判定anchor保留通過。Scene與舊ToolsView對本輪基準SHA相同。
- 證據Docs/Validation/2026-11-01-tool-motion/RESULT.md。未重跑真人整關／多人效能、未做正式手指握拳clip，未建Windows／WebGL、未commit／push／發布；舊玩家版仍不含本輪。後續以實際遊玩檢查所有轉向／極端牆角與新版角色材質下的閱讀性。

## 2026-11-01 — 牆頂提高至門頂（本機未發布）

- 使用者要求牆與門一樣高。只改 wall/Visual 的衍生 Mesh，從原頂高 .82m 提至四扇門最高頂 1.90m，與其餘門頂差小於6mm；牆底仍 .10m。
- 不拉伸整個Transform：保留上下35mm圓角，只延長中間直立段，所有XZ頂點、三角拓樸、牆厚及門洞不變。米色消光、.72m方形平接分格不變。新資產 Art/Procedural/ConnectedWalls/DoorHeightWall.asset，不覆寫原用戶模型或舊低牆Mesh。
- DoorHeightWallPolish.BatchApplyAndCheck 依門頂計算高度並窄遷移；363個既有MonoBehaviour／碰撞／Transform／Renderer序列化快照完全相同。相對本輪基準的Scene diff僅一行MeshFilter參照。
- Unity／D3D11編譯與13項定點PASS，實際看出生視角及門牆近景；出生點玩家仍可見。原火場／燒門五秒、02:00、10m管長沒有改動，不重跑整關難度。高牆貼近鏡頭側時可能比低牆更遮角色，沒有自行新增透明／隱藏牆規則。
- 證據 Docs/Validation/2026-11-01-door-height-wall；未做螢幕控制、Windows重建、commit／push／發布。Unity主場景Play是本輪更新，舊玩家版不包含它。

## 2026-11-01 — 自然延燒、五秒燒門與火場緊張感（本機未發布）

- 使用者要求門被火燒五秒消失、改善火視覺，並移除廚房限定與開局迅速燒滿。拆開門火接觸、火呈現兩個獨立實作範圍，主代理負責傳熱／場景／測試／實際 diff 與渲染整合；全程無螢幕控制、無套件變更。
- 移除 CookingOilIncident timed flood-fill 與 fast/slow 速度切換，只從油鍋旁單格點火，之後由 FireField 固定鄰格傳熱及燃料增強。保留舊隱藏欄位僅相容歷史場景，三個未用欄位警告有記錄，不壓制編譯錯誤。鍋邊復燃只作用曾燃燒過的局部格，不能藉熱源半徑在開局偷偷一次點滿。
- 室內五塊地面建立可燃域，牆／家具／戶外排除；傳熱用 FireSpreadBarrier 相鄰邊快取，沿用物理牆門遮擋。獨立審查抓到直接 ResetDamageState 可能留開門快取，補 StateChanged 同時涵蓋破壞與重置。
- 新 DoorFireExposure 只查門周圍真火格，連續五秒燒毀；斷火重算、停用不累積、遠火／懸空不算，斧頭三刀原規則保留。BurnDown 沿用同一次 Broken／碰撞停用／視覺隱藏，DoorBurnView 只做漸進焦黑 MPB。
- 火視覺強化紅外焰、金內核與向上流動；完整危險區合併 Mesh 解決 >512 格漏畫，火舌池上限仍512，煙／餘燼固定40。沒有逐格 Light、UI 警告、音效或改水效果。
- 首輪38項PASS仍不交差：實圖火苗像格狀小蠟燭，且現場地板板塊 .175m 細縫讓火停在門前，120秒只燒客廳。保留 first-pass，再改穩定 hash 約1/5、較高火柱／內核置中、較可見煙；補門檻半格接縫，真正牆門仍由幾何阻火。焦地再改連續世界雜訊，移除每格圓斑。
- 最終40項自然火定點PASS、65項水／管線回歸PASS，Unity退出0；實際看近景、全圖與動態幀。1200格壓力例每格有地面提示；無人滅火場景 5/30/60/120s 分別29/412/1044/1552格，120s四門燒毀、火進臥室。中途測試fixture誤用Awake已建的48池導致遠區選取檢查失敗，保留attempt報告，改成啟用前設定與場景同樣512池，未放寬正式上限。
- 本輪窄遷移保護46個既有玩法元件、24個碰撞序列化不變；火設定／新門火元件外不重建。02:00、10m、原團隊模型、白地米牆與水設定保留；相關證據在 Docs/Validation/2026-11-01-natural-fire。未重跑真人完整救援／多人效能，未建Windows／WebGL或發布；Builds/Latest與公開v0.2.1仍舊。

## 2026-11-01 — 相連方形牆、三道斧破門與兩分鐘（本機未發布）

- 使用者澄清三扇新增門都必須用消防斧破壞。啟用戶型內原有的前門 door.001、廁所門 door.003、廚房後門 door.004，沿用 BreakableDoor／BreakableDoorView 的三刀耐久、每刀單次命中及破壞後停用外觀／碰撞。原臥室門保留，未要求的獨立倉庫門不變；不另造門模型。
- 只把目前 FirstReview1027 場景的 deadlineSeconds 改為 120，HUD 使用既有分鐘格式。計時仍限制正常布丁交付，交付後停止倒數，NPC 實際抵達出口才完成；未改其他場景或 FirstReviewMission 原始碼。
- 牆改單一衍生 Visual：0.72m 方形正面分格、平接細縫，只有整體外緣 35mm 倒角，不把每格各自做成鼓起的圓角積木。保留白地、米牆、原戶型尺度、門洞與 full-height MeshCollider；新門碰撞加入既有噴射／管線遮擋清單。
- 審圖發現原 cutaway 自陰影三角暗紋；對照關閉 casting／receiving 後確定來源，最終只關閉新牆面的 receiveShadows，仍投射地面陰影。不是把整面牆隱藏。
- 原網格直接倒角被細碎窗檻壓到不足 0.1mm；取消 clamp 與 voxel 試作又擴大外框，均被 15mm 尺寸守衛拒絕。最終由原牆底輪廓重建乾淨衍生實體，外框約束避免門框斜角突出；沒有放寬尺寸守衛。程式與可編輯衍生 Blend 放 Procedural 分類，不覆寫 UserProvided 來源／GUID。
- Unity 6000.5.0b9／D3D11 最終 46 項定點 PASS：三道門實際工具三刀、完整門阻擋玩家／噴射／管線、破門後 CharacterController 穿過、NPC 等待及直接由正門逃出、120 秒到期／重載重置、牆 Shader 與倒角。已看真實 Unity 離線圖，沒有 UI／螢幕操作。
- 審查相對本輪場景基準的 diff，限三門、遮擋參照、牆 Visual／材質及倒數；原既有 40 個玩法元件及 21 個碰撞序列化資料不變。九份水火／管線保護 SHA 與上一輪相同，FirstReviewMission 原始碼與本輪基準相同。詳 Docs/Validation/2026-11-01-connected-walls/RESULT.md。
- 未重跑整關人工難度、未建 Windows／WebGL、未 commit／push／發布。Builds/Latest 與公開 v0.2.1 仍是舊包，本輪請開 FirstReview1027 場景按 Play；三道新門增加的路線時間仍需試玩。

## 2026-11-01 — 圓角方塊牆示意（未實作）

- 使用者要求現在牆壁改為圓角方形排列，先生成示意。本輪用內建image_gen，以目前真實關卡畫面為編輯參考，呈現暖米色消光單層方塊並排、細接縫及轉角特寫，保留白地板與原場景配置方向。
- 示意及完整提示保存在Docs/Art/Concepts/2026-11-01；與Codex原圖SHA相同。生成圖不是精準尺寸圖，牆厚與細節偏差不能成為實作戶型依據。
- 未匯入Assets、未改Unity／來源模型／場景／碰撞／玩法，未編譯／Play或發布。待使用者確認樣式後，再依原牆與門口淨寬處理模型替換。

## 2026-10-31 — 流動火舌／完整危險地面與油鍋爆燃呈現（本機未發布）

- 使用者要求依火焰研究實作。先產生兩組同場景、同強度、同視角的3.2秒真Unity小樣；3D候選在俯視仍像發光圓塊而淘汰，採半透明火舌。第一次整合31項PASS後，審圖仍見油鍋交叉紙片，保留first-integrated再改世界Y軸直立、只朝鏡頭Yaw的單片，根部不隨Pitch抬起。
- 新FireSurface／Resources/FlowingFire.shader供地面與油鍋共用。14頂點／12三角形火舌在GPU上升流動、捲曲、破碎消散；不再用整顆尖角物體跳動模擬燃燒。不新增貼圖、AI美術、黑煙、密集火星、點光源或套件。
- FirstRescueEffects保留稀疏交錯火苗，每個燃燒格仍畫完整危險地面；相鄰內邊不再畫框、只強調外邊界。格子身分綁定相位、小幅高度／位置差異固定不逐幀亂抽；受水變弱、熄滅移除與熱源復燃提示跟著真狀態。
- OilPanFireView改共用五片有界火舌，鍋口集中；只讀ExplosionAge呈現.55秒擴張／回落，粉末熄鍋即消失。ObjectFire、CookingOilIncident、FireField及所有劑量／傷害／布丁規則不改。
- 新FirePresentationValidation.BatchStudy／BatchRun。早期驗證GetInstanceID已被此Unity版棄用，改Mesh參照比較；首次整合抓到MaterialPropertyBlock不能在MonoBehaviour欄位建立，改Awake／EnsurePresentation，保留attempt-lifecycle及日誌，不壓錯誤。
- 最終火焰33項PASS、水／管線65項回歸PASS，兩程序退出0；無新C#／shader錯誤或runtime例外，28條既有Editor過時警告。凍結根節點及火勢仍有2,359像素流動；實際五秒首波179燃燒格／179提示／60組火苗；開／關View在3秒水粉／延燒輸入後狀態逐值相同。
- 已看實際廚房原視距與放大連續幀，保留兩段3.2秒GIF；第24／36幀以現有元素API測爆燃／熄鍋，不冒稱真人噴槍操作錄影。編碼器只增加count／width可選參數，舊水預設不改。水回歸獨立寫fire-presentation/water-regression，不覆蓋原水審圖資料。
- 10份保護SHA完全未變，沒有保存Scene或改模型／設定／套件；只新增呈現與Editor工具。詳Docs/Validation/2026-10-31-fire-presentation/RESULT.md。未建Windows／WebGL、未發布／推送，Builds/Latest與公開v0.2.1仍舊；整關人工難度與四人／GPU效能未驗收。

## 2026-10-31 — 火焰案例研究與呈現驗收規格（未實作）

- 使用者接受水流方向後要求接著研究火。本輪只做研究、唯讀程式核對與文件，不改火勢、傷害、爆燃、模型、場景或上一輪水流。
- 檢視Overcooked! 2官方篝火／俯視壁燈等8張畫面、Embr與Firefighting Simulator官方火場圖，閱讀Riot官方VFX可讀性文章與Unity序列動畫／Renderer文件。區分靜態觀察與本作動態設計，未聲稱觀看實機影片或知道商業遊戲內部實作；參考只存忽略Logs、不匯入Assets。
- 核對現有地面火由FirstRescueEffects呈現，油鍋由OilPanFireView呈現；不是歷史ObjectFireView。六邊尖端＋Standard實心材質／整體縮放是目前偏寶石的主要視覺原因，屬審圖判斷，不是新runtime故障。
- 建議先比較少量半透明向上流動火舌，以及3D頂端形變／溶解備選；保留每個燃燒格可見危險層，火星煙霧次要。訂出原視距、至少3秒動態、強弱火／整片火、三種元素反應及停用View不改玩法的驗收門檻。
- 詳Docs/Art/FIRE_CASE_STUDY_2026-10-31.md。本輪未編譯、Play、建置或發布；上一輪65項水測不當作火焰新版證據。下一步才做同鏡頭小樣，沒有先整關重建。

## 2026-10-31 — 先研究水流案例，再移除玻璃珠式散水（本機未發布）

- 使用者認為隨機水滴奇怪，要求多做案例研究再修改。先完成Docs/Art/WATER_CASE_STUDY_2026-10-31.md，檢視Embr兩張、PowerWash Simulator與Firefighting Simulator官方實機圖，另研究Hose Water Spray作者分層說明與Unity Renderer文件；明確區分畫面觀察與來源描述，未聲稱看過實機影片或逆向商業遊戲。參考圖只存忽略的Logs，不匯入Assets／購買素材。
- 問題不是隨機不足，而是獨立球／橢圓體加透光邊緣會像玻璃珠／泡泡。WaterVolumeMesh移除獨立AddBody水珠幾何，只保留連續3D主水柱；碰撞次級水仍由原掃掠／重力模擬供給View，不施加額外元素或推力。
- FirstRescueEffects Hybrid改為少量順速度短細線（穩定選18%散水樣本），真正碰撞才產生短命.16～.28秒水霧，縮小／淡出；關閉舊球形Splash及Droplet模型。粒子本身不另啟用發射／碰撞，沒有第二套玩法物理；不是把主流改回純粒子。
- 首輪64項PASS，但審圖發現接觸水霧在白底太淡，不能直接交差；保留first-pass圖／GIF／targeted.txt。補強短細飛濺對比與比例，增加可見／隱藏粒子同相位像素對照：2,893像素差異，避免只有計數器通過而畫面沒效果。
- 最終Unity 6000.5.0b9／Built-in／D3D11編譯與定點65項PASS、退出0。沒有新增C#／shader錯誤或runtime例外；原Editor過時API警告仍在。主水柱／牆阻／水量守恆／停噴分離／重噴分段／粉末／10m繞牆回歸通過；6檔保護SHA與本輪起點相同。
- 已檢視撞牆近景與第一關原視距（正交6、Pitch50／Yaw0、16:9，無IMGUI）連續幀；保存兩段24張Unity實際RenderTexture的1.6秒GIF。編碼器改保留輸入長寬比，不修圖。證據Docs/Validation/2026-10-31-case-water-spray/RESULT.md；入口PhysicalWaterValidation.BatchRunCase。
- 本輪只改水呈現、驗證／編碼工具與紀錄；未改Emitter、Reaction、FireField、PhysicalHoseTube、Scene或ReviewWater，未保存場景／變更套件／做畫面控制。仍是簡化水包，不是完整流體；未做整關難度、四人效能、Windows／WebGL建置或發布，公開v0.2.1與Builds/Latest仍為舊包。

## 2026-10-31 — 水感材質／流動表面與動態預覽（本機未發布）

- 使用者指出主水柱仍太像模型。審圖原因為不透明Standard材質、均勻圓管輪廓、實心物件陰影與水滴稜角。這輪只改Presentation與Shader，不再改實際水量／分流或射程。
- 新Resources/FlowingWater.shader：透明密度、Fresnel邊緣、雙尺度沿流高光、法線擾動及輕微螢幕折射。具名GrabPass共用背景，屬Built-in原型方案；未做四人／WebGL或GPU負載驗收，不宣稱正式效能已過關。
- WaterVolumeMesh增加流向UV與表面角色資料，圓周8→12邊、水珠輪廓5→7環，移除不透明物件陰影。用局部PresentationTime驅動Shader及有界Perlin粗細收縮／尾端收細，仍保留中央連續主水柱。水痕共用薄水面材質，邊界柔化；沒有將可見水體移出物理彈道。
- 第一輪59項PASS後仍覺得太像透明玻璃管，保留first-transparent-pass.png／first-flow.gif／first-pass.txt，再加不規則收縮與折射；最終59項PASS退出0，實際Shader凍結幾何只換相位時有3,105像素改變，證明不是只改靜態顏色。首次C#編譯只見28條既有Editor過時API警告；最終Shader重匯入無新錯誤。
- 逐一SHA256確認SprayEmitter、ElementReaction、FireField、PhysicalHoseTube、FirstReview1027.unity、ReviewWater.asset共6份相對本輪開始完全相同。主／散水量、牆阻、停噴與重噴、粉末回歸仍通過。沒有保存Scene、改ProjectSettings／套件、重跑整關、建玩家包或發布。
- 新入口PhysicalWaterValidation.BatchRunSurface，證據Docs/Validation/2026-10-31-water-surface。已看第一關、撞牆、強弱流動相位離線圖，另由24張Unity RenderTexture編碼1.6秒GIF；不是AI概念圖或修飾截圖。原始幀留Logs/WaterSurfaceFrames（已忽略），編碼器Tools/Validation/encode_water_preview.py。

## 2026-10-31 — 中央連續主水柱＋周圍不規則水滴（本機未發布）

- 使用者希望水流有中央「主要的一道」，水滴只作周圍飛濺，不是全部散成水塊。本輪沿用已完成的3D水與白色實體管，不換人物、地圖或工具模型，不發布或做螢幕控制。
- SprayEmitter 每份物理Water發射配額拆28%集中主流／72%原有近中程散水，總流量仍2unit/s，不額外產生滅火劑。主流使用配方最高初速與中央方向，散水保留連續隨機角度／速度；每個水包仍獨立重力、阻力、掃掠碰撞與元素命中。因命中分布重新分配，完整關卡手感／清路速度仍待玩家驗收，不宣稱難度不變。
- ParticleSample新增CoreWater／Burst／AgeSeconds，WaterVolumeMesh只將同一次噴射的主流水包依年齡排序串成受光、封口的連續圓管水面，從實際噴嘴開始。主流已發射多遠才畫多遠；不能瞬間延伸到滑鼠落點。連接段透過Emitter同一碰撞查詢裁切；不由View額外施加滅火、推力或碰撞事件。
- 快速轉向／不同噴射Burst／過長時間間隔拆段，不把不同方向水柱硬接；停噴後殘留水離開噴嘴，隨物理水包飛完而消失。外圍散水縮小且只呈現其中60%，撞擊次級水花每次6→3、小水珠半徑.012～.03，強化主次。這不是完整流體求解。
- 新背景驗證入口PhysicalWaterValidation.BatchRunCore，結果Docs/Validation/2026-10-31-main-water-jet；52項PASS、退出0，Unity編譯無新C#／shader錯誤或runtime例外，28條既有Editor過時API警告。穩定噴射為1段／18環／約2.541m主水柱，牆前停止；滿容量保水量、核心＋散水命中總量、停噴分離及重噴分段皆通過。已看第一關／撞牆離線圖。未重建Windows／WebGL、未重跑整關或發布。

## 2026-10-31 — 水流去除固定五排／等距串珠（本機未發布）

- 使用者要求水流隨機，不要直直排列或分成五排。原因是Emitter循環五種初速，以及WaterVolumeMesh把長水包等距切成相同水瓣，兩者造成規律排列。
- 物理Water改每包獨立、連續取樣的初速、水平角與小幅仰角差；保留來源的最低／最高速度及近中程／遠端覆蓋。油、粉及歷史非物理彈道維持原分布；流量、Profile射程設定、滅火／殘留倍率不變。落點分布本身會隨新取樣改變，不能稱落點完全相同。
- 一個實體水包呈現一個有體積的非等距水體，取消等長串珠分段；水塊大小、長度、截面比例／輪廓有穩定差異。撞擊水花不再使用重複六方向扇形，改獨立角度、尺寸、速度與壽命。
- 變化固定在發射時，用局部hash取樣，不每幀重抽，不污染全域Unity Random.state；可見位置仍沿自身真實碰撞彈道，沒有把水假移到碰撞外。未修改模型、場景、相機、管線、其他玩法或發布玩家包。
- 新驗證入口PhysicalWaterValidation.BatchRunOrganic，使用獨立資料夾Docs/Validation/2026-10-31-organic-water，不覆蓋前一版33項證據；本輪結果待補。
- 第一輪41項PASS但審圖仍覺得窄，ReviewWater水平SpreadAngle由5°改12°，不是偷偷偏移畫面；命中用同一個角度。保留narrow-cone-first.png／first-pass.txt，補查角度確實覆蓋配方角度80%以上且不超出上限。速度上下限、總流量與滅火倍率不變，但新分布下個別落點不會和舊版相同。
- 最終Unity編譯成功、D3D11定點41項PASS退出0；81個水包產生77種初速、78種水平角、46種大小、58種尾長（依測試量化精度）。已檢視第一關／撞牆離線圖，沒有固定五排或等距串珠分段；保留28條既有Editor警告，無新C#／shader錯誤或runtime例外。流量仍2unit/s；未重跑整關、建Windows包或發布。

## 2026-10-31 — 立體水束／撞擊動量與加厚消防管（本機未發布）

- 依使用者新參考圖改善水的體積、撞擊與落地感，不另換人物、噴槍、來源或地圖模型，也不做網頁版／上傳。延續允許的背景編譯、離線畫面、定點測試；沒有螢幕控制。
- 新 WaterVolumeMesh 用實際 SprayEmitter 彈道的近期三點取樣組合封閉、受光的圓潤水體；不連接會因 swap-removal 重排的相鄰水包，不建立鼠標直線命中。上限512主水體／96次級水珠，一個動態Mesh。次級水珠依入射速度、法向、重力及掃掠碰撞散開並小幅反彈，純回饋、不再次計滅火或推力。原水滴及2D模式保留供比較；Hybrid以3D為主、薄霧為輔，停用同場景重複的舊不透明水精靈。
- ElementReaction 新增 ApplyBallisticImpact，水的推力依真實速度／水量計算，Rigidbody 在真實接觸點受力，可呈現偏心旋轉；舊 ApplySpray 仍保留原合約。滅火倍率、水量、射程、蘇打粉／油鍋反應不改；並非完整流體、壓力或SPH模擬。
- 濕地改透明不規則水面，接近的命中合併累積，避免單純不透明小球或每次刷新都重置成極小水印。水材質取消自發光，以光照及高光呈現體積。
- PhysicalHoseTube 圓周8→12邊，當前Scene半徑.035→.05m，保留白色；加織物表面、兩端金屬接頭／暗色密封圈與有餘長時的落地弧度。無需Blender固定管模型；可變形連續Mesh本身就是3D建模。繞牆／10m限制仍由HoseConnection唯一決定，沒有把可見節點改回牆角硬接點。
- 第一輪 Unity 編譯與30項定點Play Mode退出0；實際看圖後水體仍偏長尖，未以PASS作為美術完成。保留 first-pass.txt／first-water-shape.png，再修改為沿彈道重疊的圓潤水瓣，補上水／粉滅火狀態相等與舊水精靈不重繪的測試。最終證據待下方補錄。
- 最終 Unity 6000.5.0b9／D3D11 編譯成功、33項定點Play Mode退出0；檢視水撞牆、水面、繞牆管線及第一關實際模型4張RenderTexture。水流量仍2unit/s，新舊水／粉滅火與殘留一致；實體試件10／5m/s命中速度4.80／2.40m/s、2kg同水量2.40m/s，偏心角速度8.64rad/s。修掉新工具自身4條過時API警告後再跑一次33項；只剩28條既有Editor警告。沒有重跑整關／Windows玩家／WebGL或發布，詳Docs/Validation/2026-10-31-physical-water/RESULT.md。

## 2026-10-29 — 白地板／米色牆與物理修整（本機開發中）

- 使用者要求整個地板白色、牆壁米色，並繼續改善管線／火／水的物理感。與剛公開v0.2.1分開，不回寫已發布ZIP。原本停止驗證的要求仍保留，已詢問這輪是否恢復必要短檢查；未得到回覆前不執行Play／玩家測試。
- 六份地面材質（包含戶外Ground、客廳、廚房、臥室、浴室、倉庫）albedo改白、Glossiness=.0；Warm plaster改米色(.91,.87,.78)。不改UserProvided原始Blend、模型幾何、碰撞或GUID；透明外圍牆保持關閉Renderer。
- PhysicalHoseTube原本每幀以.04秒截斷、.016秒上限變動子步，且每步固定.88阻尼，低幀率阻尼／剛性與60fps不同。改120Hz固定步、最多追趕.1秒／12步；高幀率零步時兩端仍跟著接點。僅View，不放寬10m或更改HoseConnection繞牆權威。
- 水花依實際碰撞法向、切向速度與正向入射速度決定方向、拉長與小幅濺起；不是額外施加滅火或推力。水色加深以配合白地板可讀性，流量、射程與配方維持v0.2.1。
- 火苗高度／寬度依真Intensity開根號縮小，被水壓制可看出變弱；閃爍相位改綁格子位置，不隨pool壓縮而跳動。地面危險標記、IsBurning>.05、傷害及油鍋復燃不變。FireField.Step拒絕NaN／Infinity dt，避免數值污染；不改蔓延平衡。
- 這筆為修改內容紀錄，不等於編譯／執行驗證或已發布；驗證與建置狀態待本輪後續紀錄。
- 使用者其後確認恢復必要短檢查：Unity編譯與背景定點Play Mode退出0、51項PASS；已看白地板／米牆、水花及強弱火苗的真RenderTexture。30/60/120/144FPS管線維持連續，穩定位置差最多約0.15mm；NaN／Infinity及刻意卡頓測試通過。首次火苗fixture比例與本關不同，改.35m／spacious後重拍並再通過，保留原對照。28條既有Editor CS0618警告未擴張修復。詳Docs/Validation/2026-10-29-appearance-physics/RESULT.md；未重跑整關、未重建或上傳玩家包。

## 炎上消防隊 v0.2.1 — 2026-10-28（R文字、透明外牆、E整合、水流與儲存庫改名）

- 失敗重開按鈕／大面板移除，只留小文字「按 R 即可重來」；R共用LocalPlayerInput.TryRestartRound。外圍三面防繞路牆只停Renderer，不刪Collider或改戶型。
- E優先拿放／交付，其餘狀況接管／拔管；拿起物品自動收工具並拔管，避免雙手持物被管線綁住。同次E禁止順帶觸發鼠標噴射。右鍵原接管／噴射保留，F不再讀取，極限提示改E。
- Water最高初速7→10m/s、60水包/s、可視大小1.65。前三次線性／指數速度調參造成近中程清路缺口，保留失敗紀錄。最終MainStreamSpeedFraction=.7、minimum=.14，保留1.4/2.8/4.2/5.6近中程，只將最遠組7→10。缺省值0回退1保留舊Profile契約；不增加流量、傷害，不改粉末／10m管長／NPC／5秒首波／60秒要求。
- 已完成93項整關（含E實際拿放交付、右鍵接管、R重置、透明牆與射程對照）；最遠空地落點3.179562→5.301241m，最近0.464092不變，可視水包18→26，相同總水量3.333333→3.333332。一次測試fixture漏接ElementReaction導致零水滴，修正測試接線，沒有放寬發射器安全門檻。相關attempt-*.txt均保留。
- 使用者要求停止追加驗證、直接給下載頁；停止進Play／玩家測試，只執行必要建置打包與上傳。v0.2.1沒有新Windows實際執行／解壓試玩證據，不沿用v0.2的28項當新版測試。
- 使用者追加要求儲存庫不應叫v0.1，原ID1306325166透過GitHub API改名Enjo-Fire-Brigade，origin更新為https://github.com/xin-hw/Enjo-Fire-Brigade.git。保留原歷史、tag、舊Release及本機專案路徑；無畫面控制。新版下載說明與署名在Docs/RELEASE_NOTES_v0.2.1.md，發布完成見PUBLIC_RELEASE.md。
- 發行完成：v0.2.1-prototype已公開，Release426080404／Asset683144195，ZIP65,761,438 bytes，來源6a54b86。93項整關、40項回歸與必要建置已完成；沒有追加Windows試玩。發行後追加紀錄日期2026-10-29，接續白地板／米牆與物理工作另行處理，不回寫已發行包。

## 炎上消防隊 v0.2 — 2026-10-28（重新開始、5秒首波、圓角修復與較疏火苗）

- 使用者要求失敗按鈕、首波2秒改5秒、修正提示框上下反向，完成後上傳同一GitHub專案。另要求v0.2操作／全部更新摘要／其澔與飛魚、風信子等模型署名／第一關玩法。確認只移除舊AI美術，保留管線、水火、臨時圍牆；後續補充火苗過密，按截圖方向調整。
- 小範圍修改：場景fastSeconds=5；ReviewMissionHud失敗按鈕與R共用場景重載；PickupContextView改用RoundedContextFrame。舊9-slice將GUI頂部採到Texture底部，實際重建出與使用者相同錯框，修正UV後圓角連續。
- 首版減半火苗仍擁擠；自行檢視Unity前後渲染，改交錯三分之一、降低高度／寬度。每個活火格保留暖色地面標記，修正標記位於地板下的高度；孤立格仍有火苗，避免不可見危險。僅改View，不改傷害／傳播／接水與粉末規則。
- Scene遞迴資產核對只引用授權庭院材質，沒有舊AI美術模型。不刪歷史Blend、FBX與GUID；不把團隊模型的程式綁骨／配色誤認成AI原創。
- 驗證與交付證據集中Docs/Validation/2026-10-28-restart-release；完整結果見RESULT.md。Windows人工按鈕點擊、初見難度與操作手感仍須使用者驗收；背景命令通關不能宣稱人工試玩。
- 最終79項整關PASS、Windows建置0錯誤0警告、Latest及ZIP重新解壓包各28項D3D11 PASS。提交f9307a6已推送原master；公開發布v0.2.0-prototype，Windows ZIP 65,760,394 bytes。未登入實際下載HTTP200、SHA256與本機／GitHub digest一致；v0.1保留。README已含完整操作、更新、其澔／飛魚／風信子等模型署名與第一關說明。發行收據見PUBLIC_RELEASE.md與release-receipt.json；本輪未操作使用者畫面。

## 炎上消防隊 v0.1 — 2026-10-28（兩秒封廚房、鍋熱復燃、10m與E／F情境提示）

- 本輪新增要求：粉末應可滅全部火種與鍋旁地面火、兩秒燒滿廚房封路、NPC應走正門、布丁金色外輪廓＋圓角E提示、滿管顯示F解除提示。使用者再補充：鍋旁不是水免疫，而是滅掉會被油鍋快速點燃；縮短管線，水只清往倉庫的路，粉末滅鍋後才能安全取布丁。使用者明確同意以簡單圍牆封屋外捷徑。
- 使用Unity問題調查／功能整合／建置驗證流程；不做螢幕控制，不新增套件、不改模型／相機、不推送GitHub。前狀態保存於 `Docs/Validation/2026-10-28-kitchen-hints/before`。
- **粉末根因**：ApplySpray命中ObjectFire後直接return，因此打鍋只減鍋強度、鄰格仍燒。新版opt-in PowderSurfaceSplash：命中鍋／固定表面也有粉雲覆蓋，採「水平擴散→往地面沉降」兩段LOS，牆仍阻擋，不把水改成穿櫃濺射。隔離原分支重現：dose4後鍋0、鄰格1；新分支鍋0、鄰格0。ReviewSoda滅火倍率.65，普通地面約.325/unit、水.45/unit，粉較慢；粉末殘留20秒抑制普通鄰火回燒。
- **兩秒封路**：CookingOilIncident按廚房相連可燃格的洪水距離安排首波火線，約.12秒開始、2秒抵達所有179個可燃走道格；不是大幅抬高全局spread或第一幀整片點燃。後續保留慢速鄰格延燒，水濕區仍可壓制。
- **鍋熱復燃**：鍋未熄時，1.55m內已滅地面格約.28秒會被持續熱源再點燃。測試明確驗立即水滅成功、稍後復燃，並驗遠處水路不受鍋熱強制點火；粉末滅掉鍋後停止這個新點火源。沒有設定「只有水永遠滅不了這一格」。水打鍋爆燃／黑布丁／NPC中毒與踩火即死保留。
- **NPC繞路根因**：正門Boolean孔底比地板高約2.7mm，CC可跨，貼地放大的導航capsule卻判堵門。只把查詢底部的25mm視為CC步階容差，不改模型洞口、門寬或CC。重現舊貼地查詢路線173格，新47格；完整操作NPC實走約10.39m、最大z=3，未繞後院。證據reaction-route-probe.txt。
- **管長／外牆**：當前Scene由15縮10m，舊關預設／歷史Prefab不改。庭院西／北／東三面簡單Cube牆封住從屋外繞入倉庫；全火時有牆無路、暫停牆有路的正負尋路對照PASS，非任務旗標或隱形牆。牆group獨立 `Prototype Courtyard Boundary`，材質歸AIGenerated/ReviewBoundaries，使用者住宅網格未更動；新牆納入管線壁面。
- **近端噴射可玩性**：整關測到舊初速65%下限會飛越腳前火，留下清路斷帶；新增SpraySettings.MinimumSpeedFraction，舊資料0仍回退.65。只ReviewWater設.2、落點半徑.9；ReviewSoda設.3、半徑1.35；保留真初速／重力／碰撞、不依鼠標距離命中，不增加射程作弊。粉末也要先清腳前通路再前進，不能穿火走到鍋前。
- **情境呈現**：PickupContextView讀同一Carry.NearbyItem，只有安全可拿的最近布丁顯示同款金色Mesh外輪廓與物件旁圓角E框；拿起／離開／失敗消失。管長接近10m顯示「管線不夠長了！按 F 解除綁定！」，退回或拔管即消失，有.2m退出遲滯避免抖動。未恢復整排操作說明、物價或油水警告。
- 收尾核對F語意：滑鼠模式舊RunCommand仍沿用Interact，站在另一來源旁可能改接而非拔管。改為pointer F一律Disconnect，右鍵才接來源；歷史TickCommand／窗口低階API保留。72項最終重測含「滿管且旁有另一來源，真正F命令仍斷線並立即收提示」，不是只在測試直接呼叫Disconnect。最終記錄kitchen-final-validation.log／kitchen-final-build.log。
- 保留測試失敗：attempt-1/2近端水落點斷帶；attempt-3/4粉末進場近端未清；attempt-5先破門再回來踩到鄰火。修近端分布與粉末殘留，正常驗收採滅鍋後先取布丁→門前放下→三刀破門→再拿起交付，未關閉死亡或直接清掉正常流程的火求通過。交付約剩18.617秒，仍需初見玩家難度驗收。
- 最終整關 **72項PASS**、噴射相容回歸 **40項PASS**。Windows Latest新建置0錯誤0警告，實際D3D11包 **25項PASS**，正常ReadDevices啟動6秒14191 grounded frames（Hidden時focused=false）。離線圖已看圍牆、179格全火、清路、布丁實體外輪廓；OnGUI的E與F提示只驗字串／條件／元件，Hidden黑圖不算像素驗收。
- 最新證據 `Docs/Validation/2026-10-28-kitchen-hints/RESULT.md`。完成時無Unity／玩家程序；舊生成資產、原Blend／FBX／GUID不刪。下一步請使用者驗收兩個情境提示的位置／字級與無其他提示下的60秒難度。

## 炎上消防隊 v0.1 — 2026-10-28（地面火／油鍋分離、黑布丁與死亡、管線連續性）

- 使用者Windows截圖與回饋：管線遇牆浮出V形節點，火開局鋪滿廚房且不能逐區滅、入口不清楚；新增水碰油鍋爆燃燒黑布丁、黑布丁毒死NPC、踩火死與不顯示提示文字。全程不做螢幕控制；使用者自行關閉舊玩家版後才更新Latest。
- 根因核對：舊CookingOilArea只是半徑熱區，72個視覺火共用一個ObjectFire；地板FireField實際全不可燃，水不可能逐格清理那些展示火。新Scene停用舊Area／patch呈現，地面改既有FireField獨立強度、濕度、相鄰蔓延；油鍋保留ObjectFire，只接受粉末滅火。ElementReaction沿用原命中邊界，不把鍋與地面混為同一個火。
- CookingOilIncident於0.2秒從鍋旁第一個地面位置引燃；前2秒spread=.4，之後=.035。原型可燃範圍只廚房走道，牆／櫃體／戶外不可燃。實測約.35秒4格、1.65秒13格、6秒22格；不是開場整片火。地面火可被水／粉末逐區熄滅，水濕痕5秒阻止立刻復燃。火VFX容量由Scene設512，避免活火超過舊48個可視上限造成不可見危險。
- 油鍋累積水劑量.08觸發一次爆燃：短時火焰擴張、局部引燃、1.5m內布丁Scorch。連續水粒子不每幀重複爆；水永不滅油鍋。焦黑是CarryItem狀態，BurntFoodView以renderer property block把布丁／焦糖變黑、盤子仍白，不寫回使用者材質。換View不改毒性，洗水／拿放不還原品質。
- NpcItemRequest收黑布丁後先顯示「好難吃...」，1.4秒後IsDead與ResidentPoisoned失敗，不可逃生或計救援。正常布丁仍需油鍋熄滅、門破、安全路線與實際走出出口。PlayerFireContact沿實際移動路徑檢查地面火，踩入立即死亡、收工具、掉持物、鎖玩法輸入；R仍重開。ActorDefeatView只使Visual倒地，CC不加Rigidbody／不移動玩法root。
- 完成條件本關改為NPC實際逃出＋油鍋熄滅，不要求遠離逃生路線的每格火全滅；以Scene選項保留舊關完整清火契約。60秒仍是布丁交付期限，失敗不能補交；完成只觸發一次。
- 管線原本每次contact新增硬釘住的bend ring、下游粒子重排。PhysicalHoseTube改固定128材質節點，只有來源／入管口固定，內部碰撞／距離上限／彎曲平滑控制形狀，只有兩端65cm升起、不再沿每個內部路由點升起。隱藏的HoseConnection接觸折線仍負責15m／繞牆拓樸，不改成穿牆捷徑。實測接觸期間不變更節點數、不閃斷、最大單幀內點位移.1845m、最長段.0996m；仍是簡化PBD，不是完整軟管PhysX。
- 出生改客廳(2.6,.1,-3.7)，出口保持戶外。HUD去除底部操作、E／接來源等互動提示、油水警告、重來提示；只留倒數、NPC心聲／反應、簡短成功／失敗。沒有更動模型、戶型、相機、門血量、管長或新增教學。
- 為使固定方向噴射能落到地面，本Scene的Water改初速7／重力16，粉末6／重力8，仰角仍18°、空中壽命1.5秒；只改兩份Review profile，不改滑鼠成點選命中。實測實際飛行水可清地面且可命中鍋觸發爆燃，粉末實際命中鍋熄火。
- 首輪新測試抓到擴張過快與靠牆隔火誤殺：保留attempt-1-path-died.txt，降低快／慢速率、接觸加固定障礙LOS後重測。最新**59項PASS**，正常通關全程pointer commands／真CC／真噴射，交付約剩30.18秒。毒性分支注入門／安全前提以隔離NPC狀態；另有真水粒子打鍋分支，只預清地面避免人物先死。這些不是人工鍵鼠通關。
- Windows Latest新建置0錯誤0警告，實際D3D11玩家**22項PASS**；真ReadDevices啟動6秒室內落地穩定。已看實際Unity離線圖：局部延燒、清路、白管連續、黑布丁、NPC倒地；Hidden玩家擷取黑圖仍不算UI驗收。證據 `Docs/Validation/2026-10-28-fire-loop-v2/RESULT.md`。未commit／push／發布；請使用者驗收管線轉角、噴射距離與無提示下的一分鐘難度。

## 炎上消防隊 v0.1 — 2026-10-28（使用者正式四件道具替換）

- 最新 Downloads/第一關1027.blend SHA256 `7f7c3bb7170a0787c79d2bc4e9a1c29425a1523a45db8c187e1524c295229504`，唯讀快照保存於 `ArtSource/UserProvided/Level1027/PropsUpdate20261028/Source.blend`；舊 Source.blend 不覆蓋。逐頂點及三角面核對：原戶型／家具沒有變，只新增道具；不重建地圖。
- 四組使用者幾何：馬桶本體／馬桶座／水箱／水；立方體.002（倉庫粉末袋）；油鍋／握把／油；盤子／布丁／黑糖。依原擺位、原比例替換目前四個 Root 的 Visual，簡單象牙白／水藍／粉袋藍／深灰鍋／琥珀油／黃色布丁與焦糖配色。衍生 Mesh、材質、純外觀 Prefab 歸 `Art/UserProvided/Level1027/Props20261028`，不是 AIGenerated。遠處兩個大型測試立方體不放進場景，原檔仍保留。
- 保留 FluidSource/Profile、CarryItem 身分、門／NPC／60秒規則。水箱東側接管口、粉袋前側接管口、油面火點、布丁盤中心和獨立碰撞按新擺位對齊。沒有放寬15m或改射程。原生成外觀已從活躍道具撤換，歷史生成資產不刪。
- 視覺檢查抓到水／油平面朝下；只修 Unity 衍生網格的面向與法線，原 Blend 不回寫。保留 Blender corner normals，避免將平面稜角全平滑。匯入當次的 GPU cache 預覽未更新，重開背景 Unity 後重新渲染確認鍋內油面與新材質。馬桶低角度水面仍會被碗身遮擋，不擅改使用者幾何。
- 新場景 Play Mode **85項 PASS**：真 CharacterController 行走、新馬桶連接、15m繞牆、水增火、粉末滅火、三刀破門、近鍋布丁禁拿／滅火後拿取、交手／尺寸、NPC逃出、60秒及重開。腳本路線改為新位置，不搬回舊擺位求通過。交付約剩26.5秒，但這不是人工操作難度驗收。
- Windows Latest建置 **0錯誤／0警告**，真正D3D11玩家程式 **19項 PASS**，包括四組正式模型在包內。首個 `-batchmode` Windows測試無法擷取畫面而失敗，保留證據；改正常圖形模式 Hidden 執行同一包後通過。Hidden截圖仍黑，明確不當成UI驗收；已人工查看實際Unity RenderTexture的道具與整關離線圖。
- 工作證據 `Docs/Validation/2026-10-28-user-props/RESULT.md`。全程未螢幕控制、未關閉使用者正在編輯的Blender、未commit／push／發布。下一步請從檔案總管啟動同一 Latest，驗收接管提示、噴射命中距離與布丁交付的實際手感。

## 炎上消防隊 v0.1 — 2026-10-28（NPC布丁心聲標籤／啟動落地調查）

- 使用者提供How to Fish截圖，NPC預設心聲改為精確文字「好想吃布丁...」；移除「居民」前綴，改細白框、淡色透明底、白字、布丁淡黃重點字與輕微文字陰影。標籤錨點由1.9m降至1.65m，仍隨NPC／攝影機投影，不做螢幕控制。
- 使用者回報啟動就穿地、持續下墜。先查：48×.3×48 Ground的BoxCollider啟用、非Trigger，玩家CC與floor layer碰撞未被忽略，出生點在範圍內；沒有加Rigidbody或亂改質量、重力、Physics設定。
- 舊smoke關了ReadDevices，不涵蓋正常啟動更新，因此新增ReviewStartupValidation／明確旗標--verify-startup的ReviewStartupProbe，保留真LocalPlayerInput.Update，不在測試內SyncTransforms或傳送求通過。原Editor6秒與真正Windows玩家6秒均穩定：玩家y=.1→.125、持續grounded；另補30/60/144Hz及.1/.333/1秒長幀、進出正門檢查通過。
- **使用者後續明確回覆「已經沒這問題」**。掉落未在本機重現、根因未確認，不能回報「修掉地板bug」；本輪不變動地板或玩法，只更新標籤並保留啟動回歸。證據 `Docs/Validation/2026-10-28-grounding-tag/`。Windows更新／最終smoke狀態見該目錄RESULT.md。
- Latest已重建0錯誤／0警告，Windows實際D3D11 smoke15項PASS（含新字串）。只做背景程序、不送鍵鼠；完成時無Unity／玩家程序。未commit／push／發布。

## 炎上消防隊 v0.1 — 2026-10-28（一審住宅／布丁救援與管線修整）

- 使用 `第一關1027.blend` 建新 `FirstReview1027.unity`，舊 Scene 不覆蓋。原檔及專案備份 SHA256 都是 `30a764941f7df43e12341048c539cead3ffaece8a82d1882ec6f7226342ecdff`，未回寫。住宅、角色、斧頭、噴槍皆使用者模型；只暫用馬桶、蘇打粉盒、油鍋、布丁，未放生成桌椅。布丁放現有廚房檯面。離屋的樣品門把／流理臺保留來源，不擺入場景。
- 新流程：馬桶水使油鍋強度提高（上限3）→倉庫蘇打粉滅火→三刀破臥室門→E拿／交布丁→NPC安全走出正門，完成只觸發一次。使用者確認展示關改15m，保留戶型比例，舊5m關不動。60秒是布丁交付期限，成功交付後倒數凍結，仍需消防／門／安全路線才可逃生；超時失敗，R重來。
- 可替換邊界：CarryItem所有權／碰撞、PlayerCarryInteraction距離與隔牆判定、NpcItemRequest條件、FirstReviewMission狀態／時間、Hud純呈現。布丁附到FBX的100x骨頭時保持世界尺寸；持物可F拔管，避免卡在舊連線。不是恢復安撫功能。
- 玩家3.6m/s、乾地加速40／煞車48、轉身960°/s；新距離相位步態、站立腳IK、起停／轉向重心與工具姿勢。診斷到Role2經正面校正後L/R骨頭與actor左右相反，修正交叉拉手；衣襬／飾條不再跟腿、補前臂蒙皮權重。新增四份UserProvided衍生Skin，原頂點／三角面／FBX不改。舊Animator與舊sampling只在新玩家停用，NPC沿用原Idle/Walk。斧刃外傾，避開大頭。直線步態站立腳平均平移約0.00063m/s；不宣稱轉向與所有姿勢零滑步／零穿插。
- 使用者追加：牆面專用Lambert霧面（無金屬／鏡面瓣）；開局2秒連續油火區擴大到布丁，CarryItem本身拒絕熱區拿取，清火恢復；NPC要求改頭上Name Tag，左上要求面板移除。油火區是同一油鍋火源的有限連通範圍，不是72個獨立燃燒狀態；目前無角色傷害系統。
- 管線閃斷根因：舊HoseView的任一小段擦牆會把整條LineRenderer隱藏。新Scene停用舊呈現，改PhysicalHoseTube單一連續八邊形3D網格，128基礎節點＋牆接觸點、Verlet／距離上限／彎曲平滑／地板與物件碰撞，局部修正不整條隱藏。壓縮約束曾造成鋸齒，改只限最大距離；長段貼地，來源與噴槍附近才升起。15m與自動繞牆仍由HoseConnection唯一控制，非完整軟管剛體模擬。
- 首次一審整關63項通過後另查出握持／100x交付尺寸／持物拔管等邊界，逐項補測；最新Play Mode 81項（同pointer command、真CharacterController／飛行噴射／門碰撞／NPC步行與重開），本輪舊管線22、繞牆29、門與統計21通過。實際結果、建置與玩家smoke見 `Docs/Validation/2026-10-28-first-review/RESULT.md`，不以早期數字替代最新版證據。
- 一度使用電腦控制技能觀察Windows UI，確認繁中、倒數與實按R回到01:00；使用者Escape中止，立即停用，後明確要求先不螢幕控制。**其後只背景作業，未再送鍵鼠／關視窗。** 使用者自行關閉遊戲後再更新Latest。背景ScreenCapture黑圖不算UI驗收；後續新NameTag未真人畫面驗收。
- 原平台22m，出生跟隨鏡頭拍到右側灰底，依使用者截圖修為48m地面，16:9／21:9四角覆蓋通過；戶型不改。Windows名稱同步炎上消防隊。說明 `Docs/FIRST_REVIEW_1027.md`；無commit／push／發布。MCP仍未接Bridge，這次未把它擴為展示關阻塞。
- 最終Windows Latest已重建：0錯誤／0警告；實際D3D11打包exe的14項載入／設定／2秒熱區檢查PASS。黑色Hidden擷取明確標成不驗證UI，未再做螢幕控制。最後無Unity／FireRescue程序殘留。下一步請使用者從同一PlayLatest自行驗收頭標、2秒禁拿、粉末清火與3D管線手感，再換正式四件模型。

## 炎上消防隊 v0.1 — 2026-10-27（進行中：自動繞牆／MCP，額度收尾）

- 使用者要求管子像實體繞牆，取代先前遇牆停止。已新增HoseWrapPath接觸折線，連接HoseConnection／HoseView／SprayWallOcclusion與motor轉向inlet約束，5m改計整條繞行路徑，維持opt-in避免改壞舊場景。
- Unity獨立Play Mode **29項PASS**：舊卡住重現、新繞行／解繞、碰撞、總長限制、來源生命週期與柱子迴圈。不將此稱第一關整合完成；fixture PNG全白，視覺驗收尚未通過。
- **尚未套用至FirstRescue1026、尚未更新含F導管步驟的整關驗證、尚未重建Windows。PlayLatest目前仍是前一輪玩家版。**
- 使用者加做Unity MCP並允許螢幕控制、確認安裝。畫面開啟Unity／套件管理器，但popup操作不穩與activate_window逾時，改由套件設定安裝CoplayDev固定10.3.0，已Unity匯入及編譯；uv0.13.6在Tools/UnityMCP/bin可執行。全域MCP URL原已存在未更改；本機server／Bridge／工具連線probe尚未完成，不能回報已連線。
- 使用者要求剩餘6%先做紀錄，停止擴張。完整接續狀態、精確方法、已知限制與順序見 `Docs/HOSE_WRAPPING_HANDOFF.md`。無commit／push／發布、未改原模型；現在無Unity／玩家程序。


## 炎上消防隊 v0.1 — 2026-10-27（1026戶型／馬桶水第一人救援）

- 按新提供 `第一關1026 (1).blend` 建獨立 FirstRescue1026 Scene；40來源mesh衍生匯出、按參考圖校正方位。只保留生成馬桶，其餘生成家具不進新場景；使用者人物、消防斧與噴槍沿用。原場景、模型、來源分類均保留，未刪資料。
- 原始Blend與專案備份hash一致。實走抓到浴室門背面封住：Boolean cutter深度剛貼齊Solidify背面。只修記憶體匯出深度，不存原檔、不擴門寬、不停用牆碰撞；五門雙向可過／旁側牆仍擋。牆視覺.72m，碰撞完整獨立。
- 水新增opt-in初速／重力／阻力解析飛行與substep掃掠、真命中事件；沿用資金流量／來源快照／容量／停止後尾流。新馬桶water Profile獨立；舊水油粉曲線契約40項回歸通過。視覺觀察者比較2D圓粒子、方向水滴Mesh、Hybrid，選Hybrid；低模火苗／水花／濕痕不掌管碰撞或滅火。
- 5m上限不放寬，浴室門口沿用明確F導管點，不自動繞牆。從正門真行走、兩次右鍵拿槍／連接、拉管、再按住噴水，門口火清出通道後NPC自走經兩門到屋外；不安撫、不傳送、不直接清火。片段門預先開啟，其他教學與其他房間火場未接回。
- 修NPC格子小方塊與實體淨空不一致根因：controller尺寸capsule、格間掃掠、移動前檢查及受阻重判；窄於人身通道拒絕，不能通過是假路線。新圖格子中心對齊門洞。
- 完整Play Mode／重開38項PASS（含獨立NPC、彈道、VFX probes），共享噴射40項PASS，不把重跑累加成更多測試。新Windows x64 Development build 0 errors/0 warnings；實際背景D3D11 exe驗新Scene／5m／六配色／骨架／初始水火smoke PASS。完整通關來自Editor命令測試，尚未真人鍵鼠或玩家版手動通關。
- 真看過新戶型、三種水、火焰與救援後GPU圖；修過錯誤渲染enum、錯數量斷言與異原點fixture比較，不降低門檻；原水站位打門框、火數不降的失敗也留存，改用真正能從門洞噴到地面的站位。沒有用取消物理／點選清火方式求過關。
- 交付固定 `PlayLatest.cmd` → `Builds/Latest/FireRescue.exe`，BuildSettings唯一啟用FirstRescue1026。`Docs/FIRST_RESCUE_1026.md`列操作／資料夾／水設定／限制，`Docs/Validation/2026-10-27-first-rescue-1026/RESULT.md`列證據。無螢幕控制、無commit／push／GitHub發布。


## 炎上消防隊 v0.1 — 2026-10-27（Windows入口補齊／模型來源實體分類）

- 使用者再次指出單椅、待救者配色、5m尚未完成，並要求AI生成與其提供模型分開。使用者確認看的是Windows玩家版，未提供舊exe路徑；不直接歸咎使用方式，重新檢查Scene／Prefab／預設建置／實際封裝。
- audit-before確認當前Scene三項已有，但BuildSettings仍只啟用ResidentialFire，Player Prefab13m、Role1 Prefab只一種白模材質。這次補齊Prefab5m／六色、預設唯一啟用TutorialGreybox，舊Scenedisabled保留；單椅朝內狀態保存。固定`PlayLatest.cmd`與Builds/Latest作本機交付，不再要求使用者挑歷史Build資料夾。
- AssetDatabase.MoveAsset搬12組資產，保留163既有GUID；Art分UserProvided和AIGenerated（使用者加工骨架屬UserProvided，不算AI原創），ArtSource也同分。21份FBX／Blend內容SHA256完全相同，沒有重生模型、換GUID或刪原檔；生成腳本改新路徑，角色從專案內Source.fbx重建，不依賴Downloads。外部噴槍比對改顯式--current，歷史metadata保留原路徑。
- 實測首次修復入口抓到ResidentPaletteSetup以artFolder+RoleSwapRig組合的舊路徑；已改用CharacterSwapSetup.Folder，失敗log保留。原始模型GUID及新舊SourceHash檢查與唯讀獨立review通過。
- 17針對性＋43整關重開＝60項PASS；整個Scene（含inactive）Missing Script/靜態Mesh/SkinnedMesh/Bone均0。Windows x64 Mono Development建置0錯誤／0警告，真打包exe背景D3D11啟動檢查PASS（新Scene、5m、6色、骨架、單椅朝內）。首次-nographics材質讀取假陰性已隔離：同一exe不改資產用GPU即通過，Null模式不作驗色依據並加明確guard。沒有操控螢幕或裝置輸入。
- GUID-aware基線639檔624完全不變，15有意修改，0遺失。主要變動為路徑常數、Role1/Player Prefab、BuildSettings與測試入口；Scene本輪內容雜湊不變，原本正確資料沒反覆重做。新增只讀、明確旗標才執行的Development玩家版Probe，正常遊戲不啟動。
- 最新本機版Builds/Latest/FireRescue.exe；沒有commit／push／發布，GitHub下載版未變；原歷史Build與使用者資料全保留。文件`Docs/ASSET_CLASSIFICATION.md`、來源README與證據`Docs/Validation/2026-10-27-asset-classification/RESULT.md`。NPC碰撞／導航落差仍是已知待辦，不因本輪通關就宣稱已修。

## 炎上消防隊 v0.1 — 2026-10-27（單椅對調／待救者參考色／5m管線／品質門）

- 使用者要求交換茶几左右兩張單椅、待救者參考圖上色、管長改5m；追加先不做螢幕控制，並要求說明優先修復與自我品質監督。未操作GUI，只背景Unity／離線GPU渲染；未擅自關閉原本執行中的舊玩家版。
- 單椅實際交換位置、保留各自旋轉並更名對應空間左右，現在皆朝茶几，佔地範圍不變；Household生成配方的預設朝向同步修正。NPC角色1只加Scene共享材質override，橘髮／淡橘衣／黃飾／膚色／黑眼，原10網格、骨架、Idle／Walk與FBX保留，沒有把帽子或其他參考造型重建。新材質Ensure只補不存在者，不覆蓋之後人工調色。
- 只當前Scene HoseConnection.maximumLength 3→5；Runtime預設／歷史Prefab仍3，牆阻、XZ計長、窗口公式不改。整關驗證新增顯式expectedHoseLength，5m入口檢查5，不把原3m歷史結果冒充新版本。
- 背景真Unity保存重讀／冪等PASS；14針對性檢查（含真Motor過3m並停5m、持續外拉／反向、窗口合計5m）＋43整關與重開＝57項PASS。看過單椅朝向、NPC正面／Walk實際GPU圖；核心救援流程通過，未做真人鍵鼠／手感驗收。
- 最初新增Editor驗證腳本編譯出現Component.parent錯用與Unity6000.5禁止GetInstanceID舊API，均在任何Scene遷移前修正；原始失敗log保留。最終Windows x64 Mono Development建置成功0錯誤／0警告：`Builds/ResidentColor5m/FireRescue.exe`。既有Editor CS0618過時API警告屬舊檔，不宣稱專案全部零警告。
- 620檔基線617不變，只改HouseholdLayoutSetup、ResidentialIntegrationValidation與Scene；新增19個Assets檔含meta，無刪檔。Scene998舊段無刪除、5段修改＋2段marker新增，舊模型／Prefab／Runtime／Settings／Packages／相機均保留。未commit／push／發布。
- 下一個優先問題建議：NPC的導航淨空與CharacterController碰撞一致。目前沙發卡角只靠擺位避開，根因尚未修，不宣稱已穩定支援任意新家具；其後優先噴射／拉管手感，不先增系統。`Docs/QUALITY_GATES.md`定需求／行為／畫面三道門，證據分級、失敗留存、數量不等於品質。這輪沒暗中實作新NPC系統。
- 證據：`Docs/Validation/2026-10-27-resident-color-5m/RESULT.md`；最新狀態已補入PROTOTYPE_CONTEXT與整關說明。

## 炎上消防隊 v0.1 — 2026-10-27（室內家具簡模／來源物體外框）

- 依使用者室內圖製作25種最簡Primitive Prefab，配置儲物間、浴室、臥室、廚房、客廳玄關與戶外汽水攤；床／桌椅／衣櫃／冰箱／洗衣機／淋浴／水槽／灶爐／L型流理臺／沙發／電視櫃／垃圾與回收桶／鞋櫃等可辨識輪廓。保留Root碰撞、Visual獨立；舊床沙發色塊停用備份，茶几Rigidbody及來源Root不換。
- SourceHighlightView不再建地面LineRenderer圓圈，改在同一NearbySource的Visual外膨脹約3.5cm輪廓，未接金色／已接藍色，離開／牆阻／停用隱藏，原物件材質不改。InteractionOutlineTarget快取外觀副本，硬邊Mesh平均法線、多submesh、skin與不可讀FBX安全fallback，SourceHighlightView.Refresh供動態換Visual，Shader明確序列化防build剔除。
- 只補擺設，不搬動已驗證來源／火點／NPC／門／窗口；因此活躍油瓶油鍋仍在原客廳後側測試檯，新廚房水槽／蘇打粉／汽水攤是外觀佔位，新窗框不是導管接點。沒有暗加新元素、教學或UI。
- 初次整關NPC卡新沙發前緣，診斷為格子判可走而實體半徑重疊，NPC停在(2.750,0.025,-1.7932)。只主沙發向後移.35m、右單椅側移.2m修通；另一次孤立probe停在出口是玩家站出生點擋路，移開測試玩家後NPC自動抵出口，未改尋路或3m。
- 真Unity保存重讀／冪等PASS；家具與外框45＋整關重開43＝88項PASS。首次失敗與NPC位置／附近碰撞診斷保留，最終原生步行破門／水與乾粉／窗口／NPC單次救援／重開完整通過。已看金藍外框與各房間、俯視配置的實際Unity GPU圖。
- Windows x64 Mono Development成功，0錯誤／0警告，本機`Builds/HouseholdGreybox/FireRescue.exe`；未做真人鍵鼠手感或啟動玩家視窗，未commit／push／發布。舊NozzleControls圓環斷言已遷移，該歷史入口未重跑，不能併入通過項數。
- 基線535檔531不變，只改SourceHighlightView、兩個Editor驗證入口與Scene；新增85個Assets檔含meta、無刪除／缺meta。Scene文字大量移動實為Unity檔段重排；按fileID核對777舊段無刪除，僅9段有變（舊Visual停用／附加、Shader引用、群組子節點），新增221段。相機／角色／核心Fire與Reaction／NPC程式／Profiles／Packages／Settings未變。
- 文件：`Docs/HOUSEHOLD_GREYBOX.md`及素材需求更新；證據`Docs/Validation/2026-10-27-household-outline/RESULT.md`。下一步請使用者驗收擺設與輪廓，再安排正式模型或依新圖搬動玩法熱點。

## 炎上消防隊 v0.1 — 2026-10-27（雙角色交換／骨架／Idle與Walk／移動朝向）

- 依使用者要求交換：玩家使用角色2長髮基本色，NPC使用角色1貓耳白模。原始FBX不動，另產生RoleSwapRig：玩家1.6m／18骨、NPC1.5m／20骨含尾巴，原六／十個網格拓樸保留。雙方Generic骨架、Idle 2.5s／Walk 1.25s，Root Motion關閉；舊場景Visual僅停用保留。
- 初次離線權重稽核發現角色1側髮少量誤綁手臂，修為302頂點全Head、眼眉亦全Head。每段Action建立前清零Pose並重產／重匯驗證。首次通過的44項報告另存before-hair-fix，最終資產再重跑，未隱藏證據。
- LocalPlayerInput新增當前場景專用opt-in，平常移動朝走路、停住維持朝向；斧頭實際一刀含鬆鍵收尾／實際噴射才朝鼠標。第一次拿工具、接來源及其長按不誤判。FirefighterTools提供唯讀動作預判，發射前先轉身；legacy TickCommand保留舊瞄準，WASD相機相對合約不變。
- 真Unity保存重讀／冪等PASS；雙角色朝向／skin／動畫44＋整關重開43＝87項PASS。整關實際三刀破門、3m窗口導管、普通火用水／油鍋用乾粉、NPC自行逃生和單次完成均通過。看過兩角色Idle／Walk與遊戲鏡頭離線Unity渲染。
- Windows x64 Mono Development建置成功，0錯誤／0警告：`Builds/CharacterSwap/FireRescue.exe`。未聲稱本輪實體鍵鼠手感／多人或正式全身工具動畫已完成；本機版未發布。
- 513檔基線509完全不變，只改2Runtime＋整關驗證入口＋Scene，新增22個Assets檔含meta，無刪檔。碰撞、槍口／管入口、3m、窗口、相機、火焰／反應／NPC程式、Profiles、Packages與Settings保留。
- 交付：`Docs/LEVEL_ASSET_REQUIREMENTS.md`分類已有、原型替代及正式需求，涵蓋角色／Idle／Walk、火焰、水／油／乾粉、工具、來源及門窗家具；`Docs/CHARACTER_SWAP_ANIMATION.md`記架構與手動驗收。證據 `Docs/Validation/2026-10-27-character-swap-animation/RESULT.md`。

## 炎上消防隊 v0.1 — 2026-10-27（消防管牆阻／3m張力與液體流量）

- 使用者要求繼續修消防管／液體物理。先採遇牆卡管的簡化方案，保留手動窗口，不擴充自動繞牆、流體引擎、新元素或多人；保留白模與正向較遠Camera。
- 修前真Unity量測：管線穿牆候選位置照樣通過、XZ半徑3但高度2時UsedLength3.605551、停用來源仍有連線；液體0.01秒點按實收0.075而應0.03、五次點按0.375而應0.15、0.5秒單幀約0.825而應1.5。證據保留，不只憑症狀猜修。
- HoseConnection新增明確牆阻／入管點，3m先限長再檢查前後段，阻擋時回到可行位置；統一XZ度量、無效來源清理。Motor清除被約束的外向動量；HoseView曲線碰牆改拉直，換來源不從舊位置插值。展示停用不會取消限制。
- SprayEmitter維持短按立即發射，但每批Amount改由FlowRate*dt分配；移除0.25截量；Stop／換來源補一次舊快照尾量，來源銷毀也不把舊水變新油。發射迴圈有界256，極端飽和用DroppedAmount記未發量；不改Reaction、FireField、Profiles或碰撞演算法。
- 首次整關窗口固定失敗，量出舊外框Route讓來源到窗點的斜線碰在孔洞旁1.34m；只把Route內移0.4m至室內窗緣，未放寬3m／孔洞或搬水源。保留失敗報告／圖，最終整關與重開通過，折線約2.37m。
- 22管線＋11流量＋24效果＋40方向＋43整關重開＝140項PASS；保存重開／冪等PASS；Windows x64 Mono Development建置0錯誤／0警告，已檢視實際Camera圖。真人長按／手感、多人與效能未驗收。
- 505檔基線497不變，只改4Runtime＋3Editor驗證入口＋Scene；新增8個Assets檔含meta、無刪檔／缺meta。舊Prefab／模型、Camera、角色、Profiles、Packages／Settings保留。新本機版 `Builds/HoseFluidPhysics/FireRescue.exe`；未commit／push／發布。
- 說明：`Docs/HOSE_FLUID_PHYSICS.md`；證據：`Docs/Validation/2026-10-27-hose-fluid-physics/RESULT.md`。仍不是精確3D弧長軟管、自動繞角、家具全面管線碰撞或真實流體。

## 炎上消防隊 v0.1 — 2026-10-27（主角換角色1白模；正向較遠相機）

- 使用者提供角色1／角色2，要求先換其中一個主角、上色版之後提供。檢查後選角色1貓耳／尾巴白模；角色2與先前來源SHA相同，既有長髮居民NPC及動畫保留。
- 角色1原檔10 Mesh／1425頂點，無材質／rig／動畫；原檔、ArtSource副本及Unity匯入檔SHA一致。只用外層縮放／偏移／旋轉對齊1.6m、feet0、+Z，加中性白材質，不重做造型、上色或新增動作。主角舊Capsule／Helmet停用保留；Root碰撞、工具和管線接點全保留。
- 使用者確認視角為「對齊房屋的正向俯視」。相機Pitch50不變，Yaw40→0，正交Size4.5→6，可見寬高約增加33%；沿用.18s平滑跟隨、不跟角色轉。RescueCamera角度改序列化設定，舊場景預設50/40不變。
- 保存重讀／冪等與Gameplay快照PASS；新17項角色／相機＋43項整關／重開＝60項PASS。首版測試走到門旁牆後誤測Visual關閉不能移動，依戶型改朝無阻擋戶外重測，未改Gameplay／放寬斷言，保留失敗證據。
- 主代理檢視實際渲染與Scene diff；Windows x64 Mono Development建置0錯誤／0警告，再用Computer Use實際啟動確認模型／視角，Player.log錯誤0並正常關閉。長按鍵鼠／手感仍待玩家驗收。
- 494檔基線中491不變，只改RescueCamera、當前Scene與整關報告入口；新增11 Assets檔含meta，無刪檔／缺meta。Packages／Settings／其餘Runtime／舊Prefab／模型未變，未commit／push／發布。
- 新本機版 `Builds/PlayerWhitebox/FireRescue.exe`；說明 `Docs/PLAYER_WHITEBOX_CAMERA.md`；證據 `Docs/Validation/2026-10-27-player-whitebox-camera/RESULT.md`。

## 炎上消防隊 v0.1 — 2026-10-27（允許畫面控制，玩家版點擊檢查）

- 使用者解除先前不控制畫面的限制，使用 Computer Use 開啟現有 UserCharacters 玩家版，實際檢視住宅外出生／斜角視野與使用者斧、噴槍模型，測首次左鍵拿斧、第二次揮斧、右鍵切噴槍及未接來源不噴。
- 本輪畫面工具無持續按住 WASD／右鍵介面，短按無法穩定維持 held 狀態，因此未虛報整關／NPC／噴射手感驗收；不為了操作工具改變遊戲輸入規則。保留上一輪58項自動測試與本輪UI檢查的證據區別。
- Player.log未見Exception／NullReference／Shader error／Error（0），正常關閉進入Shutdown。未更動程式、Scene、模型或數值，不重複建置；未commit／push／發布。證據：`Docs/Validation/2026-10-27-player-ui-smoke/RESULT.md`。

## 炎上消防隊 v0.1 — 2026-10-27（使用者角色白模接入；10-26實作驗證）

- `角色2.fbx` 實際只有一位長髮居民，6 Mesh、1127 原始頂點、無材質／骨架／動畫。使用者同意先用這份；保留原檔及 SHA 相同副本，不虛構第二種角色。消防員保持既有外觀。
- 衍生模型保留原拓樸、加七種基本色、18 骨 Generic Rig 與 Idle／Run 循環，對齊 1.5m、腳底 y=0、+Z 朝向。首輪分色／權重錯把臉和手當衣服，按實際大頭短身比例修正，已檢視修正後 Blender 與 Unity 離線圖。
- 只接入 TutorialGreybox 目前住宅 NPC 的 `Visual/User Resident 2`，舊 Capsule 停用保留；重用 CharacterLocomotionAnimation，不新增或修改 Runtime。NPC Controller、尋路、救援、消防員／工具／管線／噴射皆保留。
- Unity 初次驗證修正兩個 Editor API 編譯錯誤；另查明 BakeMesh 預設縮放加 TransformPoint 重複套用 .599 倍，依本機 Unity API 文件改用補償縮放檢查，沒有改錯原模型尺寸或放寬斷言。失敗日誌保留在 Logs。
- 保存重讀／重跑冪等 PASS；角色動畫 15＋整關／重新 Play 43＝58 項 PASS。Windows x64 Mono Development 建置 0 錯誤／0 警告，`Builds/UserCharacters/FireRescue.exe`。離線 Direct3D11 渲染已人工看圖，沒有操作使用者視窗或啟動玩家版；硬體輸入／手感待使用者驗收。
- 466 檔基線中 464 不變，只修改當前 Tutorial 場景與整關驗證的報告入口；新增 28 個 Assets 檔含 meta，沒有刪除或缺 meta。原始角色 SHA 與副本一致，舊 Prefab／模型／Runtime／Packages／Settings 不變。未 commit／push／發布。
- 模型文件：`Docs/USER_CHARACTERS.md`；人工清單：`Docs/PLAYER_ACCEPTANCE_2026-10-26.md`；證據：`Docs/Validation/2026-10-26-user-characters/RESULT.md`。下一步等玩家試玩噴射與角色，再依回饋調參，暫不新增大型系統。

## 炎上消防隊 v0.1 — 2026-10-26（噴射效果獨立調校；無畫面控制）

- 每種 SprayProfile 新增獨立的滅火力、推力與落地殘留量倍率（0～4），預設全為 1，保留原關卡數值、方向射程與接管操作。只有水能推動物體；油不滅火、水不滅油鍋、乾粉不加濕。
- 飛行樣本保存發射當下的效果設定，修改 Profile 不會追溯改動已在空中的噴射。殘留量 0 不新增／刷新殘留計時，但可獨立滅火。歷史 API 保留中性倍率相容。
- Unity 6000.5.0b9 背景編譯、三資產保存重讀／冪等驗證、24 項效果測試＋43 項住宅整關與重開全部通過。Windows x64 Mono Development 建置 0 錯誤／0 警告，`Builds/SprayEffectTuning/FireRescue.exe`。
- 本輪不操作畫面、不截圖、不啟動玩家視窗，不宣稱鍵鼠／視覺／手感驗收。未改場景、碰撞、模型、Prefab、Packages 或 ProjectSettings；未發布。參數見 `Docs/DIRECTIONAL_SPRAY.md`，證據 `Docs/Validation/2026-10-26-spray-effect-tuning`。

## 炎上消防隊 v0.1 — 2026-10-26（方向噴射、飛行與殘留；10-25開始）

- 依使用者澄清，「持續多久」指空中／地面停留，不是長按上限。滑鼠只決定方向，移近移遠不指定落點；水、油、乾粉各有獨立 ScriptableObject 設定射程、擴散、弧線、空中時間及殘留時間，保留按住連噴與原分段裝備／接管控制。
- 新增有上限的飛行樣本、逐段球形碰撞與只讀 Particle View；鬆手、換工具、斷管後已噴出的內容繼續飛行。落地後由 FireField 計時，不依賴美術。水保留濕度、油可滑／燃燒且到期清除，粉末殘留僅呈現、不新增持續滅火。
- 審查修正近游標被舊 deadzone 強制改朝向、小 footprint 在格角無反應、密集碰撞查詢滿額漏近處物體。新增剖面牆專用遮擋，保留人物／家具真實碰撞及明確窗口開孔；噴嘴伸牆後也不生出穿牆水。
- 住宅實景第一次新牆阻回歸失敗：窗口框在外側，實際內牆距框 0.353m，原開孔深度不足。依量測擴充開孔深度並存為場景 override；沒有放寬窗口寬高、3m 管長或跳過滅火斷言。最終整關與重新 Play 通過。
- 依 Unity 實作／驗證流程保留歷史場景 opt-in 相容，只有 TutorialGreybox 啟用新模式。主代理檢查實際 diff、住宅噴射畫面及三類自由飛行圖；自動 Play Mode 40＋43＋25＋21＝129 項 PASS，Windows x64 Mono Development 建置 0 錯誤／0 警告。
- 445 檔修改前基線中 434 hash 不變，只變動 9 Runtime、1 Editor 驗證與 Tutorial 場景，無刪除；新增腳本／設定與 meta。既有模型、Prefab、GUID、Packages、ProjectSettings 保留。尚未做本輪實體鍵鼠手感／多人／效能量測；目前僅簡化點狀噴射視覺。
- 本機測試版：`Builds/DirectionalSpray/FireRescue.exe`。參數與限制：`Docs/DIRECTIONAL_SPRAY.md`；完整證據：`Docs/Validation/2026-10-26-directional-spray/RESULT.md`。未 commit／push／更新 README 或 GitHub Release，已發布下載版未覆蓋。

## 炎上消防隊 v0.1 — 2026-10-25（精簡F鍵說明）

- 依使用者要求，README與Release操作表刪除窗口固定／解除說明，F僅保留「在來源旁接管、改接或拔管」。本輪只改公開文字，不移除窗口機制或重建遊戲。

## 炎上消防隊 v0.1 — 2026-10-25（下載文字定稿）

- README與Release的「下載與執行」僅保留使用者提供的Windows下載／解壓／執行文字，移除其他開啟方式與補充句；操作表、遊戲與下載檔案不變。

## 炎上消防隊 v0.1 — 2026-10-25（精簡公開說明）

- 依使用者要求，README與Release正文只保留「下載與執行」及「操作」，保留遊戲名稱。移除首頁的介紹、截圖、流程、規則、架構與驗證段落；技術／驗證原始紀錄仍保留在Docs，不變更遊戲檔案或下載連結。

## 炎上消防隊 v0.1 — 2026-10-25（公開名稱與介紹調整）

- 依使用者要求，公開遊戲名稱改為「炎上消防隊」，同步README、發布頁與專案介紹；既有儲存庫網址、Release標籤及Windows下載檔名保留。
- 對外介紹移除指定的NPC逃生／安撫說明。不變更NPC規則、核心程式、場景或既有Windows二進位檔；本輪為命名與文字更新。

## 消防遊戲 v0.1 — 2026-10-25（公開 GitHub 交付準備）

- 使用者明確要求將目前進度上傳 GitHub 並給公開連結。沿用既有公開儲存庫，不建立新倉庫、不改名、不強制推送。整理 README 的開啟方式、Windows下載、遊戲內容、控制與限制；保留歷史工作紀錄。
- 補齊住宅整合 RESULT。最終測試數為64項（原60項再加4項F窗口邊界），Windows build為0錯誤／0警告；Windows實體鍵鼠操作被使用者Escape中斷，未標示為通過。
- 發布分開為 Unity 原始碼與 Windows x64 ZIP；不提交 Library／Temp／Logs／UserSettings／Builds／Archive，另排除Python快取、Blender自動備份、原始process log與環境密鑰檔。未加入或替使用者決定開源授權。
- 公開提交使用該 GitHub 帳號的 noreply 作者信箱，避免新增提交公開個人郵箱；不改全域 Git 身分。既有已公開歷史不重寫。
- 已完成公開推送，程式提交 `b0a45fb`，發布標籤 `v0.1.0-prototype`；Windows ZIP共64,470,412 bytes。匿名下載與README均HTTP200，遠端大小／SHA-256一致。連結與發布證據見 `Docs/PUBLIC_RELEASE.md`。

## 消防遊戲 v0.1 — 2026-10-25（破門、3m整關、逃生與統計）

- 依使用者五項清單完成核心整合，保留最新「不需安撫」規則。使用 Unity 實作／驗證流程約束修改邊界；核心、碰撞、Visual 獨立。
- 新增三刀門、每次揮砍一次傷害、單次破壞事件；門模型可獨立替換，破後玩家及NPC能實際穿過。
- 原戶型及水箱位置不動，北移測試窗並配置浴室西側NPC及火路障。路由實測2.87m，不放寬3m；F重疊時優先較近窗口，不搶走其他來源換接。
- NPC沿用既有BFS／CharacterController，加入ObjectFire危險區與途中重新判斷。GameManager同時計地板與物件火、去重來源引用，救援完成恰一次，另提供LevelComplete觀察。
- 實際Unity編譯、場景保存重開、重複安裝不覆寫通過；Play Mode整關39項＋重開4項＋針對性17項共60項PASS。先後遇到馬桶本體遮水與測試把F換油誤當拔管，修正操作路線後通過，未削弱碰撞或改成直接滅火。
- 當輪基線沿用前回合432檔 `2026-10-24-residential-integration/baseline.json`；保留原dirty工作樹、模型／GUID，不commit。最新可玩路線與Windows／鍵鼠結果在 `RESIDENTIAL_PLAYABLE_LOOP.md`、`Validation/2026-10-25-residential-integration/RESULT.md`。

## 消防遊戲 v0.1 — 2026-10-24（移除安撫，NPC自動逃生）

- 使用者要求「路通就自己走」。移除NPC的WaitingForHelp、IsCalmed、TryCalm及安撫距離／視線檢查；開場直接等待安全路線，路通即自行離開，遇到阻路等待恢復。
- 移除LocalPlayerInput的E鍵讀取與NPC互動引用，舊calm命令參數及survivors初始化參數僅為既有呼叫相容保留並忽略。WASD、F、左右鍵噴槍／斧頭規則不變。
- 沿用現有FireField安全門檻、四方向尋路、CharacterController碰撞及救援事件，不要求全場火全滅，也不因玩家距離決定啟動。開場已經路通就直接逃生，不人工加延遲或新障礙。
- 僅局部修改Runtime並同步7份舊驗收的安撫相關案例，新增自動逃生針對性測試。既有Scene／Prefab／美術／GUID／Packages／Settings不修改。依Unity實作與驗證流程，邏輯與呈現仍分離。
- 基線與本輪結果：`Docs/Validation/2026-10-24-npc-autoescape`；修改前備份：`Archive/NpcAutoEscapeBaseline-2026-10-24`。驗證完成狀態以該目錄`RESULT.md`為準，歷史通過報告不覆寫。
- 實際Unity編譯及Play Mode完成：自動逃生18項、Handling回歸25項，共43項PASS，兩程序exit0。真Tutorial住宅NPC保持原Autonomous Update、火場模擬且無E命令，自行走到原出口；fixture確認火／牆受阻及清除後真正抵達、途中起火停止再恢復、玩家擋路不穿越、Visual停用與完成事件恰一次。
- 430檔基線中421不變、9個腳本修改、新增2個驗收資產檔，無刪除／Missing Meta；Scene、Prefab、模型、既有GUID及Settings不變。其他歷史驗收只遷移API及編譯，不宣稱全部已重跑；未做Player build或實體鍵鼠驗證。

## 消防遊戲 v0.1 — 2026-10-24（噴槍、白色3m管線與分段點擊；10-23開始）

### 完成內容

- 使用者`消防管.blend`實際為噴槍：評估原7份mesh後匯出FBX，.55m／4247三角形，保留黑色本體、握把、金屬圈；舊Primitive噴槍停用備份。柔性白管仍由程式呈現，不用噴槍FBX假裝管線。
- 供應管長改3m、噴流仍6.5m；新增後端Hose Inlet，前端Nozzle獨立，Gameplay接點不置於模型內。來源2m內以同一最近可達候選畫金圈，已接藍圈，離開隱藏。
- 右鍵先拿出、下一下接來源、之後點／按住噴；左鍵先拿出、下一下揮一刀、按住連砍。裝備／接管的第一次長按不得直接啟動動作；切回已接噴槍先拿出再噴。雙鍵右優先，失焦／暫停解除，F與E保留。
- 依Unity實作／驗證技能維持輸入、狀態、模型分離；新增Pressed／Held共用命令入口，歷史低階API保留，不重寫反應或NPC系統。

### 驗證與發現

- 真Unity6000.5.0b9匯入／編譯／保存重開／冪等安裝PASS；新點擊操作與住宅實景43項、水反應回歸25項，共68項Play Mode通過。主代理檢視實際Game Camera金圈、藍圈、白管／噴流畫面與關鍵diff。
- 首輪39項後因測試要求走到3m外目標而誤判；實際角色已正確停住。只修driver為持續推界線及最後45幀穩定檢查，未弱化3m限制或改Runtime來通過。
- 基線419檔中只改5個Runtime與Tutorial場景，其餘413hash一致；新增11個Assets檔含meta，無刪除／Missing Meta。舊Prefab、戶型、GUID、Packages、Settings不變，未commit。
- Downloads原檔在匯出快照後有另存、檔案hash不同；只讀比對確認評估後的7份幾何、材質、變換與尺度一致，沒有覆寫原檔或使用者Blender視窗。細節`source-comparison.txt`。
- 操作`Docs/NOZZLE_CONTROLS.md`；完整結果`Docs/Validation/2026-10-23-nozzle-controls/RESULT.md`；備份`Archive/NozzleControlsBaseline-2026-10-23`。

### 進度與剩餘

- 已完成接水／普通火、油鍋／乾粉、單窗口路由系統與本次新工具操作；消防斧破門尚未完成。教學流程暫不做。
- 3m短於原水箱到西窗約4.8m，現場舊路線不可玩；沒有擅自移來源或放寬距離。下一輪需調整來源／窗口配置並重走整關／NPC逃生，不用歷史13m成功冒充3m整關完成。
- 無一般管線碰撞／自動繞牆、正式握持動畫、多人；未測實體鍵鼠手感或Player build。本次實景反應目標只存在於Play Mode，不新增永久關卡內容。

## 消防遊戲 v0.1 — 2026-10-23（窗口導管；10-22開始）

### 完成內容

- 依四機制順序接著做窗口傳管，不加破門或教學UI。浴室西側外牆新增Primitive青色窗框、窗外普通火測試木塊，原戶型、牆碰撞與.blend不改。
- `HoseWindow`保存Route／Interaction；`HoseConnection`每人持有單一窗口與來源。F固定／解除，來源互動優先；換接／斷開清路由，停用／刪除窗口回退。固定後依XZ來源→窗口→玩家折線計算13m與最後支點移動限制，舊直線API／規則保留。
- `LocalPlayerInput`只新增可用窗口清單並轉交F；`HoseView`兩段36點、窗口頂點精確固定，其餘平滑。短段下垂與側擺依段長限幅，玩法／視覺不互相依賴。窗口Anchors與Visual獨立，換模型不改玩法。

### 發現與修正

- 實測前門門板擋住出門左轉，向南繞又超出13m，改走既有後門進庭院，不移門或放寬長度。舊地圖測試落點被新增乾粉瓶佔用，另繞來源東側。兩份失敗證據保留，實景驗證沒有用傳送角色略過通行。
- 47項首輪通過後仍檢視真Game Camera，發現短管段下垂穿窗台。只對固定路由按段長限幅，補窗口附近線段／窗台淨空檢查，重跑最終50項通過；沒有把「折線頂點存在」當成完整視覺驗收。
- 審查中先修C#區塊同名區域變數、已刪除Unity Object回退、過長路由測試其實只測到距離、近共線位置不應斷言大於直線、及刪除窗口前需真的重新選取等問題。

### 驗證與保護

- Unity6000.5.0b9實際編譯、Scene／Prefab保存重開、重跑不覆寫PASS，exit0。窗口50項、水27項、乾粉36項Play Mode通過；結果與執行順序詳見 `Docs/Validation/2026-10-22-window-hose/RESULT.md`。
- 從出生點實際進屋F接水，繞後門／庭院到窗外固定，沿牆走動，Game Camera螢幕瞄準後RMB滅火；13m約束在z10.63停止而非撞邊界。另測獨立玩家API狀態、Visual停用不影響機制、實體牆不能穿、斷接無殘留路由。
- 402檔基線只改3個既有Runtime和Tutorial場景，其餘398檔hash一致；新增17個Assets檔含meta，Missing Meta=0，無刪檔／既有GUID變更，原Prefab／模型／Packages／Settings保留。Scene只有171行新增，未commit／push／清理工作樹。
- 備份 `Archive/WindowHoseBaseline-2026-10-22`；操作與模型合約 `Docs/WINDOW_HOSE_GAMEPLAY.md`。舊水／乾粉回歸證據已備份並恢復，不拿本輪截圖冒充上輪畫面。
- 未測硬體鍵鼠、Player build或多人；保留既有CS0618警告。仍是無限來源、手動單窗口，沒有一般管線碰撞／自動繞牆，其他牆角仍可能穿管。下一步才是消防斧破門。

## 消防遊戲 v0.1 — 2026-10-21（使用者消防斧＋油鍋／乾粉）

### 完成內容

- 先接入使用者 `D:/Downloads/消防斧.blend`，再依「下一步繼續做」加入油鍋／乾粉。乾粉先採家用乾粉滅火器，沿用F接來源、右鍵噴射；先做水無效、乾粉有效，不加入爆炸、容量或教學UI。
- 油鍋位於既有流理台右端，乾粉來源在其右側主空間；沒有重建住宅。來源與鍋子皆是Greybox Prefab，Gameplay／Collider在root，接點在Anchors，模型在Visual。原水箱、沙拉油瓶、NPC、地板火與計分不重寫。
- 增加ElementReceiver反應入口、ObjectFire物件火種類／強度與ObjectFireView；乾粉每單位減.5強度，水只減普通物件火，鍋火不受水抑制。普通FireField另支援乾粉減火而不加濕；乾粉不推物，沿用牆阻，不把檯面鍋火投影到地板。
- 為檯面接收器補滑鼠表面瞄準，其他位置保留地面瞄準。沒有目標鎖定、世界文字或新UI。Kind舊Water=0、Oil=1不動，DryPowder追加2。
- 消防斧六個Mesh是同一把斧頭的拆件，不是三把備份。保留Skin／Subdivision評估與原材質，單斧16,844三角、約.72m，柄尾在握點下.12m；FBX只放Visual，沒有物理或玩法Component。原Handle／Head停用留作回退，原Axe Pivot與輸入／命中程式不動。

### 檢查中發現與修正

- 首輪匯出在切到空場景後才取depsgraph，漏掉柄部修改器且預覽空白；改在原場景先烘焙。最終檢視真正Blender網格與Unity Game Camera畫面，不用概念圖代替。
- 避免先轉Y-up再由FBX二次轉軸；另核對刀刃原始頂點在source+X，將寬刀刃轉向工具+Z。QA需在完整Prefab掛點座標檢查，不能取FBX內部root座標抵消匯入轉換；補上刀刃材質頂點方向驗收。
- Unity6000.5新API把GetInstanceID及EntityId隱式轉int列為編譯錯誤，安裝快照改用GetEntityId().ToString()。兩次錯誤log保存，並非忽略編譯失敗。
- 審查測試時修正單位乾粉誤判全滅、隔離測試碰撞體留在走路路線、未等物理步就判斷無推力、及靠近舊油瓶時按F其實換來源而非斷接。修好夾具／站位後再驗收，沒有放寬功能斷言。

### 驗證、保護與限制

- Unity6000.5.0b9實際匯入／編譯／Scene與Prefab保存重開／重跑不覆寫；斧頭16項、乾粉36項、水實景27項、水反應25項Play Mode，共104項。最新詳細結果見 `Docs/Validation/2026-10-21-axe-powder/RESULT.md`。
- 乾粉實景不是直接呼叫滅火API：共用輸入指令實際由屋外走進浴室F接水、拉管到廚房，依GameCamera螢幕位置瞄準鍋子，再換來源／持續乾粉／鬆鍵／斷接。補真噴流牆阻與完整Visual停用仍可滅；水推桌及薄牆水花回歸也測過。
- 基線370檔中只有5個既有Runtime與Tutorial場景改動，其他364檔SHA256相同；新增32個Assets檔含meta，Missing Meta=0，沒有刪檔或變更既有GUID。舊Prefab／其他場景／原模型／Packages／Settings保留，未commit／push／清理工作樹。
- 原消防斧與副本hash均 `2D5B151C556CEDAED19F1BC50B1C4D8EBFE4F41D25C0938590C3F5635D58F4EF`。備份 `Archive/AxePowderBaseline-2026-10-21`；水上回合驗收保存在 `Archive/WaterValidationBeforePowder-2026-10-21`。
- 仍是單人、無限來源、13m直線供應管且可穿牆。獨立鍋火尚無地板蔓延／復燃／NPC額外條件；無窗口路由、破門、正式握持動畫或教學流程。未測實體鍵鼠或Player build；已有舊CS0618警告。下一步窗口傳管，再做破門。

## 消防遊戲 v0.1 — 2026-10-21（住宅水機制；暫不做教學）

### 完成內容與方向

- 依最新手繪圖改為先完成四個遊戲機制，不做教學流程／UI／步驟鎖定。保存參考圖與新路線 `Docs/RESIDENTIAL_GAMEPLAY_ROADMAP.md`；油鍋／乾粉、窗口傳管、斧頭破門待後續，不沿用舊油教學方向。第五點氣體／通風及火傷／復活備註未實作。
- 保留第一關.blend戶型；在主空間配置3個相鄰普通火格，把可推茶几移到容易練習的位置。場景燃料消耗、自然減弱與蔓延速率各.01，留出找水時間。WaterGameplayBuilder只首次配置，重跑不覆寫手動調整。
- ElementReaction加入水花可達性：撞靜態Layer8固體停止地面水花，直接地面命中逐格檢查牆阻。FireField保留舊3參數ApplyWater，增加Predicate版本；不依賴模型或物理查詢，保持玩法／呈現分離。
- 水推家具可設定waterPushImpulsePerUnit=48，明確保存到FireSystem Prefab。沒有改家具質量、摩擦、Collider或其他8個Prefab；沒有新增Runtime管理器或套件。

### 發現與修正

- 真Play Mode重現「水柱撞牆停住，但.95m水花熄滅牆後火」；原失敗證據保留。修正同時涵蓋地面近牆水花，沒有只處理正面撞牆。
- 實景發現原每幀小推力推不動貼地茶几；舊測試一次累積大impulse或抬高物件不能證明連續噴射。新測試在地面上以60Hz持續噴射，固定物理步量測。係數24／36／48／72的位移分別約.003／.049／.467／1.252m，選48。
- Unity首次匯入新增序列化欄位的預設18保留在Prefab快取，光改C#初始化值不會更新既有實例。把48正式保存為Prefab參數，重開／重跑驗證；僅初始化尚無保存值的資產，不覆蓋使用者已保存設定。
- 新測試最初未匹配Prefab實例的(Clone)名稱；修正測試夾具並保留失敗檔。檢查也將高於.8m牆頂的瞄準降低，確保測的是撞牆，不是越牆。未刪除或放寬負向斷言。

### 驗證與保護

- Unity6000.5.0b9真編譯／匯入／Scene與Prefab保存重開／冪等安裝PASS。最終水反應25項、住宅實景27項、原住宅40項，共92項Play Mode PASS，4個入口皆exit0，最終log無C#錯誤或runtime例外。
- 實景用與輸入共用的TickCommand實際從屋外進屋、F接馬桶水箱、拉管回主空間、RMB持續熄滅火、推桌約.99m、鬆鍵停止／F斷管後無噴流。火模擬保持啟用；不是直接呼叫ApplyWater代替操作。
- 反應測試驗證無來源不滅火不推物、薄牆後火不受水花影響、牆後物體不被推、同側地面仍濕、停用火外觀仍可滅火。水反應貼地3kg物體位移.444m；Game Camera截圖已檢視。
- 既有364個Assets／Packages／Settings檔案中4個改動（2個Runtime、Tutorial場景、FireSystem Prefab），360檔hash相同；Prefab差異只有1個新增參數。原模型／GUID／其他場景／Packages／Settings未改，Missing Meta=0，未commit／push／清理工作樹。
- 證據 `Docs/Validation/2026-10-21-water-gameplay`；沿用前一回合 `Archive/GreyboxStep5Baseline-2026-10-20` 備份，另補FireSystem.prefab。操作說明 `Docs/WATER_GAMEPLAY.md`。
- 未做硬體鍵鼠、Windows Player build或多人；舊CS0618警告仍在。管線仍可直線穿牆，窗口傳管尚未做。這是水機制可玩驗證，不是完整教學關卡完成。

## 消防遊戲 v0.1 — 2026-10-20（使用者第一關戶型＋教學第四步）

### 完成內容

- 依最新授權以 `D:/Downloads/第一關.blend` 實際網格替換Tutorial地圖；保留原格局，不套回舊三房。原檔與開啟中的未儲存Blender工作未改。來源副本在 `ArtSource/LevelOne`；使用獨立禁用autoexec的Blender程序轉資料，再產生Unity Mesh資產。
- 遊戲副本放大14倍至約17×18m，補地板與邊界、.8m可見剖面牆、五扇固定開門、最低限度Primitive家具、馬桶水箱、沙拉油瓶、角色與出口。舊Step2／Step3保留但停用，原ResidentialFire／FireRoom與九個Prefab不動。
- 新控制：WASD螢幕方向；LMB按住連續揮斧；RMB按住拿管噴射，無來源不出流體；F接／換／解來源，E安撫。雙鍵右管優先；放開停止且保留裝備；失焦／暫停／停用停止。
- 新FirefighterTools掌管.55s揮砍週期、45%最近碰撞體命中、跳過自身與斧／管互斥。FirefighterToolsView只呈現裝備和向前揮動，拿斧時連接管線仍可見。不新增傷害、破壞、正式動畫、UI或教學5–9。
- Gameplay／Visual分離：MeshCollider與Visual使用不同Mesh資產；工具玩法與命中不依賴Renderer、模型名稱或動畫事件。來源／噴嘴接點沿用；LocalPlayerInput保留舊住宅六參數與左鍵噴射，新增七參數工具命令。

### 發現與改進

- 第一輪把牆切割後所有邊界直接封口，誤封房間成低天花板。改保留牆原本頂面拓樸，門框只切掉門楣；實際畫面與角色重測確認。
- 原浴室切洞深度不足，門口仍殘留薄牆。遊戲匯出副本只加深該切洞法向三倍，保留門寬；原檔不改。
- 原切洞底面約高於地面3.8mm，玩家能跨，但NPC地面淨空查詢拒絕路徑。匯出副本將切洞向下延伸穿過地面，NPC核心不改；過程也修正Blender變換更新順序。
- 審查工具diff時修正最小.75m瞄準校正未傳到噴射器的回歸；審視動作修正斧頭向後轉為向前揮。測試增補真W／斜向位移、地板支撐、連續兩週期與工具View切換。

### 驗證結果

- Unity6000.5.0b9真編譯／匯入／安裝／保存重開／序列化接線／重跑不覆寫PASS，exit0。
- 新工具 `FirefighterToolsValidation.BatchRun`：**37項Play Mode PASS**，exit0。含位移、斜向限速、最近命中／自身排除、來源切換／牆阻／13m、工具互斥、失焦／暫停／停用與視覺移除。
- 新地圖 `UserLevelOneValidation.BatchRun`：**40項Play Mode PASS**，exit0。真正通過五扇門及後方大開口、接水噴射、拉管切油、揮斧、NPC自主穿門出屋；1005移動幀檢查固定鏡頭與胸部可見；隱藏所有架構Visual後碰撞仍正常。
- 舊住宅 `HandlingValidation.Run`：**27項Play Mode PASS**，exit0，含WASD、近距離瞄準、停止、油地與牆、互動遮擋、玩家堵路與恢復。沒有重存舊住宅。
- 擷取7張真Unity截圖，檢視總覽、噴水與揮斧；不是用概念圖當完成證據。證據 `Docs/Validation/2026-10-19-greybox-step4`（沿用工作回合起始日期），失敗報告保留。當前指南 `Docs/USER_LEVEL_ONE_STEP4.md`。
- 修改前289個Assets／Packages／ProjectSettings檔案中，只有LocalPlayerInput與Tutorial場景變更；其他287檔SHA256相同。原.blend與來源副本SHA256均 `CAB169D02A78BC7AF1C7416B88591E382C4444C438F7DE659429730AD6993351`。另加本輪腳本／材質／網格；沒有修改既有GUID、套件或Build Settings，未commit／push／清理dirty工作樹。
- 仍有既有CS0618警告；本輪最終無C#編譯錯誤／Play Mode例外。未驗證硬體鍵鼠、Windows Player build或多人。

### 下一步界線

完成到第四步，還不是完整教學關卡。第五步才加入水教學／初始火／推物條件；後續仍需油、NPC教學順序與完整流程。管線仍可能直線穿牆、來源無限，斧頭尚無破壞或傷害。

## 消防遊戲 v0.1 — 2026-10-19（教學 Greybox 第三步：住宅與跟隨相機）

### 完成內容

- 使用者授權第三步。以 Primitive 建立16×14m三房一廳一衛、開放廚房、走廊、前門、外部出生點／出口與邊界；床、沙發、可推茶几、流理台、衛浴及兩個窗戶標記保持 Blockout。
- 地圖放在 `TutorialGreybox/Step3 Residential Layout`；第二步組裝保留但停用，原 ResidentialFire／FireRoom 不重建。房門1.8m、走廊淨寬2.08m、牆高.72m厚.32m，低牆不整片消失。
- 馬桶水箱與沙拉油瓶沿用來源Prefab；油瓶視覺、Outlet與瓶身Collider升至.9m流理台，root及低位Interaction不跟模型移動。所有新增實體Collider留在root，Visual可替換。
- 相機復用既有 RescueCamera，固定50°俯角／40°水平角、.18s SmoothDamp，正交Size4.5，追蹤玩家玩法root。只看近旁房間，沒有自由旋轉、世界文字或正式UI。
- `TutorialGreyboxLayoutBuilder` 只首次安裝；已有配置時不保存或重建，Prefab override明確保留。停用階層建立牆時用作者尺寸生成Bounds，避免inactive Collider.bounds為空；牆與完整火格相交後標記防燃。本步無初始火、沒有新增NPC或元素規則。

### 驗證與實際結果

- Unity6000.5.0b9實際編譯／場景安裝exit0；同輪讀回保存場景、重跑安裝不覆寫通過。
- `TutorialGreyboxLayoutValidation.BatchRun`：**68項真Play Mode檢查通過、exit0**。實際Motor走過正門、三個臥室門、浴室門、客廳／廚房；碰撞量測門口1.80m、走廊2.08m；水箱與油瓶符合既有可達規則。
- 路線上1,039幀檢查1.2m高上半身到相機方向的視線；移動時角色偏離畫面中心最大.058 viewport；固定角度、平滑追蹤、停止後收斂通過。關閉全部Visual後牆仍擋住玩家，恢復後牆保持可見。
- 沿用NPC規則，在無火地圖安撫後自主穿過臥室／走廊／客廳／正門抵達外部出口。這是地圖幾何驗收，不代表第七步火場逃生教學已完成。
- 擷取六張實際畫面（總覽、屋外、客廳、臥室、浴室、廚房），已人工檢視總覽及主要Game Camera。總覽用獨立臨時相機，不是正常遊戲視野。
- 修改前保存場景／文件至 `Archive/GreyboxStep3Baseline-2026-10-19`；Assets／Packages／ProjectSettings共267個基線檔，只有Tutorial場景改動，其餘266檔SHA256相同。包含所有Runtime、九個Prefab、正式美術、原場景、GUID與Build Settings。
- 報告／截圖：`Docs/Validation/2026-10-19-greybox-step3`；指令／配置：`Docs/GREYBOX_LAYOUT.md`。新增兩個Editor腳本及九個平色材質，無新套件。既有CS0618舊API警告仍在，無新增C#錯誤或runtime例外。

### 範圍界線

- 本輪只做第三步。WASD／左鍵斧／右鍵管的裝置操作仍待第四步；目前Play沒有鍵鼠操控，測試以共用Motor API移動。
- 第四至九步、完整火場教學、Player build、實體輸入與多人未驗證。第二步161項分離／40項住宅回歸屬歷史，因核心及舊場景未改，本輪沒有重跑。
- 未commit／push／發布；既有髒工作樹及舊刪除狀態完整保留。

## 消防遊戲 v0.1 — 2026-10-12（教學 Greybox 第二步：Gameplay／Visual 分離）

### 完成內容

- 使用者授權第二步。沿用已有水油／移動／NPC 規則，新增 `Greybox/Prefabs` 九個 Primitive 元件：Player、Resident、WaterSource、OilSource、Pushable、FixedObstacle、Ground、FireSystem、Exit。
- 每個元件的 Collider／Rigidbody／玩法資料固定在 root，外觀在 Visual。Nozzle／Interaction／Outlet／Arrival 接點在獨立 Anchors；Gameplay 不藉模型名稱、Renderer bounds 或骨架尋找物理／射線位置。呈現可以讀玩法，玩法不依賴呈現。
- `SprayEmitter` 增加可配置 Nozzle anchor；`HoseConnection`／`FluidSource` 增加低位互動接點，仍維持 root 的接管距離／管長。舊場景欄位空時使用原公式。`FireFieldView.field` 加序列化，使 View 能在子節點讀 root 模擬；`HoseView.OnDisable` 關閉管線並重置插值。其餘元素規則、移動參數、NPC 逃生與輸入不重寫。
- `GreyboxPrefabBuilder` 用明確碰撞尺寸建立資產，不從正式模型 bounds 推算。根節點先停用、接好場景引用後才啟用；加入 `TutorialGreybox/Step2 Test Assembly`，提供12m平面測試組裝。建立工具只補缺少資產／組裝，不覆寫現有手動修改。
- 這輪沒有三房一廳一衛地圖、教學 UI、斧頭或 LocalPlayerInput。新 WASD／左斧／右管仍是第四步規格，現在組裝由測試命令驅動；第三步才製作完整 Greybox 住宅。原住宅及正式模型不重建。
- 模型替換與引用設定說明：`Docs/GREYBOX_MODEL_CONTRACT.md`。更新計畫與開發上下文；原版本內容保留。

### 實際驗證

- Unity **6000.5.0b9** 真編譯／資產匯入成功，九個 Prefab 的序列化邊界檢查 PASS：Visual 無 Collider／Rigidbody／玩法腳本，root 邏輯引用不指向 Visual，沒有 FBX 依賴。報告 `Docs/Validation/2026-10-12-greybox-step2/prefab-contract.txt`。
- 新 `GreyboxSeparationValidation` 在臨時空場景建立真 Prefab 組裝。原 Primitive、關閉全部 Visual、刪除後用改名／不同位置及縮放的 Renderer 替換，三種情況共 **161 項 Play Mode 檢查通過**，exit **0**。包含實際 Motor、13m 約束、接水／切油、射線落地滅火至安全值、油地滑動、NPC 真正自主尋路至出口與 Manager 計數；也檢查 Collider／全部接點保留、火場 View 重建、View 停用後模擬仍可 Step。
- 關閉外觀負例：固定障礙仍擋移動，牆後火不受噴流命中，水仍推動真 Rigidbody。初次推物檢查在僅一個 .02s 物理 tick 後要求位移>.1m而失敗；保留初次報告，增加命中 Collider 檢查及多個真物理 tick 取樣，未降低位移門檻或修改玩法。最終 `.14s` 量得 `.2254m` 位移。主代理檢查並修正測試取樣，原失敗與最終報告皆保留。
- 原住宅 `CharacterBatchLaunch.Residential` 本輪 **40 項 Play Mode 回歸通過**，exit **0**：接水箱／拉管／滅火／居民穿住宅自主逃生、油地／助燃、牆阻、水推玩家與家具仍正常。持久副本 `residential-regression.txt`；不是引用10-07歷史結果。
- 主代理檢查實際 Runtime diff、Prefab／Scene 內容與驗證結果。既有驗證器 obsolete API、背景授權 token 更新訊息仍保留；最終通過批次無 C# 編譯錯誤或新的 gameplay 例外。未做 Windows Player build、實體鍵鼠、多人與完整教學驗收。
- 最後重新載入已保存 Tutorial 場景，Motor／噴射器／來源／兩種 View／NPC出口／Manager 的跨 Prefab 引用均解析成功，`GREYBOX_PREFAB_CONTRACT_PASS`、exit0；重跑保留已有組裝。基線224檔中只有核准的五個 Runtime 檔及 Tutorial 場景變更，其餘 **218／218** hash相同，包含原住宅／正式模型／Packages／ProjectSettings；所有新增資產都有 Unity 產生的 `.meta`。詳見 `preservation.json`。
- 修改前範圍備份 `Archive/GreyboxStep2Baseline-2026-10-12`，完整保護清單 `Docs/Validation/2026-10-12-greybox-step2/baseline.json`。未 commit／push／發布；保留原有髒工作樹。

### 下一步

第三步：以這些元件製作三房一廳一衛 Greybox、門口／走廊通行尺度與斜俯視相機。完整模型可等之後替換，不阻擋關卡工作。

## 消防遊戲 v0.1 — 2026-10-12（教學 Greybox 第一步：基線與獨立場景）

### 授權與完成內容

- 使用者要求先用 Primitive／ProBuilder 做完整可玩教學，讓正式模型日後能直接替換；先列出九步與驗收條件，本輪只核准第一步。新操作要求 WASD 移動、左鍵拿出消防斧並揮砍、右鍵拿出消防管並噴射，已記錄於 `Docs/TUTORIAL_GREYBOX_PLAN.md`，本輪不提前改 Runtime 或製作斧頭。
- 保存目前 HEAD `98ae6ba9c5d3efeb6cb23fc2a7a0ae9e1472ea33`、髒工作樹、版本／套件／Build 場景與220個既有檔案 SHA256：`Docs/Validation/2026-10-12-greybox-step1/baseline.json`。可復原備份 `Archive/GreyboxBaseline-2026-10-12-0042` 共224檔，含既有 Assets／Packages／ProjectSettings 與工作文件，不含快取。
- 新建 `Assets/FireRescue/Scenes/TutorialGreybox.unity`，只有 Environment／Actors／Sources／Objectives／Presentation 用途區段，以及48°／40°正交相機與燈光。尚無地板／房間／人物／來源／火／教學 UI，不宣稱為已可玩教學。
- 新增 Editor-only `TutorialGreyboxSetup`；選單先提示保存，目前場景保存或放棄後才切換；教學場景存在時只開啟，絕不重新生成。Unity 產生場景與腳本 `.meta`，不手編場景 YAML。不新增套件，不改預設 Build 場景，不呼叫全住宅重建工具。

### 驗證與修正

- Unity **6000.5.0b9** 基線匯入／編譯檢查 exit **0**。第一輪工具編譯成功，但建立失敗：batch 預設未儲存空白場景不允許 `NewSceneMode.Additive`。改成僅在選單保存確認後或獨立 batch 工作階段使用 Single，建立方法改 private；沒有改玩法迎合驗證。失敗報告 `scene-validation-initial-failure.txt` 保留。
- 修正後真 Unity 編譯、建立、讀回新舊場景與 **16 項 Editor 檢查 PASS**、exit **0**。包含新場景 GUID／無 Missing Script／無提前 gameplay 元件／相機／燈光／不依賴 FBX／重跑場景 bytes 不變／舊住宅可載入無 Missing Script／住宅及 GUID 不變／Build順序與 enabled flags不變。
- 最終重新啟動另一個 batch，16項檢查再次 PASS、exit0、`Created new scene: False`，確認跨 Editor 工作階段也不覆寫。全部 **220／220** 既有 Assets／Packages／ProjectSettings 檔案 hash 相同；備份也逐檔核對，0不符。只新增教學場景與 Editor 工具、文件／驗證報告，原 Runtime、模型、住宅、套件與設定未改；比對結果 `preservation.json`。
- 編譯時既有驗證器產生 obsolete API 警告；新工具沒有 C# 編譯錯誤。背景 Unity licensing access-token 更新訊息仍可能出現，但 batch 編譯／驗證正常完成；不清 Console、升級套件或更動授權設定。
- 未進 Play Mode、未重跑住宅 gameplay、自動輸入或 Windows Player build，也未驗證模型替換。先前住宅40項 PASS仍標歷史，不拿來宣稱本輪新操作能玩。未 commit／push／發布或更新全域記憶。

### 下一步與手動開啟

Unity 開啟 `TutorialGreybox.unity`，或 `FireRescue > Tutorial > 建立或開啟 Greybox 教學場景（不覆寫）`。目前 Game View 是空白背景。原 `ResidentialFire` 左鍵仍噴水／油；新左斧右管在操控階段才實作。下一步是第二步 Gameplay 根節點與 Visual 分離，等待使用者授權。

## 消防遊戲 v0.1 — 2026-10-07（角色 v0.3 六輪視覺改進）

### 使用者要求與修正

- 使用者認為上一版不夠好，要求代理自行看圖、說明原因、持續改善。主代理直接看 v0.2 Unity 基線及原參考，確認比例細長、尖衣襬／腿根分離、消防帽像圓盤、反光帶埋住、髮型像疊片，跑步缺乏可讀接觸節奏；只改人物與持管呈現，住宅／家具／水油規則不重做。
- 共六輪幾何審查。第一輪否決外掛浮動反光環和過長腿；第二輪 Unity 暴露帽髮 lathe 面序反轉、側背缺面；第三輪靜態改善但動作仍僵硬；第四輪平衣襬切太高令腿根更露出；第五輪寬衣襬覆蓋改善但帽冠太尖；第六輪改13圈半扁球帽冠與薄沿後接受。失敗圖／報告保留 `Docs/Art/Models/v0.3/iterations`，完整原因記 `Docs/Art/CHARACTERS_v0.3_REVIEW.md`。
- 保留18骨 Generic rig、Idle 2秒／Run .8秒。大頭短肢、寬衣襬、簡單髮帽、反光材質直接分到Body／Leg表面、平底圓角鞋；Run用變形頂點逐幀校正Hips支撐、增加跨步及胸部前傾，Root保持原地。沒有額外狀態／動畫套件／精確IK。
- 噴嘴視覺跟隨Chest並校正雙手平均握點，Apply重跑保留原噴嘴再替換角色；噴射器判定及Actor碰撞不改。主代理實際檢查生成器、關鍵Editor差異與Unity效果；獨立唯讀審圖最後確認無P1，P2是上半身較鎖定、整體偏持管穩定小跑。

### 發現與驗證

- 新Mesh量測初期用BakeMesh default false，再TransformPoint重複乘Renderer縮放，錯報身高／腳底／覆蓋；fresh FBX reimport與分件診斷定位後改true補償，沒有放寬標準。原錯誤表標為歷史失效數據，不能把它當模型實際尺寸。作者與Unity最終身高均1.600m。
- 臨時攝影棚陰影normal bias原.2m造成漂浮感，縮小後暴露帽面影圖條紋；改臨時燈光高解析度／相機裁切。初次全域QualitySettings setter雖恢復值仍觸發Unity格式升級，SHA256比對發現後去除全域依賴、限定恢復自動新增欄位；最終原hash相同。正式場景光照、相機、畫質與設定未改。
- Unity **6000.5.0b9** 實際編譯／匯入／角色更新／場景保存成功，`CHARACTER_SETUP_PASS`、exit **0**。保存前 `CHARACTER_GAMEPLAY_PRESERVED`；原FBX／Prefab四個GUID不變。
- **15 項 Mesh 檢查通過**，`CHARACTER_MESH_PASS`：身高1.600m、頭Mesh佔總高40.3%／41.1%、Idle鞋底0、Run最低2.9mm，兩者24／24姿態有支撐；帽髮面序、髖部垂直覆蓋、反光288表面三角亦通過。這是審圖輔助，不保證完整美術無瑕疵。
- **33 項角色 Play Mode 通過**，`CHARACTER_ANIMATION_PLAYMODE_PASS`、exit **0**：原31項Generic骨架／loop／位移驅動／停止／撞牆／停用／傳送／NPC自主Run至出口，新增噴嘴Chest跟隨與實際Run平均握點<7cm；不是精確雙手IK。
- **40 項住宅 Play Mode 本輪重跑通過**，`RESIDENTIAL_PLAYMODE_PASS`、exit **0**：接水箱→拉管→安撫／滅火→NPC自主逃生，油地／助燃、牆後噴射負例、水推動等原功能正常。最終日誌無新C#編譯錯誤／runtime例外；既有obsolete警告與背景授權警告沒有靠更新套件或清Console消除。
- 最終 **58／58** Runtime／其他家具FBX與Prefab／ProjectSettings SHA256與本輪開始相同，包含角色呈現Runtime未改。比對及日誌持久副本 `Docs/Validation/2026-10-07-character-v3`。
- 真Unity正／側／背／48°斜角、主遊戲水油實拍、24幀正面Run與24幀側面Run（各800ms）、30幀Idle（2000ms）在 `Docs/Art/Models/v0.3`；主代理看圖片／動作關鍵姿態及真正Game Camera，不拿生成概念圖代替模型。來源 `.blend`／FBX、重建腳本保持可編輯，作者三角8136／8664、Unity8028／8664。
- 更新README／上下文／角色審圖與工作紀錄，v0.2改標歷史。未commit／push／發布，沒有刪除使用者既有髒工作樹資料。

### 品質界線與下一步

主代理接受此版作為圓潤低模Prototype，不宣稱等同概念圖的最終美術。Run是持管穩定小跑，沒有精確雙手IK、獨立噴射／滑倒動作。未做Windows Player build、實體鍵鼠注入、多人；來源無限／管線可能穿牆等既有限制不變。開 `ResidentialFire.unity` 按Play即可，WASD／F／E／左鍵不變。

## 消防遊戲 v0.1 — 2026-10-05（圓潤角色 v0.2、骨架與動作）

### 要求與完成內容

- 使用者附上住宅參考圖，要求人物不要與概念圖差距過大：更圓潤、少細節，並綁骨架與加入跑步／待機。本輪只重做消防員與居民，沒有按細稿重做家具、地圖、正式 UI 或多人。
- 主代理檢視參考圖與舊 Unity gallery，確認原模型是方塊軀幹／腿與偏細長比例。改大頭、圓鼓身體、短肢、簡化髮型與黃帽，取消徽章；看第一輪實際渲染後再把珠狀分段腿改成連續跨膝加權腿、平帽圓柱手臂改成圓端。
- Blender 來源與 FBX 兩者都有 18 骨架、Armature modifier 與頂點權重；膝部採上下腿混合，其餘為簡化公仔區塊單骨權重。Idle 2 秒小呼吸／點頭，Run .8 秒交替抬腿／彎膝；居民擺臂，消防員維持雙手前持噴嘴。沒有引入 IK／Humanoid 重定向／指骨／臉骨／動畫套件。
- `CharacterLocomotionAnimation` 只讀解決碰撞後的水平位移，在 LateUpdate 驅動 Speed／CycleSpeed 與 .12 秒 Idle／Run 過渡。玩家／居民參考速度 4／2.15 序列化；撞牆不空跑，停用／傳送重置。Root Motion 關閉，沒有改玩法移動或讓 Animation Event 掌管水／油／救援。
- `CharacterArtSetup` 只更新兩組角色 Prefab／Controller，替換住宅人物 Visual 並加呈現元件，不呼叫全住宅建置器。保存前比對所有既有玩法 MonoBehaviour／Collider 的序列化值相同。原 FBX／Prefab GUID 保留；舊資料備份 `Logs/CharacterV2Baseline`。
- `build_characters.py` 轉呼叫新版可重建腳本，避免沿用舊指令生成回沒有骨架的角色。建置住宅工具也接好新角色呈現，日後全重建仍有動畫，但本輪未全重建。

### 實際驗證

- Blender 作者身高兩者 1.60m、18 骨、權重有效、兩個 Action 非空；逐幀 Root 穩定，首末 pose 一致。消防員 9116／居民 8448 作者三角數；Unity 匯入分別 9024／8448。報告 `Docs/Art/Models/v0.2/character-v2-report.json`。
- Unity **6000.5.0b9** 真正編譯／匯入／只換人物／保存接線成功，`CHARACTER_SETUP_PASS`、exit **0**；未改套件／ProjectSettings。57 個既有玩法腳本／其他家具 FBX／Prefab／ProjectSettings SHA256 未變，四個 FBX／Prefab GUID 相同。
- 新 `CharacterAnimationValidation` **31 項 Play Mode 通過**，`CHARACTER_ANIMATION_PLAYMODE_PASS`、exit **0**。包含 Generic Avatar／Controller、序列化 4／2.15 基準、腳 Mesh BakeMesh 真實姿態變化／循環與根位移、實際 Motor 移動／停下／物理撞牆、停用／重新啟用／傳送、住戶自主 Run、經原住宅路線到出口及救出後重新啟用待機。
- 原 `ResidentialPrototypeValidation` 本輪重跑 **40 項通過**，`RESIDENTIAL_PLAYMODE_PASS`、exit **0**。接馬桶水箱 → 拉管跨房 → 安撫／持續噴水滅火 → 居民經門／走廊／客廳到正門外完整流程仍正常；油地／助燃／噴流牆阻／水推物件均維持。
- 命令：`CharacterBatchLaunch.ApplyAndCapture`、`.Animation`、`.Residential`，僅正常 batch 等待 Editor 初始化；日誌 `Logs/character-setup.log`、`character-animation.log`、`character-residential.log`。新 runtime 例外與 C# errors 為 0。舊驗證器的 obsolete API 警告與背景授權 token 警告未阻止本輪執行，未更新套件或清除 Console。
- 真實 Unity 正面／斜角／背面、24 幀 Run／30 幀 Idle、主遊戲鏡頭水／油畫面在 `Docs/Art/Models/v0.2`。主代理檢查 Run 接觸與抬腳 pose，不以動畫檔存在就當成動作驗收。
- 預覽中出現地板自陰影條紋與同 Editor update 的 Skinned Renderer 快取凍結姿態：僅對臨時攝影棚關閉地板投影並刷新每次 render 的 skin matrix，沒有為截圖更改正式場景光照／畫質／玩法。原預覽日誌與修正後 `character-preview-skin-refresh.log` 保留。
- 主代理檢查子代理新增檔案，修正測試 coroutine 的 yield／catch 編譯風險、單 Mesh 骨數假設、停止移動後誤等待 Run、播放速度／自動轉待機對 loop 取樣的影響；沒有改動玩法去迎合測試。
- 更新 README／開發上下文／角色交接，舊建模文件保留歷史界線。持久報告 `Docs/Validation/2026-10-05-character-v2`；未 commit／push／發布。

### 邊界與手動步驟

開啟 `ResidentialFire.unity` 按 Play：WASD 移動自動 Run，停下自動 Idle，F／E／左鍵不變。未驗證獨立 Windows Player build／多人／實體鍵鼠；未加滑倒、受傷或獨立噴射動作。雙手持管是簡化動作，不是精確 IK，細小手掌／噴嘴偏差可在後續美術微調。對參考圖的輪廓／比例有實際渲染檢查，但不宣稱所有光照、材質或住宅細節完全還原。

## 消防遊戲 v0.1 — 2026-10-05（單人操控與互動調整）

### 範圍與修正

- 使用者核准模型後回覆「開始做」，沿用已定案的住宅／低模，先調整接管、瞄準、油地移動與 NPC 互動。沒有重建場景、修改模型／Prefab、加 UI／動畫／音效／多人或大型系統。
- 在未修改玩法的隔離副本先做真實 Unity 量測：2m 內隔 .72m 低牆仍可接來源；NPC 原安撫線高度 .75m 會越過低牆；油地 held .5s 速度僅 1.1 m/s；撞牆仍保留向內 4 m/s，第一次反向輸入位移為 0。
- `HoseConnection.CanConnect` 讓 TryConnect／Interact 共用距離與 Layer 8 低位 .35m 可達檢查；略過來源自身 Collider 與包含低端點的支撐家具，流理台上的油瓶仍可接。NPC 安撫同樣改 .35m 遮擋取樣；尋路與逃生邏輯不改。
- `LocalPlayerInput` 將裝置讀取轉交共享 `TickCommand`，保持螢幕方向 WASD、F、E、左鍵不變。近身瞄準 .75m 內保留朝向，噴射時立即對準游標；未噴射仍平滑轉身。輸入／噴射器停用與失焦時 `Stop`，避免殘留噴射狀態。
- Motor 油地 held 加速度改為 6、放開減速度 3；正常速度 4／地面加減速 32 不變。CharacterController 碰撞消除向牆內的速度與外力分量，保留切向滑動，不新增全套滑行或繩索物理。

### 驗證與證據

- 保留原 Unity Editor 開啟狀態，以 `Logs/HandlingValidationProject`（只複製 Assets／Packages／ProjectSettings）隔離驗證，不儲存 runtime 狀態到原場景；修改前腳本與場景在 `Logs/HandlingBaseline`。原場景 SHA256 與這輪基準相同。
- 同一量測探針修正後：隔牆接管／安撫皆 false、oil held .5s 速度 3.0 m/s、撞牆向內速度歸零、第一個反向輸入立即退開 .06m。前後量測為 `Logs/handling-baseline-results.txt`、`handling-after-probe-results.txt`。
- 新 `HandlingValidation` **27 項 Play Mode 檢查通過**，`HANDLING_PLAYMODE_PASS`、exit **0**：四向／斜向、共享 F/E 命令、近身／180° 瞄準、鬆開／停用／失焦事件停止、來源距離與低牆正負例、支撐家具、油地慣性／轉向／撞牆、NPC 低牆安撫、真正 Layer 9 玩家 CharacterController 堵路及離開後到出口。
- 原 `ResidentialPrototypeValidation` **40 項回歸通過**，`RESIDENTIAL_PLAYMODE_PASS`、exit **0**：實際住宅接馬桶水箱、跨房拉管、安撫／滅火、自主逃生、換油瓶／滑地／助燃、牆後噴流與水推動皆保持正常。這是本輪重跑，不引用上一輪歷史 PASS。
- 正式檢查命令：隔離副本使用 `-executeMethod FireRescue.Editor.HandlingBatchLaunch.Handling` 與 `.Residential`，分別進入上述測試；Launch 只在測試副本等待 Editor 匯入／初始化完成。日誌 `Logs/handling-smoke.log`、`handling-residential.log` 無新 C# 錯誤或 runtime 例外。
- 早期前後量測兩次皆出現 Unity Beta `UnityEditor.Search.SearchDatabase` 啟動索引 `ArgumentOutOfRangeException`，堆疊為 Editor Search 初始化，不是 FireRescue 玩法；保存於 `handling-baseline.log`、`handling-after-probe.log`，未改套件／關閉失敗檢查／清 Console。正式測試等待 Editor 初始化後未再出現。
- 主代理核對實際 diff／測試 fixture，修正了測試的重複停用未觸發事件、格角噴油半徑、混入裝置 Update、以及錯把 Layer 8 BFS 障礙當成玩家堵路的問題；沒有修改玩法來迎合錯誤測試。獨立唯讀檢查未發現 blocker。更新 README／開發上下文與建模歷史界線。
- 持久報告副本：`Docs/Validation/2026-10-05-handling`。原先未提交的檔案保留；本輪沒有 commit／push／發布、沒有新增套件或改 ProjectSettings。

### 仍需試玩

自動化使用真實 MonoBehaviour／物理與共用命令入口，但未注入實體鍵鼠；失焦只驗證事件 hook，不宣稱已測 OS 切換視窗手感。仍請停止再 Play 一次，確認 .75m 近身瞄準與 6／3 油地操控是否符合喜好；參數可在 Motor Inspector 微調。未做獨立 Player build／多人；來源無限、管線可能穿牆的限制維持。

## 消防遊戲 v0.1 — 2026-10-05（住宅低模建模與整合）

### 核准與實作

- 使用者回覆「開始建模」，依 10-04 簡化住宅圖與圓潤公仔方向開始；室內保持必要低牆／家具色塊，不加入工作台、儲物櫃、工業來源或裝飾大系統。
- 使用本機 Blender 5.1.2 製作 12 個可編輯 `.blend` 並匯出 FBX：消防員、居民、馬桶、沙拉油瓶、噴嘴、沙發、茶几、床、廚房流理台、洗手台、淋浴與圓角 Block。角色高 1.6m，消防員黃帽／橘紅制服／反光帶；角色是靜態 Mesh，未製作骨架動畫。
- `ArtSource/Tools` 保存可重建腳本，`ArtSource/Models` 保存來源；Unity FBX／Prefab／平色材質在 `Assets/FireRescue/Art`，`.blend` 放在 Assets 外，不依賴 Unity 自動啟動 Blender。
- 新增 `ResidentialFire.unity`：後排三房、走廊、客廳與開放廚房、浴室、正門外出口。保留原 `FireRoom.unity` 與 meta，住宅設為唯一 Build 場景。
- Water 在馬桶後方開放水箱，馬桶座蓋關閉；Oil 是流理台上的小瓶沙拉油。`FluidSource` 只新增可指定 outlet 與原高度 fallback；來源根節點在地面，油瓶 Visual 提高 .94m，保持既有接管與長度合約。未新增容量或搬油瓶。
- HoseView 只改深灰管線色；新住宅居民停用全身狀態 tint，舊原型預設不變。FireField、ElementReaction、FirefighterMotor、SprayEmitter、HoseConnection 皆與本輪基準 SHA256 相同。

### 整合修正與驗證

- 首次實際住宅渲染發現 FBX 的 -90° 轉軸與非均勻根縮放令地板直立；改用零旋轉外層 wrapper 縮放，保留 FBX 轉換旋轉。新增 renderer／Collider bounds .06m 對照檢查；最初錯位圖與 setup 日誌保留在 `Logs/residential-overview-first.png`、`residential-setup-first.log`。
- 首次住宅救援失敗，加入 NPC 位置／火格診斷後確認火已熄滅但床侵入起始格的淨空範圍；床移至 z=7.2。後續發現 .22m 牆剛好落在格間，NPC 判為有路但物理門牆仍阻擋；牆增厚至 .32m，新增所有相鄰可走格間不可穿固定牆的負例。未停用碰撞、改尋路或直接傳送 NPC。
- 自動化路線修正為經真實客廳開口接油，噴水後站到一旁讓出 NPC 通道，並從噴水期間開始記錄 NPC 經過門／走廊／客廳。失敗與診斷證據保留於 `Logs/residential-smoke-npc-first.log`、`residential-smoke-npc-diagnostic.log`、`residential-smoke-wall-gap.log` 及相應 results。
- Unity **6000.5.0b9** 實際匯入／編譯／建置通過：`RESIDENTIAL_SETUP_PASS`，批次 exit code **0**。匯入 12 個 FBX／12 個 Prefab，模型尺寸／面數在 `Logs/residential-art-import.txt`；有授權背景服務警告但未阻止編譯或 Play，未改授權設定。
- 住宅 **40 項 Play Mode 定向檢查通過**：`Logs/residential-playmode-results.txt` 為 `RESIDENTIAL_PLAYMODE_PASS`，最終 batch exit code **0**，無 C# 編譯錯誤或 runtime 例外。測試以 60Hz 步進共用真實玩法方法；接水 → 跨房拉管 → 安撫／滅火 → 在火勢與 NPC Update 啟用下自行到正門外 → GameManager 記錄一次救援。
- 另涵蓋來源／Mesh／outlet、碰撞與格網合約、未接不可噴、13m 限制、噴流牆後負例、水推茶几／玩家、油助燃、水滅火／濕度、換接油瓶、油落地／滑動、放開停止。
- 主代理實際檢視住宅 overview、模型 gallery、Game Camera 水／油截圖；更新 README、開發上下文、圖稿核准狀態及 `Docs/Art/MODELING_v0.1.md`。Unity 真實預覽與報告副本保存於 `Docs/Art/Models/v0.1`。
- 獨立唯讀交付檢查確認 12 組 FBX／Prefab／meta 存在、GUID 唯一、住宅與 Prefab 引用可解析、兩個 outlet 與 tint 設定已序列化；無交付阻塞。未重複執行已通過的測試。
- 已啟動互動 Unity Editor，`Logs/residential-editor.log` 確認開啟 ResidentialFire；模型清單另已送至 Codex 預覽，供使用者按 Play 手動測試。

### 邊界與手動下一步

開啟 `Assets/FireRescue/Scenes/ResidentialFire.unity` 按 Play，手動試 WASD／滑鼠手感、F 接來源及 E 安撫。沒有獨立 Windows build、四人連線或實體鍵鼠自動化；不宣稱模型已完成最終美術／動畫。管線仍是簡化線段，可能直線穿牆；來源無限，不做容量或搬瓶。未 commit／push／發布、未刪舊資料。

## 消防遊戲 v0.1 — 2026-10-04（室內圖改為簡單 Blockout）

- 依使用者「室內圖不需要這麼細緻」要求，以內建 imagegen 將住宅第二版簡化為色塊／Primitive 風格；保留三房一廳一衛、開放廚房、門口與必要家具，拿掉植物、裝飾、衣櫃、床邊桌及室外景觀細節。
- 馬桶水箱與沙拉油來源位置不變；NPC／玩家用 Capsule 示意。消防員與住宅物件圖未重新生成。
- 最終圖為 `Docs/Art/Concepts/v0.1-r2/01-residential-blockout.png`；完整提示詞保存於 `PROMPTS-BLOCKOUT.md`。審圖文件已切換至新圖，原細稿保留作歷史。
- 視覺檢查房間數、門口連通、來源水箱而非馬桶盆，以及細節簡化；本輪未建模、未更動 Unity 場景／Runtime、未執行編譯或 Play Mode。仍待使用者同意再建模，未 commit／push。

## 消防遊戲 v0.1 — 2026-10-04（住宅概念圖第二版）

- 使用者修正高概念：消防車沒水，只能拿管進屋找日常物品噴射。水源是馬桶水箱、油源是一瓶沙拉油；完整三房一廳一衛，不要工作台、儲物櫃與室內不合理的工業來源桶。
- 以內建 imagegen 修訂住宅配置與八組住宅物件；消防員圖暫沿用。最終圖保存於 `Docs/Art/Concepts/v0.1-r2/01-residential-layout.png` 與 `03-household-props.png`，完整提示詞／修正紀錄在同資料夾 `PROMPTS.md`。
- 配置採後排三間臥室、約 2m 走廊、前側客廳與浴室，客廳一角放開放廚房，油瓶在流理台上，水箱在浴室內。使用獨立唯讀配置檢查後，補明確廚房位置、門口淨空與寬通道規格，不新增遊戲系統。
- 主代理檢視圖片：首稿水源誤畫在馬桶盆，局部修正為打開的水箱與關閉座蓋，補客廳標籤、清除臥室 2 額外缺口；修正後路線標記仍穿牆，另一次局部修改移除箭頭，以審圖文件敘述逃生動線。最終檢查三房一廳一衛、住宅來源與移除工業道具。
- 第一版圖未刪除；其審圖文件標示已被取代。更新開發上下文區分「待核准的住宅提案」與「目前已實作的單房 Prototype」。
- 本輪只新增圖片／文件，未建模、未匯入 Unity Assets、未改 Runtime／場景；未重跑編譯／Play Mode／Build。仍等待使用者同意圖片再建模，未 commit／push。

## 消防遊戲 v0.1 — 2026-10-04（建模前概念圖審核）

- 依使用者「先生成圖，同意後再建模」要求，產出三張圓潤低模公仔風格概念圖：室內配置、消防員三視圖／持管姿勢、七組核心物件。
- 使用內建 imagegen，圖稿保存至 `Docs/Art/Concepts/v0.1/01-floorplan.png`、`02-firefighter.png`、`03-props.png`；完整提示詞保留於同資料夾 `PROMPTS.md`。
- `CONCEPT_REVIEW.md` 記錄空間配置、資產外形優先依據及審核範圍。室內沿用約 12×10 m 小房間、水／油來源、可推箱、初始火帶、後方 NPC 與門外出口；圖中藍色缺口是滅火後示意，不是新增開局安全路線。
- 視覺檢查三張構圖、角色方向、物件辨識；主平面圖仍為立體俯視概念，尺寸與通道規格以文件為準。未將圖稿宣稱為實際模型或拓樸驗證。
- 本輪僅新增 Docs 圖片／文件與本紀錄，未建模、未匯入 Assets、未修改 Runtime 或場景，未新增多人及大型系統。沒有重新執行 Unity 編譯／Play Mode／Build。
- 狀態：等待使用者同意三張方向，再進行建模與小步整合；未 commit／push。

## 消防遊戲 v0.1 — 2026-10-03（水＋油小房間原型）

### 改題與範圍

以最新消防題材取代《偷偷搬家》，停止尚未實作的半透明牆修改。舊 `Assets/SneakyMove` 與 meta 移至 `Archive/SneakyMove-2026-10-03`，並保留當時 README／上下文；舊題材不再參與 Unity 匯入、編譯或 Build。既有 Git 歷史及以下工作紀錄不刪除，沒有 commit／push。

新題材第一版只做一名本機玩家、一種 NPC、一個測試房間；只包含水、油與火。不實作多人連線、正式 UI、美術、動畫、音效、存檔或完整關卡。

### 實作與架構

1. 建立 `Assets/FireRescue/Runtime`，按 Core／Player／Hose／Source／Fire／Reaction／NPC／Game 分資料夾。唯一讀鍵鼠的元件是 LocalPlayerInput；玩法由明確的方法呼叫驅動，沒有全域單例玩家。
2. 建立屋頂開放的小房間、低牆、障礙、可推動箱子、兩個來源、前庭與出口。主場景為 `Assets/FireRescue/Scenes/FireRoom.unity`。
3. WASD 依畫面方向移動，滑鼠瞄準，F 接管／換來源／拔管，左鍵持續噴射，E 安撫 NPC。鏡頭固定斜角跟隨；沒有遊戲 UI。
4. 每個玩家有獨立 HoseConnection，13m 直線長度限制；HoseView 以 18 段線呈現接頭、鬆弛與跟隨，不做繩索纏繞或複雜軟體物理。來源無限、非獨占，方便以後擴充玩家。
5. SprayEmitter 執行 6.5m 物理命中查詢，ElementReaction 施加元素。水降低火勢、短暫增加濕度並可推動 Rigidbody／玩家；油產生滑動慣性，也是獨立燃料，遇火助燃及加快擴散。
6. FireField 使用 1m 格網維護燃料、油、濕度、強度；火勢先燃燒衰減，再以同一份快照擴散。FireFieldView 只顯示簡單火柱、油漬與濕地，不參與玩法判定。
7. RescueNpc 需玩家靠近安撫，且存在完整無火路線才出發。四鄰 BFS 同時檢查火格與固定障礙；路線重燃即停下重算，實際抵達路點才推進，救出事件只發出一次。NPC 不由玩家搬運。
8. RescueGameManager 記錄救出數與完成事件；完成後可繼續測試火場。未來多人需另做輸入權限、主機判定及狀態同步；本版不宣稱已支援四人連線。

### 整合修正過程

- 主代理檢查子模組實際程式後，修正 NPC 場景參照未序列化、定期重算路徑反覆退回格中心、阻擋時跳路點，以及火格更新覆蓋鄰居傳入強度的問題。
- 首次核心測試停在入口附近。診斷顯示附近只有地面和玩家，沒有門牆阻擋；Batch Mode 在 12 秒內跑了超過 10 萬小步，單幀位移低於 CharacterController 預設 `minMoveDistance=0.001` 而被吞掉。玩家／NPC 改為 0，測試採固定 60Hz 步進後可正常進房。
- 油噴射測試最初把目標選在牆後，因真實碰撞而無法噴到；將該情境保留為牆壁阻擋的負例，再增加門內可命中的正例。未為了測試穿牆或停用碰撞。
- 失敗證據保留在 `Logs/fire-smoke-first-attempt.log`、`fire-smoke-diagnostic.log`、`fire-smoke-oil-target.log` 與相應 results 檔案。

### 實際驗證

- Unity `6000.5.0b9` 編譯與場景生成通過：`FIRE_SETUP_PASS`，批次 exit code 0。
- **29 項 Play Mode 定向檢查全部通過**：`Logs/fire-playmode-results.txt` 為 `FIRE_PLAYMODE_PASS`；最終測試批次 exit code 0，沒有 C# 編譯或執行例外。
- 核心驗收實際走過：接水源 → 用 CharacterController 拉管進房 → 安撫但火帶擋路時等待 → 以實際噴射命中地面、降火開路 → 在火勢與 NPC Update 同時運作下自行走到出口 → GameManager 完成救援。
- 另驗證未接管不可噴、長度限制、遠端不可接來源、火勢對稱擴散、油助燃、不可燃鋪面與油燃料、水滅火／濕度、油地慣性、重燃停步、重複救援防護、鬆開停止噴射、水推箱／玩家、換接油源、牆後負例及實際噴油落地。
- 實際檢視 `Logs/fire-rescue-loop.png`、`Logs/fire-oil-hose.png`，確認房間、管線、水／油地塊、角色與火格可見，沒有常駐文字 UI。
- 同步更新 README 操作說明及 `Docs/PROTOTYPE_CONTEXT.md` 架構合約。設定變動包含產品名稱、唯一 Build 場景及 Layer 8–11 名稱；沒有新增套件。
- 交付時已用 Unity Editor 開啟 FireRoom，編輯器日誌確認場景載入且未進入 Play。GUI 啟動另出現一次 `Attempted to call .Dispose on an already disposed CancellationTokenSource` 訊息，未附可定位堆疊；生成及最終 Play Mode 測試日誌沒有此訊息，暫列未定位的 Editor 啟動訊息，不改動套件。

### 驗證界線與下一步

這輪自動化共用真實玩法入口，但不模擬實體鍵鼠；LocalPlayerInput 已做靜態對照，操作手感仍需使用者按 Play 測試。沒有獨立 Windows build 或多人測試。NPC／玩家暫無傷害；管線無碰撞纏繞；推箱不改變燃料；水不洗油。先依接管、噴射、滑動及清路救援是否有趣的回饋調整，不擴張完整系統。

## 偷偷搬家 P1 — 2026-09-30（WASD 畫面方向修正）

- 問題：Camera 轉成斜角後，鍵盤仍沿世界 X/Z 軸移動，因此 W 在畫面上變成右上。
- 修改：`ThiefController.Update` 改呼叫 `MoveFromView`，以鏡頭投影至地面的前／右方向換算 WASD；W 上、S 下、A 左、D 右，不受角色朝向影響。底層 `Move` 世界座標合約不變，既有測試路線不必重寫。
- 範圍：沒有改動 Camera、場景、速度、碰撞、拿放、AI 或計分。斜向輸入仍限制向量長度，不會加速；同步更新 README 及開發上下文。
- 驗證：Unity `6000.5.0b9` 實際編譯通過；`InputValidation` 定向 Play Mode **9 項通過**，包含四向畫面投影、斜向速度、角色轉向獨立、放開停止、世界座標相容及結束回合停止。結果為 `Logs/input-results.txt` 的 `INPUT_PLAYMODE_PASS`；沒有新編譯／執行例外。驗證後回到 Edit Mode，未儲存任何 runtime 場景變更。
- 重現：選單「偷偷搬家 / 驗證畫面方向控制」。測試共用實際鍵盤的方向轉換入口，未模擬實體鍵盤硬體，也未重跑完整遊戲流程或獨立 build。

## 偷偷搬家 P1 — 2026-09-30（Camera 與資訊呈現）

### 範圍與實作過程

只改善畫面資訊與 Camera，保留已有偷竊、屋主 AI、計分及三分鐘流程，不新增大型系統或套件。

1. 在既有主場景上更新呈現，不執行全場景重建；修改前原始碼及場景基準保留於 `Logs/PresentationBaseline`，供本輪比對。
2. `PrototypeCamera` 改為固定 Pitch 48°／Yaw 40°、正交尺寸 5.5 的局部視野。LateUpdate 使用 SmoothDamp 0.16 秒跟隨，玩家大致置中；不隨角色旋轉，重生大位移時直接對齊。
3. 暫時隱藏 Camera 與角色之間的 Layer 8 遮擋 Renderer，離開後恢復；保留碰撞體及 AI 視線阻擋。使用頭／腳兩個取樣點與 0.18 秒恢復延遲，避免牆邊頻繁切換。
4. 關閉所有世界 TextMesh Renderer，但保留標籤資料；新增 Scene View 專用 Gizmos 顯示房間、物品價值、出生點、巡邏點與視角輔助。屋主視野扇形及額外 HUD 各有 Inspector 開關，正常 Game View 預設關閉。
5. `HeistRound` 呈現只保留總價值、倒數及單一情境提示。共用原本最近可拿物件判斷，顯示 `[F] 偷走／電視／$1,500`，離開立即清除。攜物靠近交貨區才顯示「放置／走入交貨區」，自動交貨規則不變。
6. 交貨區改為低彩度綠色地塊與淡色框線，移除巨大常駐文字。新增 `PresentationSetup` 可重複套用設定，並讓日後 `PrototypeBuilder` 重建也採用新版呈現。
7. 檢查實際差異：`ThiefController` 與本輪修改前 SHA256 完全相同；場景變更限於鏡頭、標籤 Renderer、Debug 預設值與無碰撞的交貨框線。既有地圖、物品配置、路線與遊戲流程未重做。

### 驗證與證據

- 實際 Unity `6000.5.0b9` 匯入／C# 編譯完成，這輪沒有編譯錯誤；場景套用回報 `PRESENTATION_SETUP_PASS`。
- 新增定向 Play Mode 驗證，**22 項全部通過**：`PRESENTATION_PLAYMODE_PASS`，結果在 `Logs/presentation-results.txt`，執行日誌在 `Logs/Editor.log`。
- 包含固定斜角、跟隨與置中、遠端臥室不在畫面、無常駐標籤、電視單一提示／離開清除、原本拿取及交貨 +1500、情境交貨提示、遮擋牆隱藏／恢復、隱藏牆仍阻擋屋主視線、重生對齊、Camera 停用清理及結算價值保留。
- 實際檢視四張包含 UI 的 Game View 截圖：`Logs/Presentation-20260930-041950/01-outdoors.png`、`02-near-tv.png`、`03-delivery-hint.png`、`04-wall-cutaway.png`。確認斜視高度與房間遮擋、提示中文顯示、交貨框線，以及沒有世界 Debug 文字。
- 驗證界線：本輪使用自動移動／互動入口，暫停屋主自主巡邏以隔離畫面測試；沒有重跑 9/29 的完整 26 項流程驗收，也沒有產生獨立 Player build。實際 WASD 鏡頭跟隨手感仍待使用者試玩。

### 使用方式與已知限制

主場景按 Play 即採用新呈現，不需再套用選單。WASD／F 與交貨規則不變。Debug 選單「偷偷搬家 / Debug / Scene View 輔助標示」僅影響 Scene View；Inspector 的 `Show Vision Debug`、`Show Debug Details` 可選擇開啟 Game View 診斷。遮擋處理採直接隱藏／恢復，未做材質淡出或正式美術；大型手持物件仍沿用原本搬運姿勢。

## 偷偷搬家 P1 — 2026-09-29（改題後第一階段）

### 目標與範圍

題材改為《偷偷搬家》。本階段只有一名可控制小偷及一名 AI 屋主，驗收重點是「從屋外進客廳拿電視 → 避開屋主 → 搬到屋外得分」。不沿用舊版跑蹲、手把、三格物品欄；不加入多人、正式美術、動畫、音效、存檔等完整系統。

### 實作過程與結果

1. 確認修改前 Git 工作區乾淨，基準為 `98ae6ba`。直接刪除被執行環境保護規則拒絕後，將舊 `Assets/_Project` 及 `Assets/xhs.unity` 移到 `Archive/OldPrototype-2026-09-29`，讓 Unity 不再載入；保留版本歷史及舊工作紀錄。
2. 建立六房住宅、中央走廊、前後門、兩側窗片與庭院，以 Primitive 製作無屋頂的 Blockout。房間為客廳、廚房、兩臥室、浴室、書房，放置牆及家具供躲避。
3. 新增 WASD 小偷、F 拿放、一次搬一件。空手／小件速度 4.5，大型物品 2.6；加入靠近距離與牆壁遮擋檢查。
4. 新增 10 件贓物，總價值 4650；屋外綠區自動交貨、物品消失並計分，禁止重複計價。
5. 建立屋主 22 路點循環日常行為，開場在廚房料理 8 秒。修正巡邏參照的序列化，以及廚房家具與出生點太近的碰撞風險。
6. 屋主使用 80 度、6.5 公尺、眼高 1 公尺的錐形視野，遮擋使用 Layer 8；黃色地面提示依同一眼高射線截斷。被看到即掉落手持物並回戶外，保留已交貨分數，重生保護 2 秒。
7. 三分鐘倒數與簡易中文 IMGUI；時間到顯示當局總價值，停止移動、撿放、抓捕和計分。
8. 補上可重建場景工具、Play Mode 自動驗收、操作 README 及 `Docs/PROTOTYPE_CONTEXT.md`。相機渲染檢查後縮小過大的地圖標籤。

### 環境與設定

- 依專案版本使用 `D:\unity\6000.5.0b9\Editor\Unity.exe`；未降版、未新增套件。
- C 槽的 Unity 6.4 缺少 PackageManager，首次啟動失敗；D 槽編輯器最初授權失效，使用者重新登入 Unity Hub 後恢復。
- 使用 Built-in Render Pipeline、Legacy Input。
- `EditorBuildSettings.asset` 改為唯一場景 `Assets/SneakyMove/Scenes/SneakyMove.unity`。
- `TagManager.asset` 定義 SightObstacle／Thief／Loot／Homeowner。
- `ProjectSettings.asset` 的產品名稱改為《偷偷搬家》；Unity 同時自動序列化預設 iPhone icon 欄位，沒有設定行動平台內容。

### 已執行驗證

- 實際 Unity C# 編譯與場景生成：`SNEAKY_SETUP_PASS`，10 件物品、22 路點。
- 場景參照：沒有 missing scripts，Player／Owner／Loot／Route 連結完整，恰一個 AudioListener。
- 自動 Play Mode：**26 項通過**，`SNEAKY_PLAYMODE_PASS`。
- 核心驗收：經 CharacterController 真實碰撞，由屋外走進客廳拿電視；屋主保持運作，未被抓，成功交貨 **+1500**。
- 驗證大型減速、不可重複計分、屋主走完一整圈、視角／距離／牆壁遮擋、門口視線、無法穿牆及隔牆撿物、後門通行、小件速度、放下再撿、AI 實際抓捕、掉落與戶外重生、結算及時間到凍結。
- 可重現證據：`Logs/sneaky-setup.log`、`Logs/sneaky-smoke.log`、`Logs/sneaky-playmode-results.txt`；自動相機圖在 `Logs/sneaky-world.png`。
- 標籤縮小後重新產生場景並通過編譯；在實際 Unity Game 視窗進 Play，確認中文操作提示、倒數、分數、屋主視野正常顯示，結束後停回 Edit Mode，主場景保持開啟。自動相機圖是標籤縮小前的測試證據。
- 驗證界線：自動流程使用與 WASD/F 相同的 runtime 移動／互動方法；未產生獨立 Windows／手機 build，未測手把或多人（不在本階段範圍）。

### 遊玩與後續

主場景按 Play，WASD 移動、F 拿放；先從正門進左下客廳拿電視，再搬回左下綠區。窗口目前是不可翻越的 Blockout 窗片。後續依實際遊玩回饋調整房間可讀性、巡邏空檔及難度；每次有意義的修改在此新增紀錄。

## v0.1 — 2026-07-20

### 本次目標

- 建立 Unity 3D 專案起點。
- 匯入使用者提供的 `human-body-base-mesh.zip` 角色模型。
- 建立一個可站立的平台與第三人稱測試場景。
- 完成跑步、蹲下、撿放、物品檢視、三格物品欄與手把操控。

### 完成內容

- Unity 版本：`6000.0.32f1`。
- 角色素材：`Assets/_Project/Models/HumanBody/source/body.fbx`。
- 主場景：`Assets/_Project/Scenes/Main.unity`。
- 角色移動：WASD／左搖桿，Shift／手把左搖桿按下跑步。
- 蹲下：Ctrl／手把右搖桿按下。
- 撿放：靠近物品後按 F／手把 A（Cross）。
- 檢視：滑鼠左鍵點擊場景物件，顯示名稱與說明。
- 物品欄：三格，數字鍵 1／2／3 選擇；手把 LB／RB 切換。
- 視角：按住滑鼠右鍵拖曳；手把右搖桿。
- 場景內放置三個彩色測試物品。

### 驗證紀錄

- Unity 批次匯入與 C# 編譯成功，程序回傳碼為 0。
- 自動建置工具輸出 `V0.1_SETUP_PASS`。
- `Main.unity` 已成功產生並加入 Build Settings。
- `body.fbx` 已由 Unity 成功匯入並實例化到 Player 下。
- 已確認 Legacy Input 啟用，且右搖桿的 `Gamepad Look X/Y` 軸已寫入 Input Manager。
- 驗證界線：本次完成靜態匯入、編譯與場景生成；尚未代替使用者進行實體手把與操作手感測試。

### 已知限制／下一步候選

- 原始 FBX 為基礎人體網格，目前未提供動畫，因此 v0.1 先完成控制與遊戲流程，角色不播放走跑蹲動畫。
- 不同品牌手把的軸編號可能不同；v0.1 以 Windows 常見 Xbox 配置為基準。
- 後續可加入正式 UI、美術材質、動畫控制器、互動提示與存檔。
