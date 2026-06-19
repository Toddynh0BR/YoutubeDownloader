# YouTube Audio Downloader API

API mínima em **.NET / C#** que recebe o ID de um vídeo do YouTube e retorna o arquivo de áudio correspondente, baixado via [YoutubeExplode](https://github.com/Tyrrrz/YoutubeExplode).

## Funcionalidades

- Recebe um `YouTube_id` via requisição `POST`
- Busca o manifesto de streams do vídeo
- Seleciona a stream de **áudio com maior bitrate disponível**
- Faz o download do áudio para a pasta `wwwroot/downloads`
- Retorna a URL pública do arquivo baixado
- Loga no console o tempo de cada etapa (manifest, seleção de áudio, download e tempo total)

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) (6.0 ou superior)
- Pacote NuGet [`YoutubeExplode`](https://www.nuget.org/packages/YoutubeExplode)

```bash
dotnet add package YoutubeExplode
```

## Estrutura do projeto

```
.
├── Program.cs
└── wwwroot/
    └── downloads/   # criada automaticamente em runtime
```

## Como rodar

```bash
dotnet run
```

Por padrão, o servidor sobe localmente (ex: `http://localhost:5000` ou a porta configurada pelo .NET).

## Endpoints

### `GET /`

Endpoint de verificação simples.

**Resposta:**
```
Servidor Rodando localmente
```

---

### `POST /download`

Baixa o áudio de um vídeo do YouTube a partir do seu ID.

**Body (JSON):**

```json
{
  "YouTube_id": "dQw4w9WgXcQ"
}
```

| Campo         | Tipo   | Obrigatório | Descrição                          |
|---------------|--------|--------------|--------------------------------------|
| `YouTube_id`  | string | Sim          | ID do vídeo no YouTube (não a URL completa) |

Ex: https://www.youtube.com/watch?v=qgaRVvAKoqQ

**qgaRVvAKoqQ** é o `YouTube_id`.

**Resposta de sucesso — `200 OK`:**

```json
{
  "file": "/downloads/dQw4w9WgXcQ.webm"
}
```

O campo `file` é o caminho público do arquivo, servido como arquivo estático a partir de `wwwroot`. Logo, o áudio fica acessível em:

```
http://localhost:{porta}/downloads/dQw4w9WgXcQ.webm
```

**Resposta de erro — `400 Bad Request`:**

Quando nenhum stream de áudio está disponível para o vídeo informado:

```json
"Nenhum áudio disponível."
```

## Exemplo de uso (cURL)

```bash
curl -X POST http://localhost:5000/download \
  -H "Content-Type: application/json" \
  -d '{"YouTube_id": "dQw4w9WgXcQ"}'
```

## Detalhes de implementação

- O servidor usa **Minimal APIs** do .NET (`WebApplication`).
- `WebRootPath` é configurado explicitamente como `"wwwroot"`, relativo ao diretório do projeto (não ao executável publicado).
- `app.UseStaticFiles()` habilita o servimento direto dos arquivos da pasta `wwwroot`, incluindo `wwwroot/downloads`.
- A pasta de downloads é criada automaticamente na inicialização, caso não exista:
  ```csharp
  Directory.CreateDirectory("wwwroot/downloads");
  ```
- O formato do arquivo final (extensão) depende do `Container` da stream de áudio escolhida (geralmente `.webm` ou `.m4a`, conforme disponibilidade no YouTube).
- O record `DownloadRequest` é usado para desserializar o corpo da requisição:
  ```csharp
  record DownloadRequest(string YouTube_id);
  ```

## Possíveis melhorias futuras

- [ ] Validar/sanitizar o `YouTube_id` recebido antes de usá-lo
- [ ] Tratar exceções do `YoutubeExplode` (vídeo privado, indisponível, removido etc.)
- [ ] Adicionar limpeza automática de arquivos antigos na pasta `downloads`
- [ ] Permitir escolher formato/qualidade de áudio via parâmetro da requisição
- [ ] Adicionar autenticação/rate limiting para evitar abuso do endpoint

## Aviso

Baixar conteúdo do YouTube pode violar os [Termos de Serviço](https://www.youtube.com/static?template=terms) da plataforma, dependendo do uso. Use por sua conta e risco, preferencialmente para fins pessoais e educacionais.

## Licença

Defina aqui a licença do seu projeto (ex: MIT, GPL-3.0 etc.)
