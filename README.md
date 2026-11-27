# GitHub Copilot ハンズオン

本ハンズオンは、実際の開発において想定されるユースケースを疑似体験できる内容としています。

参加者の皆さんは「プロンプト駆動」（自然言語で GitHub Copilot に指示するだけ）で進行できます。

`所要時間の目安`

- Phase 1~4（標準） : 約55分
- Phase 5（MCP） : 約10分
- Phase 6（GitHub での開発体験） : 約20分

`対応言語`

Python もしくは C#

どちらか一方を選び、最後まで同じ言語のプロンプトを使用してください。説明は共通ですが、対象プロジェクトやテスト環境は言語ごとに異なります。

## 目次

- [GitHub Copilot ハンズオン](#github-copilot-ハンズオン)
  - [目次](#目次)
  - [想定するユースケース](#想定するユースケース)
  - [ハンズオンの事前準備](#ハンズオンの事前準備)
    - [a. Codespaces環境で受講する場合](#a-codespaces環境で受講する場合)
    - [b. ローカル環境で受講する場合](#b-ローカル環境で受講する場合)
    - [c. 開いているフォルダーの階層を確認する](#c-開いているフォルダーの階層を確認する)
  - [ハンズオンの進め方](#ハンズオンの進め方)
  - [ハンズオンの後片付け](#ハンズオンの後片付け)
    - [a. Codespaces を利用した場合](#a-codespaces-を利用した場合)
    - [b. ローカル環境を利用した場合](#b-ローカル環境を利用した場合)

## 想定するユースケース

> 1. 既存プロジェクトへの新規参加<br>
>   1-1. プロジェクトの全体像を把握する<br>
>   1-2. 既存のコードを理解する<br>
>   1-3. 機能改修への活用<br>
>   1-4. ドキュメントが整備されていないプロジェクトで、コードから仕様を抽出する<br>
> 2. テストのないプロジェクトに自動テストを導入し、保守性を向上させる
> 3. 特定の技術者に依存したレビュー体制の改善
> 4. より一層の AI 駆動体験(マルチエージェントによる一連の動作)
> 5. Microsoft Learn MCP による公式情報の検索・取得
> 6. Copilot を使った Issue・PR 作成と GitHub.com 上での Copilot code review

## ハンズオンの事前準備

ハンズオンを始める前に、受講環境に応じた事前準備を完了してください。

- [Codespaces環境で受講する場合](#a-codespaces環境で受講する場合)
- [ローカル環境で受講する場合](#b-ローカル環境で受講する場合)

### a. Codespaces環境で受講する場合

1. 研修案内で配布されたCodespaces向け事前準備リポジトリを完了してください。
2. 本リポジトリを複製する

   2-1. **「Use this template」** の **「Create a new repository」** を選択してください。

   ![use-template](./assets/use-template.png)

   2-2. 下記を設定し、**「Create repository」** でリポジトリを複製します。

     - Owner : ご自身のアカウント
     - Repository name : 任意のリポジトリ名
     - Choose visibility(リポジトリの可視性) : private

   ![use-template2](./assets/use-template2.png)

3. 複製先で Codespaces を起動

   複製先のリポジトリで **「Code」の「Codespaces」タブ** の **「Create codespace on main」** を選択し、Codespaces を起動します。

   ![start-codespaces](./assets/start-codespaces.png)

4. Codespaces 内の Visual Studio Code で GitHub Copilot にサインインし、ハンズオンを体験

   - Codespaces を起動すると、その環境内で Visual Studio Code が立ち上がります（数分かかる可能性があります）。
   - 教材に含まれる `.devcontainer/devcontainer.json` で Python 3.12 と .NET 10 SDK を用意します。ターミナルで、Python を選んだ場合は `python --version`、C# を選んだ場合は `dotnet --list-sdks` を実行し、バージョンを確認してください。SDK の一覧に `10.0` で始まるバージョンが必要です。
   - テスト用パッケージの取得にはインターネットへの接続が必要です。
   - Phase 6 の代替手段として GitHub CLI（`gh`）も用意しています。`gh --version` と `gh auth status` で確認してください。未認証の場合は Phase 6 の手順に従って認証します。
   - 右下の Copilot アイコン部分でサインインをした後に、右側のチャットウィンドウを使用してハンズオンを体験してください。
   - ハンズオンを始める前に、[開いているフォルダーの階層](#c-開いているフォルダーの階層を確認する)を確認してください。

   ![vscode-codespaces](./assets/vscode-codespaces.png)

   Python を選んだ場合は、教材のルートで仮想環境を作成します。Phase 2 ではこの環境の Python を使用します。

   ```bash
   python -m venv .venv
   ```

### b. ローカル環境で受講する場合

1. 研修案内で配布されたローカル環境向け事前準備リポジトリを完了してください。

2. 本リポジトリをローカル環境に用意

   次のいずれかの方法で、本リポジトリをローカル環境に用意してください。

   a. 研修案内で配布された ZIP ファイルを展開し、Visual Studio Code で展開先のフォルダーを開く

   b. 研修案内で指定された本リポジトリをご自身の GitHub アカウントへ複製する

      1. 複製手順は「### a. Codespaces環境で受講する場合の手順2」を参照してください。
      2. その後、複製したリポジトリを clone し、Visual Studio Code でフォルダーを開いてください。

   ```bash
   git clone <複製したリポジトリのURL>
   ```

   Phase 6 を実施する場合は、GitHub 上に書き込み可能な複製先リポジトリが必要です。ZIP のみでは実施できないため、上記 b の方法で準備してください。ローカルでは Git と、MCP が使えない場合の代替手段として [GitHub CLI](https://cli.github.com/) もインストールしてください。

3. 選択した言語の環境を準備

   先に [開いているフォルダーの階層](#c-開いているフォルダーの階層を確認する)を確認してください。

   **Python の場合:** システムの Python 環境に影響を与えないよう、リポジトリのルートで仮想環境を作成し、有効化してください。

   ```bash
   # Windows (PowerShell)
   python -m venv .venv
   .\.venv\Scripts\Activate.ps1

   # macOS / Linux
   python3 -m venv .venv
   source .venv/bin/activate
   ```

   以降、ハンズオン内で`pip install`などを実行する際は、この仮想環境を有効化した状態で行ってください。

   - Linux（特に Ubuntu / Debian）で `python3 -m venv .venv` の実行時に `venv` モジュールがない旨のエラーが表示された場合は、次のコマンドを実行してください。

   ```bash
   sudo apt install -y python3-venv
   ```

   **C# の場合:** .NET 10 SDK をインストールし、`dotnet --list-sdks` の出力に `10.0` で始まるバージョンがあることを確認してください。Phase 2 では NuGet からテスト用パッケージを取得します。手順は研修案内のローカル環境向け事前準備を参照してください。

4. ハンズオンを体験

   以上の準備が完了したら、ハンズオンを開始してください。

### c. 開いているフォルダーの階層を確認する

Codespaces・ローカルのどちらでも、VS Code のエクスプローラーで、開いているフォルダーの直下に次のファイルとフォルダーが並んでいることを確認してください。フォルダー名は複製先や ZIP の展開先によって異なります。

```text
開いているフォルダー（ハンズオンのルート。例：20261101-hands-on）
|-- .github/
|-- .devcontainer/
|-- assets/
|-- workshop-python/
|-- workshop-csharp/
|-- .gitignore
|-- phase1.md
|-- phase2.md
|-- phase3.md
|-- phase4.md
|-- phase5.md
|-- phase6.md
`-- README.md
```

上記の一式が別のフォルダーの内側にある場合や、`workshop-python` / `workshop-csharp` だけを開いている場合は、VS Code の **「ファイル」→「フォルダーを開く」** から、`README.md` と `phase1.md` が直接入っているフォルダーを開き直してください。親フォルダーや子フォルダーを開いたままだと、カスタムエージェントや MCP の設定が認識されない場合があります。

## ハンズオンの進め方

VS Code のチャットでセッションの種類に **Copilot**、エージェントに通常の **Agent** を選択し、特に指定がない場合はモデル選択で **Copilot Fusion** を使用します。Phase 3・4 ではカスタムエージェントを選択し、Phase 5 では通常の Agent に戻します。

AI が新規に作成・編集した内容については、「保持」「keep」が表示されます。必要に応じて、AI の提案を受け入れるか選択してください。

**本ハンズオンでは、「保持」を選択しながら進めてください。**

![ai-suggestion-keep](./assets/ai-suggestion-keep.png)

[phase1.md](phase1.md#phase-1-既存プロジェクトへの新規参加) から始めてください。

| Phase | 内容 | 時間 | 消費 AI Credits 目安（Copilot Fusion 利用） |
| --- | --- | --- | --- |
| [Phase 1](phase1.md#phase-1-既存プロジェクトへの新規参加) | 既存プロジェクトへの新規参加 | 15分 | 5 AI Credits（GPT-5.6 Luna） |
| [Phase 2](phase2.md#phase-2-テスト未整備コードへの自動テスト導入) | テスト未整備コードへの自動テスト導入 | 10分 | 10 AI Credits（GPT-5.6 Terra） |
| [Phase 3](phase3.md#phase-3-レビュー属人化を減らす運用整備) | レビュー属人化を減らす運用整備 | 20分 | 10 AI Credits(GPT-5.6 Luna) |
| [Phase 4](phase4.md#phase-4-マルチエージェントによる一連の動作体験) | マルチエージェントによる一連の動作体験 | 10分 | 5 AI Credits(GPT-5.6 Luna) |
| [Phase 5](phase5.md#phase-5-microsoft-learn-mcp-を使った公式情報の参照) | Microsoft Learn MCP とセキュリティ | 10分 | 5 AI Credits |
| [Phase 6](phase6.md#phase-6-issue-から-pr-作成と-copilot-レビューまで) | Issue から PR 作成と Copilot レビューまで | 20分 | 35 AI Credits |

Phase 6 は Phase 1〜4 の完了を前提とし、Phase 5 を省略しても実施できます。GitHub MCP の既定接続や Copilot code review の利用可否は環境・契約・組織ポリシーに依存します。[Phase 6 の事前確認](phase6.md#事前確認)を参照してください。

## ハンズオンの後片付け

### a. Codespaces を利用した場合

Codespacesを利用した場合は、時間単位の従量課金が発生するため、不要になったCodespaceの削除を推奨します。
詳細は[公式ドキュメント](https://docs.github.com/en/billing/concepts/product-billing/github-codespaces)をご確認ください。

左上のハンバーガーメニューから、**「Codespaces」** を選択。

![delete-codespaces](./assets/delete-codespaces.png)

削除したい Codespace の「…」から「Delete」で削除します。

![delete-codespaces2](./assets/delete-codespaces2.png)

### b. ローカル環境を利用した場合

以下は Python の環境を準備した場合のみ実施します。C# の場合、ハンズオンで作成した `workshop-csharp` 内の `bin/`・`obj/` は必要に応じて削除できます。.NET SDK は他のプロジェクトでも使用するため、不要と確認できる場合にのみ削除してください。

1. 仮想環境を無効化

   ハンズオンで作成した仮想環境を無効化するには、次のコマンドを実行してください。

   ```bash
   # Windows (PowerShell)
   deactivate

   # macOS / Linux
   deactivate
   ```

2. このハンズオン用にPythonをインストールし、今後も不要な場合は各OSに応じて以下のコマンドを実行してアンインストールしてください。

   - Linux ( Ubuntu / Debian ) の場合、システム Python 3 自体を削除するとシステムパッケージの依存関係まで削除されるおそれがあるためご注意ください。

| OS | アンインストールコマンド |
| --- | --- |
| Windows (PowerShell) | `winget uninstall -e --id Python.Python.3.14` |
| macOS（Homebrew） | `brew uninstall python` |
| Linux（Ubuntu / Debian） | `sudo apt remove -y python3 python3-venv` |
