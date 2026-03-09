$file = "c:\Users\lfvad\Downloads\RolezinMvcWeb\RolezinMvcWeb\Views\Shared\_Layout.cshtml"

if (Test-Path $file) {
    $content = [IO.File]::ReadAllText($file, [Text.Encoding]::UTF8)

    $replacements = @{
        "InÃ­cio" = "Início";
        "InÃicio" = "Início";
        "RolÃª" = "Rolê";
        "PrÃ³ximos" = "Próximos";
        "JoÃ£o" = "João";
        "karaokÃª" = "karaokê";
        "ComentÃ¡rios" = "Comentários";
        "HistÃ³rico" = "Histórico";
        "TÃ­tulo" = "Título";
        "experiÃªncia" = "experiência";
        "ExperiÃªncia" = "Experiência";
        "FotÃ³grafo" = "Fotógrafo";
        "VocÃª" = "Você";
        "autÃªnticas" = "autênticas";
        "RazÃ£o" = "Razão";
        "TurÃ­stico" = "Turístico";
        "FaÃ§a" = "Faça";
    }

    foreach ($key in $replacements.Keys) {
        $content = $content.Replace($key, $replacements[$key])
    }

    $content = $content.Replace("âœ¨", "✨")
    $content = $content.Replace("ðŸ‘‘", "👑")
    $content = $content.Replace("ðŸ  ", "🍔")
    $content = $content.Replace("ðŸŽ¤", "🎤")
    $content = $content.Replace("ðŸš€", "🚀")
    $content = $content.Replace("ðŸ †", "🏆")
    $content = $content.Replace("ðŸ—ºï¸", "🗺️")
    $content = $content.Replace("ðŸ’¬", "💬")
    $content = $content.Replace("ðŸ”¥", "🔥")
    $content = $content.Replace("ðŸ”–", "🔖")

    [IO.File]::WriteAllText($file, $content, [Text.Encoding]::UTF8)
    Write-Host "Fixed _Layout.cshtml UTF-8 strings"
}
