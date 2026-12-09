# 昨日反思 · 2026-12-06

## 成果
- MeloettaMod 完成 0.114 适配：CardPlay/6 参伤害钩子编译通过，147 步内容注册 0 失败。
- 卡面体系重做：98 张非官方卡改用组合几何图案（按卡名 hash 生成，攻击/技能/能力三套配色），能量图标改为青绿正三角 / 橙色倒三角。
- 角色选择背景换成官方双形态原画（2560x1200 → 场景 tscn + pck）。
- 版本推进到 v1.0.00.114.0（Beta），Steam 工坊 Beta 条目 3851648904 发布并勾选 RitsuLib 依赖。
- 东尼算法兼容包 0.1.3：110 条 recipe、12 个 opcode，专属能力/衍生牌文本写清效果；工坊条目 3851821591，依赖 RitsuLib + 东尼算法 + Meloetta。

## 教训
- AutoAnthony 自定义估值必须返回正数（<=0 直接抛异常，拖垮别的角色适配器）；负向语义用 NegativeLinearValuePerUnit 声明。
- 组件身份按结构（Family(Template) 抹掉数字），semanticId/Template 不能带数值后缀。
- 沙箱里 Python 调 Node CLI 不要 capture_output（管道阻塞），重定向到文件。
- 工坊 dependencies 必须是数字数组，字符串会解析失败。
- 400MB pck 上传 Steam 时 k_EResultTimeout 偶发，重试或重启 Steam。

## 可延续
- GitHub 仓库已建（3322karry/sts2MeloettaMod），main 已推送、tag v1.0.00.114.0、Release 三件套已上传。
- Wiki 页面已生成在 wiki/，待仓库 Wiki 初始化后推送。
- 正式条目 3851702298 的依赖勾选仍超时待重试。
