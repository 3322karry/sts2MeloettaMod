# 昨日反思 · 2026-12-09

## 成果回顾
- MeloettaMod 完成 GitHub 首发布：仓库 main + tag `v1.0.00.114.0` + Release（dll/json/pck 三资产）。
- Beta 工坊条目 3851648904 勾上 RitsuLib 依赖；东尼算法兼容包 3851821591 发布（依赖三项）。
- 确认 GitHub Release 需要「仓库作用域」凭据里的 token，`host=github.com` 那条只能 push。

## 教训
- GitHub API 401 不一定是 token 失效，可能是取错了凭据条目。
- 工坊 dependencies 必须是数字数组。
- pck 381 MB 上传 Steam 偶发 `k_EResultTimeout`；GitHub Release 资产则可正常上传。
- Wiki 必须先网页建首页，`.wiki.git` 才存在。

## 可延续
- Wiki 页面已备好在 `wiki/`，`tools/push_wiki.ps1` 可一键推。
- 正式条目 3851702298 的依赖勾选待重试。
- 下一轮优先：实机验证东尼算法随机卡池与几何卡面。
