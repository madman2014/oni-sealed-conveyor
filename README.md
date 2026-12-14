# Sealed Conveyor Rail | 密封运输轨道

An Oxygen Not Included mod that adds a separate sealed solid conveyor rail, suppressing off-gassing without changing the native heat-exchange algorithm.

## Features / 功能
- Suppresses native Sublimates ticks only for the exact cargo packet occupying a completed sealed rail. Polluted dirt, slime, bleach stone and oxylite are typical examples.
- Cargo resumes normal off-gassing when leaving the sealed rail. Ordinary rails and loose debris are unaffected.
- Uses the original solid conveyor network, transport speed and 20 kg packet capacity.
- Construction: 100 kg metal ore + 10 kg rubber or plastic, using the same native Rubber&Plastic category and coating mass as insulated wire.
- Unlock: Solid Transport; build from the Shipping/Conveyance menu. Cyan-tinted vanilla rail animation.
- 新增独立密封轨道，仅阻止轨道内实际货包挥发；普通轨道和地面物资不受影响。保留原版运输、热交换及相变机制。
- 每格需要100 kg金属矿石和10 kg橡胶或塑料。固体运输科技解锁，运输菜单中建造。

## Installation / 安装
[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3855949212) | [GitHub Releases](https://github.com/madman2014/oni-sealed-conveyor/releases)

Subscribe in Steam Workshop, or extract the release ZIP's SealedConveyor directory to Documents/Klei/OxygenNotIncluded/mods/Local, then enable the mod and restart. Do not enable the local and Workshop copies simultaneously. Back up the save before installing or removing custom buildings.
Steam订阅或解压安装包至上述Local目录，启用并重启。不要同时启用本地与工坊副本；安装或移除新增建筑MOD前请备份存档。

## Validation / 验证
User-confirmed in-game functional test on build U60-766861 with Moono. Runtime log showed 29 sealed cells and 233,874 intercepted sublimation ticks with zero membership-check errors in the observed session. These are ticks, not measured emission events. All 14 offline packet-membership assertions passed. No complete quantitative heat-transfer comparison has been performed.
已实测功能正常。14项离线货包识别测试通过；保留原版换热算法，但尚未进行完整定量热学对照。

## Limits / 限制
- Only native Sublimates off-gassing is suppressed; normal melting and other phase changes remain possible. No modification of cargo mass, temperature or permanent tags.
- No sealed conveyor bridge in this release. Bridges, loaders, unloaders and endpoint storage retain native behavior.
- UI emission status may remain stale while suppression is active. Large networks may incur fallback lookup cost when rendered cargo position is displaced.
- Minimum build metadata 764025, tested build 766861. Not every DLC/mod combination has been tested.
- 首版无密封轨道桥，不改变装卸设备或原版相变。挥发状态提示可能暂时滞后。大型网络和其他MOD兼容性欢迎反馈。

## Build / 构建
On Windows, run build.ps1 with the game installed in the default Steam library; adjust Managed path if needed. Requires locally installed game and Harmony assemblies; none of those assemblies or game assets are distributed. Offline test code is in tests/.

## License
MIT for original mod code. Oxygen Not Included and game assets remain the property of their respective owners.
