# my-cli-tool

基于 Node.js + TypeScript + Commander 的命令行工具脚手架。

## 环境要求

- Node.js >= 18
- npm >= 9

## 快速开始

```bash
# 安装依赖
npm install

# 编译 TypeScript
npm run build

# 运行
npm start -- hello --name Doubao

# 开发模式（监听文件变化自动编译）
npm run dev
```

## 全局安装（可选）

```bash
npm link
my-cli-tool hello --name Doubao
```

## 项目结构

```
my-cli-tool/
├── src/
│   └── index.ts        # CLI 入口，命令定义
├── dist/               # 编译产物（不入库）
├── package.json
├── tsconfig.json
└── .gitignore
```

## 添加新命令

在 `src/index.ts` 中使用 `program.command(...)` 添加子命令，例如：

```ts
program
  .command("add <a> <b>")
  .description("Add two numbers")
  .action((a: string, b: string) => {
    console.log(Number(a) + Number(b));
  });
```

## 许可证

MIT
