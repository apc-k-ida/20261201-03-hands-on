# workshop-csharp

GitHub Copilot の基本ハンズオン用の演習プロジェクトです。参加者は自然言語で指示しながら、既存コードの把握、テストの導入、レビュー観点の標準化を体験します。

## 構成

- `app/TaskService.cs`: タスクを扱う既存コード（テスト未整備）
- `app/sample_tasks.json`: 入力データ例
- `app/Workshop.csproj`: .NET 10 のクラスライブラリ
- `tests/`: Phase 2 でテストプロジェクトを作成する場所
- `docs/`: Phase 1 の仕様書と Phase 3 のレビュー観点を作成する場所

ビルドには .NET 10 SDK が必要です。教材のルートから `dotnet build workshop-csharp/app/Workshop.csproj` で確認できます。
