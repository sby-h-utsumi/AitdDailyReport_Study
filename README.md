# AitdDailyReport

AITD の日報入力および管理アプリケーション

## 概要
AitdDailyReportは、Blazor WebAssembly（.NET 8）を用いた日報管理アプリケーションです。社員の日報入力・一覧・要望管理などをWebブラウザ上で行えます。

## 主な機能
- 日報の入力・編集・削除
- 日報一覧表示（社員コード・作業内容・作業時間など）
- 社員コード・作業コード・製番のマスタ管理
- 要望一覧・追加・編集・削除
- バージョン情報のフッター固定表示

## 技術スタック
- .NET 8
- Blazor WebAssembly
- Radzen.Blazor UIコンポーネント
- Entity Framework Core（サーバー側）
- PostgreSQL（サーバー側DB）

## バージョン・作成者情報
- バージョンは各プロジェクトの `.csproj` ファイル `<Version>` タグで管理
- 作成者は `.csproj` の `<Authors>` タグで管理
- クライアント画面下部にバージョンが常時表示されます

## セットアップ方法
1. 必要な.NET 8 SDKをインストール
2. DB接続情報を `appsettings.json` で設定
3. `dotnet build` でビルド
4. `dotnet run --project DailyReport.Server/AitdDailyReport.Server.csproj` で起動

## カスタマイズ
- UIやマスタデータは `AitdDailyReport.Client`/`AitdDailyReport.Share` プロジェクトで編集可能
- バージョン表記やフッター表示は `MainLayout.razor`/`site.css` で調整

## ライセンス
本プロジェクトは社内利用を想定しています。
