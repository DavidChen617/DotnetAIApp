# AI-Chat

ASP.NET Core 10 的 OpenAI 聊天 API 代理服務，支援流式回應。

## 環境需求

- .NET 10.0 SDK
- OpenAI API Key

## 快速開始

### 1. 設定環境變數

```bash
export OpenAiConfig__OPEN_AI_API_KEY="your-api-key-here"
```

### 2. 執行專案

```bash
dotnet run
```

服務將啟動於：
- HTTP: http://localhost:5124
- HTTPS: https://localhost:7172

## API 端點

### POST /api/ai/chat/openai

發送聊天訊息並接收流式回應。

**Request Body:**
```json
{
  "message": "你好，請介紹一下你自己"
}
```

**Response:** `text/plain; charset=utf-8` (流式回應)

**範例:**
```bash
curl -X POST http://localhost:5124/api/ai/chat/openai \
  -H "Content-Type: application/json" \
  -d '{"message": "Hello!"}'
```

## 專案結構

```
AI-Chat/
├── AI/
│   ├── IAIChatClient.cs          # 聊天客戶端介面
│   └── OpenAI/
│       └── Chat/
│           └── OpenAIChatClient.cs   # OpenAI 實作
├── Program.cs                    # 應用程式入口點
└── appsettings.json              # 配置檔案
```

## 技術棧

- ASP.NET Core 10.0
- Server-Sent Events (SSE) 流式處理
- IHttpClientFactory 連線管理