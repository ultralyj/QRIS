# 泉州 · 簪花雨

章索引 5。入城处的三角梅向燕尾脊探枝，第二段路收进蚵壳厝和簪花摊之间的窄巷。第三朵花在枝梢下方。终场的月洞门透出原有的淡粉天空，两人的撑伞动作落在圆洞下半部。

## 画件

以下八张均由内置 imagegen 从文字独立生成，按使用尺寸缩小，保留 RGBA 透明度。资源目录为 `Assets/Resources/Paintings/`。原有的 `Flowers.png` 绘制远景，`Zanhua.png` 用于插画过场。

| 文件 | 尺寸 | 画面中的位置 |
| --- | --- | --- |
| [InkMinBougainvillea.png](../Assets/Resources/Paintings/InkMinBougainvillea.png) | 1008 × 672 | 树干靠左，朱红苞片向右铺开，分布在起点和第三朵花旁 |
| [InkMinCrapeMyrtle.png](../Assets/Resources/Paintings/InkMinCrapeMyrtle.png) | 1008 × 672 | 浅粉紫薇，冠幅朝左，用于高处花园、后巷和剧终右侧 |
| [InkMinFlowerGate.png](../Assets/Resources/Paintings/InkMinFlowerGate.png) | 844 × 844 | 第一朵花所在的燕尾脊门楼 |
| [InkMinLaneGate.png](../Assets/Resources/Paintings/InkMinLaneGate.png) | 900 × 600 | 第二朵花所在的出砖入石券门，额心有牡丹砖雕 |
| [InkMinRoofLane.png](../Assets/Resources/Paintings/InkMinRoofLane.png) | 1040 × 457 | 后巷高低错落的红砖厝和燕尾脊 |
| [InkMinShellHouse.png](../Assets/Resources/Paintings/InkMinShellHouse.png) | 926 × 463 | 蟳埔蚵壳墙、木门与瓦顶，在簪花摊后方可近看壳纹 |
| [InkMinFlowerStall.png](../Assets/Resources/Paintings/InkMinFlowerStall.png) | 560 × 560 | 素面油纸伞、竹筛、鲜花围与桌沿垂下的丝带 |
| [InkMinMoonGate.png](../Assets/Resources/Paintings/InkMinMoonGate.png) | 1080 × 720 | 终场红砖月洞门，洞口与脚下门槛分别对齐两人的身位和地面 |

## 绘制和动效

[MinCourtyards.cs](../Assets/QRIS/View/MinCourtyards.cs) 注册画件，并实现 `FlowerPort` 与 `FlowerProp`。后巷六组远屋采用横纵视差，树荫和屋脊随玩家登高逐渐落到画幅下部。近处门、树和摊位钉在世界位置，每个道具先应用自己的平移与比例。入口门洞从道具原点向东移 40 个世界单位，对齐第一朵花。第二座券门按画件偏左的开口对齐第二朵花。

树的转动以树根为支点。树冠画件分为十二段，相邻段共享边界位移。枝端离树根越远，摆幅越大，同一阵风经过不同位置会有轻微时差。零星苞片从树冠下沿飘出，转动时改变受光面和投影宽度。门楼内沿悬一短串茉莉，花串末端随风轻摆。

[MinRain.cs](../Assets/QRIS/View/MinRain.cs) 在屋舍和人物前后绘制两层稀疏雨丝。檐滴在瓦沿或券门内沿凝住再加速落下，月洞门两翼的雨滴落到较矮的墙头。人物前方的雨丝在头脸和撑伞处渐隐。砖面的小水纹只出现在稳固拱面内侧。平稳镜头模式下树枝与花串停住，本章的飘瓣、细雨和水纹停止。

## QA

使用本机原生 Metal 预览编译并检查。四个指定机位呈现入口、第二朵花、第三朵花以及双人终场。另取两封高处信件、紫薇花园和末段连续跳台的机位，核对拾取位置与跳点轮廓。

```sh
bash tools/dev.sh --places 5.251.670 5.3971.391.1 5.7351.488.3 5.10261.530.7.5.136
bash tools/dev.sh --scene 5.2193.-226.1.7 5.6403.-125.3.7 5.5303.20.3.8 5.8521.286.7.9 5.9031.370.7.8
bash tools/dev.sh --test 5
bash tools/dev.sh --test 5 easy
```

- 编译通过，零警告、零错误。普通模式与轻盈模式均走完本章、取到两封信并通过存档恢复检查。
- 在第三朵花固定镜位连续绘制 6 秒，共 361 帧。以首帧为基准，树根标记最大位移 0.0101 个虚拟像素，外枝约 6.78 个。相邻绘制段的最大接缝偏差小于 0.001 个像素。平稳模式中，树根和外枝位移均为零。
- 原尺寸截图位于 `.work/tests/scene5.*.png`。另见[八张原画提示词](min-prompts.md)。
