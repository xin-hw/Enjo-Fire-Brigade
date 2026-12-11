# 第一關建置與驗收工作流

從專案根目錄在 PowerShell 7 執行。預設只建置一次 Windows x64，依序驗證三個案例，輸出各自的實機片段。

```powershell
.\Tools\Review-FirstLevel.ps1
```

局部改動選一個案例。準備交付整關時，獨立跑完整通關。

```powershell
.\Tools\Review-FirstLevel.ps1 -Case Sofa
.\Tools\Review-FirstLevel.ps1 -Case StudyDoor,HoseCorner
.\Tools\Review-FirstLevel.ps1 -Case GasFlow -BaselinePlayer '.\Builds\FirstLevelReview\20261129-155256-590573\Windows\FireRescue.exe'
.\Tools\Review-FirstLevel.ps1 -Case FullLevel -SkipVideo
```

| 案例 | 驗證內容 |
| --- | --- |
| `Sofa` | 走正常補給路線接粉，從倉庫回程的站位瞄右扶手，透過實際碰撞把滿火力的沙發熄滅 |
| `StudyDoor` | 劈開門後仍被門口藍火擋住，在室外用汽水清掉入口、延燒點與電腦，再走進書房 |
| `HoseCorner` | 從馬桶接上實體軟管，走到廚房牆角按 E，確認下一畫面已收管並能穿門轉彎 |
| `GasFlow` | 用坐著的男子手上汽水實際噴射，完整錄下開始、掃射與放開後風線清除 |
| `FullLevel` | 跑交書結關的完整流程，保存程式驗證紀錄 |

建置讀取專案的 Unity 版本與遊戲版本。Unity 裝在其他位置時可傳 `-UnityEditor`。MP4 使用 FFmpeg 的 H.264 編碼，可以經由 PATH、`FIRERESCUE_FFMPEG` 或 `-Ffmpeg` 指定，也可放在本機忽略目錄 `Builds/FirstLevelReview/Tools/ffmpeg.exe`。`-SkipVideo` 適合只跑程式檢查。

每次輸出在獨立的 `Builds/FirstLevelReview/<時間>-<識別碼>/`。裡面有 `Windows/FireRescue.exe`、Unity 建置紀錄、`review.json` 和每個案例的 `results.txt`。指定案例的 `replay.mp4` 由正常固定視角的遊戲畫面組成。同一段的關鍵畫面也會保留在該案例資料夾。

重播以腳本輸入驅動實際玩家版。程式檢查通過後，另在正常視距檢視畫面，再記錄使用者驗收。遊戲公開交付時，以同一份驗證過的 Windows 建置製作 ZIP，照專案的 GitHub 說明守則辦理。

收到新問題時，先留下玩家使用的版本、站位、工具和瞄準位置，再用相同輸入對照修改前後。需要調整物理表現或美術方向時，先在小場景用正式視距和光照錄完整片段，確認效果後進第一關。把案例結果、片段和對應的玩家版記在同一筆工作紀錄。

## 同一案例的前後對照

本機基準選用 2026-11-27 驗證通過的 v0.4 Windows 玩家版。基準需有同目錄的 `BUILD_INFO.txt`，並支援指定案例的重播。

```powershell
$baseline = '.\Builds\FirstLevelReview\20261127-170449-d1abce\Windows\FireRescue.exe'
.\Tools\Review-FirstLevel.ps1 -Case StudyDoor -BaselinePlayer $baseline
```

每次只建置當前的候選版。兩個 Windows 玩家版依序跑同一案例，當次結果分別留在案例目錄和 `Baseline/`。預設輸出並排 MP4。左側是基準版，右側是候選版，兩邊都是正常固定視角的原畫面。

書房以「藍火擋住入口、用汽水清掉藍火、走進書房」分段對齊。比較早完成的一側停在該段最後一張畫面，等另一側播完才一起進入下一段。用 `-ChangeSummary` 記下本次差異，版本和差異會寫在 `comparison.md` 的影片連結下方。

`Sofa` 和 `HoseCorner` 可用同一指令比較。`-SkipVideo` 會留下兩側的程式結果。案例中途失敗時，`review.json` 會保留各自的狀態和錯誤，並附上已錄取的畫面所在資料夾。

`GasFlow` 是選用的汽水視覺案例，基準版須支援 `--verify-gas-flow-view`。它依序比對開始噴射、掃射與放開後清除的實機畫面，成功條件包含風線在放開後確實消失。
