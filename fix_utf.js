const fs = require('fs');

function fixFiles() {
    const files = [
        'c:/Users/lfvad/Downloads/RolezinMvcWeb/RolezinMvcWeb/Views/Shared/_Layout.cshtml',
        'c:/Users/lfvad/Downloads/RolezinMvcWeb/RolezinMvcWeb/Views/Home/Index.cshtml'
    ];

    const replacements = {
        'Ã¡': 'á', 'Ã©': 'é', 'Ã­': 'í', 'Ã³': 'ó', 'Ãº': 'ú',
        'Ã¢': 'â', 'Ãª': 'ê', 'Ã®': 'î', 'Ã´': 'ô', 'Ã»': 'û',
        'Ã£': 'ã', 'Ãµ': 'õ', 'Ã§': 'ç',
        'Ã': 'Á', 'Ã‰': 'É', 'Ã': 'Í', 'Ã“': 'Ó', 'Ãš': 'Ú',
        'Ã‚': 'Â', 'ÃŠ': 'Ê', 'ÃŽ': 'Î', 'Ã”': 'Ô', 'Ã›': 'Û',
        'Ãƒ': 'Ã', 'Ã•': 'Õ', 'Ã‡': 'Ç',
        'RolÃª': 'Rolê', 'InÃ­cio': 'Início', 'JoÃ£o': 'João',
        'âœ¨': '✨', 'ðŸ‘‘': '👑', 'ðŸ  ': '🍔', 'ðŸŽ¤': '🎤', 'ðŸš€': '🚀', 'ðŸ †': '🏆', 'ðŸ—ºï¸': '🗺️', 'ðŸ’¬': '💬', 'ðŸ”¥': '🔥', 'ðŸ”–': '🔖'
    };

    files.forEach(file => {
        if (fs.existsSync(file)) {
            let buffer = fs.readFileSync(file, 'binary');
            let decoded = Buffer.from(buffer, 'binary').toString('utf8');

            if (decoded.includes('Início') || decoded.includes('Rolê')) {
                fs.writeFileSync(file, decoded, 'utf8');
                console.log('Fixed ' + file + ' via Buffer decode.');
            } else {
                let text = fs.readFileSync(file, 'utf8');
                let changed = false;
                for (let key in replacements) {
                    if (text.includes(key)) {
                        text = text.split(key).join(replacements[key]);
                        changed = true;
                    }
                }
                if (changed) {
                    fs.writeFileSync(file, text, 'utf8');
                    console.log('Fixed ' + file + ' via manual replacement.');
                } else {
                    console.log('No fixes needed for ' + file);
                }
            }
        }
    });
}

fixFiles();
