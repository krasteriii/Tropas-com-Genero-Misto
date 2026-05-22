# Tropas com Gênero Misto

Mod para **Mount & Blade II: Bannerlord** que adiciona variantes femininas às tropas de combate, criando exércitos com composição mista de gêneros.

## Funcionalidades

- **Proporção configurável** de tropas femininas (0% a 100%)
- **Filtro por cultura**: aplicar a todas ou apenas a culturas específicas
- **Filtro por tipo de unidade**:
  - Infantaria, Arqueiros, Cavalaria, Arqueiros Montados
  - Tropas nobres, regulares, milícias, mercenários, bandidos
  - Tropas por nível (tier)
- **Lista de inclusão/exclusão** por ID específico de tropa
- **Compatibilidade total com mods XML** que adicionam novas tropas
- **Sem alterações em saves**: a randomização ocorre no momento do spawn

## Como funciona

O mod utiliza **Harmony** para interceptar o spawn de cada soldado (`Mission.SpawnAgent`). Com base na configuração, decide deterministicamente se aquele soldado individual será feminino e ajusta as `BodyProperties` para o gênero correto. As tropas no XML não são modificadas — apenas as instâncias spawnadas durante batalhas.

Isso garante:
- **Compatibilidade total com mods XML** (Calradia Expanded Kingdoms, Realistic Battle Mod, etc.)
- **Sem conflitos** com mods que adicionam novas tropas
- **Sem corrupção de saves**

## Requisitos

- Mount & Blade II: Bannerlord (v1.0.0 ou superior)
- [Harmony (Bannerlord.Harmony)](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006)

## Instalação (usuário final)

Não precisa compilar — a DLL já vem pronta em `bin/Win64_Shipping_Client/`.

1. Instale o `Bannerlord.Harmony`
2. Copie a pasta `Tropas-com-Genero-Misto` inteira para `Mount & Blade II Bannerlord/Modules/`
3. Ative o mod no Launcher (ordem: `Native` → `SandBoxCore` → `Sandbox` → `Bannerlord.Harmony` → `Tropas-com-Genero-Misto`)
4. Inicie o jogo

## Compilação (apenas para desenvolvedores)

Se quiser modificar o código-fonte:

1. Instale o [.NET SDK](https://dotnet.microsoft.com/download) (8 ou superior)
2. Rode `dotnet build src/TropasComGeneroMisto.csproj -c Release`
3. O DLL é gerado em `bin/Win64_Shipping_Client/`

## Configuração

Edite o arquivo `Modules/Tropas-com-Genero-Misto/ModuleData/settings.json`:

| Campo | Tipo | Descrição |
|---|---|---|
| `Enabled` | bool | Liga/desliga o mod |
| `FemaleRatio` | float (0.0–1.0) | Proporção de tropas femininas. Ex: `0.3` = 30% |
| `ApplyToAllCultures` | bool | Se `true`, ignora a lista `EnabledCultures` |
| `EnabledCultures` | lista | Culturas afetadas (ex: `empire`, `sturgia`, `aserai`, `vlandia`, `battania`, `khuzait`) |
| `IncludeInfantry` | bool | Inclui infantaria |
| `IncludeArchers` | bool | Inclui arqueiros |
| `IncludeCavalry` | bool | Inclui cavalaria |
| `IncludeHorseArchers` | bool | Inclui arqueiros montados |
| `IncludeNobleTroops` | bool | Inclui linha nobre (Fians, Cataphracts, Khans, etc.) |
| `IncludeRegularTroops` | bool | Inclui linha regular |
| `IncludeMilitia` | bool | Inclui milícias e recrutas |
| `IncludeMercenaries` | bool | Inclui mercenários |
| `IncludeBandits` | bool | Inclui bandidos/saqueadores |
| `MinTroopTier` | int | Tier mínimo afetado (1–6) |
| `MaxTroopTier` | int | Tier máximo afetado (1–6) |
| `ExcludeTier1` | bool | Atalho para pular recrutas tier 1 |
| `ExcludedTroopIds` | lista | IDs de tropas a ignorar (ex: `imperial_recruit`) |
| `IncludedTroopIds` | lista | Se preenchido, apenas estas tropas são afetadas (modo whitelist) |
| `RandomSeed` | int | Seed para randomização determinística |
| `VerboseLogging` | bool | Mostra mensagens de debug no jogo |

## Exemplos de configuração

**Apenas Battania e Sturgia, sem milícias, 50%:**
```json
{
  "FemaleRatio": 0.5,
  "ApplyToAllCultures": false,
  "EnabledCultures": ["battania", "sturgia"],
  "IncludeMilitia": false
}
```

**Apenas tropas nobres, todas as culturas, 25%:**
```json
{
  "FemaleRatio": 0.25,
  "ApplyToAllCultures": true,
  "IncludeRegularTroops": false,
  "IncludeMilitia": false,
  "IncludeMercenaries": false,
  "IncludeNobleTroops": true
}
```

**Whitelist específica:**
```json
{
  "FemaleRatio": 1.0,
  "IncludedTroopIds": ["battanian_fian_champion", "vlandian_banner_knight"]
}
```

## Compatibilidade

- Calradia Expanded
- Realistic Battle Mod
- Banner Kings
- Diplomacy
- Qualquer mod que adicione tropas via XML

## Licença

Veja [LICENSE](LICENSE).
