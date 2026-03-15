using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

using Icon = FontAwesomeSolidIcons;

/// <summary>
/// Maps file and directory names to their appropriate <see cref="FontAwesomeSolidIcons"/> icon.
/// Folder names are matched by well-known convention (e.g. "src", ".git", "node_modules"),
/// and file names are matched first by full name then by extension.
/// </summary>
public static class FileIconMapper
{
    /// <summary>
    /// Returns the <see cref="FontAwesomeSolidIcons"/> icon for the given entry.
    /// </summary>
    /// <param name="name">The file or directory name (without parent path).</param>
    /// <param name="isDirectory"><see langword="true"/> to look up a folder icon; <see langword="false"/> for a file icon.</param>
    /// <returns>The most appropriate <see cref="FontAwesomeSolidIcons"/> value.</returns>
    public static Icon GetIcon(string name, bool isDirectory)
        => isDirectory ? GetFolderIcon(name) : GetFileIcon(name);

    /// <summary>
    /// Returns the icon for a directory based on its conventional name.
    /// Recognizes common patterns such as version-control roots, dependency caches,
    /// build outputs, asset folders, and platform-specific directories.
    /// Falls back to a generic folder icon for unrecognized names.
    /// </summary>
    /// <param name="name">The directory name.</param>
    /// <returns>The matching <see cref="Icon"/> value.</returns>
    private static Icon GetFolderIcon(string name) =>
        name.ToLowerInvariant() switch
        {
            ".git" or ".github" or ".gitlab" => Icon.CodeBranch,
            ".vscode" or ".vscodium" or ".idea" or ".vs" or ".rider" => Icon.Display,
            "node_modules" or ".cargo" or ".gradle" or ".m2" or "vendor" or "packages" => Icon.BoxesStacked,
            "src" or "source" or "lib" or "library" or "libs" => Icon.Code,
            "dist" or "build" or "out" or "output" or "bin" or "release" or "obj" or "target" or ".dart_tool" => Icon.Gear,
            "cache" or ".cache" or ".parcel-cache" or "tmp" or "temp" => Icon.TrashCan,
            "public" or "www" or "static" or "site" or "web" or "webapp" => Icon.Globe,
            "assets" or "resources" or "res" or "images" or "image" or "img" or "photos" or "pictures" or "icons" or "media" or "fonts" or "font" => Icon.Palette,
            "audio" or "sounds" or "music" => Icon.Music,
            "video" or "videos" or "movies" => Icon.FileVideo,
            "docs" or "documentation" or "doc" or "manual" or "wiki" => Icon.FileLines,
            "test" or "tests" or "spec" or "specs" or "__tests__" or "__mocks__" or "cypress" or "e2e" or "integration" => Icon.Bug,
            "config" or "configs" or "configuration" or ".config" or "settings" => Icon.Gear,
            "scripts" or "script" or "tools" => Icon.Terminal,
            "deploy" or "deployment" or "infra" or "terraform" or ".terraform" or "docker" or ".docker" or "k8s" or "kubernetes" or "helm" or "ci" or ".ci" => Icon.Server,
            "components" or "component" or "views" or "view" or "pages" or "page" or "screens" or "screen" or "routes" or "layouts" or "layout" or "templates" or "template" => Icon.Display,
            "styles" or "style" or "css" or "sass" or "scss" => Icon.Palette,
            "hooks" or "context" or "contexts" or "store" or "stores" or "state" or "redux" or "slices" => Icon.Code,
            "models" or "model" or "entities" or "entity" or "database" or "db" or "data" => Icon.Database,
            "services" or "service" or "controllers" or "controller" or "middleware" or "interceptors" or "api" or "apis" or "graphql" or "grpc" => Icon.Wrench,
            "migrations" or "migration" or "seeds" or "env" or ".env" => Icon.Gear,
            "types" or "interfaces" or "typings" or "utils" or "util" or "utilities" or "helpers" or "helper" or "common" or "shared" => Icon.Code,
            "android" or "ios" or "iphone" or "macos" or "windows" or "platforms" or "platform" => Icon.Display,
            "locales" or "locale" or "i18n" or "translations" or "l10n" => Icon.Language,
            "logs" or "log" => Icon.FileLines,
            "backup" or "backups" => Icon.FloppyDisk,
            "downloads" or "download" => Icon.Download,
            "uploads" or "upload" => Icon.Upload,
            _ => Icon.Folder
        };

    /// <summary>
    /// Returns the icon for a file based on its full name or extension.
    /// Special well-known file names (e.g. "Dockerfile", "Makefile", ".gitignore")
    /// are checked first; all other files are matched by their extension.
    /// Falls back to a generic file icon for unrecognized extensions.
    /// </summary>
    /// <param name="name">The file name including extension.</param>
    /// <returns>The matching <see cref="Icon"/> value.</returns>
    private static Icon GetFileIcon(string name)
    {
        var lower = name.ToLowerInvariant();

        Icon? special = lower switch
        {
            "dockerfile" or "containerfile" or ".dockerignore" or "docker-compose.yml" or "docker-compose.yaml" => Icon.Server,
            "makefile" or "gnumakefile" or "rakefile" => Icon.Wrench,
            "gemfile" or "gemfile.lock" or "cargo.toml" or "cargo.lock" or "go.mod" or "go.sum" or "go.work" or "package.json" or "package-lock.json" or "yarn.lock" or "pnpm-lock.yaml" or "bun.lockb" or "pipfile" or "pipfile.lock" or "requirements.txt" or "requirements.in" or "pyproject.toml" or "composer.json" or "composer.lock" or "vagrantfile" => Icon.BoxesStacked,
            "readme" or "readme.md" or "readme.txt" or "readme.rst" or "readme.adoc" or "license" or "licence" or "license.md" or "licence.md" or "license.txt" or "changelog" or "changelog.md" or "contributing" or "contributing.md" => Icon.FileLines,
            ".gitignore" or ".gitattributes" or ".gitmodules" or ".gitkeep" => Icon.CodeBranch,
            ".editorconfig" or ".prettierrc" or ".prettierignore" or ".prettierrc.json" or ".prettierrc.yml" or ".eslintrc" or ".eslintrc.json" or ".eslintrc.yml" or ".eslintrc.js" or ".eslintignore" or ".babelrc" or ".babelrc.json" or "babel.config.js" or "babel.config.ts" or ".nvmrc" or ".node-version" or ".npmrc" or ".env" or ".env.local" or ".env.development" or ".env.production" or ".env.test" or ".htaccess" or "procfile" or "tsconfig.json" or "jsconfig.json" => Icon.Gear,
            ".travis.yml" or ".travis.yaml" or "jest.config.js" or "jest.config.ts" or "vitest.config.ts" or "vitest.config.js" => Icon.Bug,
            "tailwind.config.js" or "tailwind.config.ts" => Icon.Palette,
            "webpack.config.js" or "rollup.config.js" or "vite.config.js" or "vite.config.ts" or ".terraform.lock.hcl" => Icon.Server,
            _ => null
        };

        if (special is not null)
        {
            return special.Value;
        }

        return Path.GetExtension(lower) switch
        {
            ".cs" or ".csx" or ".fs" or ".fsx" or ".fsi" or ".vb" or ".js" or ".mjs" or ".cjs" or ".ts" or ".mts" or ".cts" or ".py" or ".pyw" or ".pyi" or ".pyc" or ".pyo" or ".pyd" or ".rb" or ".erb" or ".rake" or ".go" or ".rs" or ".java" or ".class" or ".jar" or ".war" or ".ear" or ".kt" or ".kts" or ".groovy" or ".gvy" or ".scala" or ".sc" or ".clj" or ".cljs" or ".cljc" or ".edn" or ".swift" or ".m" or ".mm" or ".c" or ".cc" or ".cpp" or ".cxx" or ".c++" or ".h" or ".hpp" or ".hh" or ".hxx" or ".php" or ".phtml" or ".php3" or ".php4" or ".php5" or ".sh" or ".bash" or ".zsh" or ".fish" or ".ksh" or ".ps1" or ".psm1" or ".psd1" or ".ps1xml" or ".bat" or ".cmd" or ".lua" or ".r" or ".rmd" or ".rdata" or ".rds" or ".matlab" or ".mat" or ".pl" or ".pm" or ".t" or ".ex" or ".exs" or ".heex" or ".hs" or ".lhs" or ".cabal" or ".elm" or ".dart" or ".zig" or ".nim" or ".nims" or ".cr" or ".erl" or ".hrl" or ".beam" or ".ml" or ".mli" or ".ocaml" or ".coffee" or ".litcoffee" or ".jl" or ".d" or ".di" or ".sol" => Icon.FileCode,
            ".xaml" or ".axaml" or ".jsx" or ".tsx" or ".vue" or ".svelte" or ".astro" => Icon.Display,
            ".csproj" or ".fsproj" or ".vbproj" or ".sln" or ".slnx" or ".nuspec" or ".nupkg" or ".props" or ".targets" or ".ruleset" or ".ini" or ".cfg" or ".conf" or ".config" or ".env" or ".envrc" or ".lock" => Icon.Gear,
            ".html" or ".htm" or ".xhtml" => Icon.Globe,
            ".css" or ".scss" or ".sass" or ".less" or ".styl" or ".stylus" or ".svg" or ".svgz" or ".psd" or ".psb" or ".ai" or ".fig" or ".sketch" or ".xd" or ".afdesign" or ".afphoto" or ".afpub" or ".ttf" or ".otf" or ".woff" or ".woff2" or ".eot" => Icon.Palette,
            ".json" or ".jsonc" or ".json5" or ".yaml" or ".yml" or ".toml" or ".xml" or ".sql" => Icon.FileLines,
            ".csv" or ".tsv" => Icon.ChartBar,
            ".hcl" or ".tf" or ".tfvars" => Icon.Server,
            ".md" or ".mdx" or ".markdown" or ".rst" or ".adoc" or ".asciidoc" or ".txt" or ".rtf" or ".tex" or ".latex" or ".cls" or ".sty" or ".org" or ".ipynb" or ".nb" or ".nbconvert" => Icon.FileLines,
            ".pdf" => Icon.FilePdf,
            ".doc" or ".docx" or ".odt" or ".pages" or ".xls" or ".xlsx" or ".ods" or ".numbers" or ".ppt" or ".pptx" or ".odp" or ".key" => Icon.File,
            ".png" or ".jpg" or ".jpeg" or ".gif" or ".bmp" or ".webp" or ".tiff" or ".tif" or ".ico" or ".icns" or ".avif" or ".heic" or ".heif" => Icon.FileImage,
            ".mp3" or ".wav" or ".ogg" or ".flac" or ".aac" or ".m4a" or ".opus" or ".wma" or ".aiff" or ".alac" => Icon.FileAudio,
            ".mp4" or ".mov" or ".avi" or ".mkv" or ".webm" or ".flv" or ".wmv" or ".m4v" or ".3gp" or ".ogv" => Icon.FileVideo,
            ".zip" or ".tar" or ".gz" or ".bz2" or ".7z" or ".rar" or ".xz" or ".tgz" or ".tbz2" or ".zst" or ".br" => Icon.FileZipper,
            ".sqlite" or ".sqlite3" or ".db" or ".mdb" or ".accdb" => Icon.Database,
            ".exe" or ".dll" or ".so" or ".dylib" or ".lib" or ".a" or ".o" or ".wasm" => Icon.Gear,
            ".app" or ".pkg" or ".dmg" or ".deb" or ".rpm" or ".msi" or ".snap" or ".appimage" or ".iso" or ".img" => Icon.HardDrive,
            ".pem" or ".key" or ".crt" or ".cer" or ".p12" or ".pfx" or ".pub" or ".gpg" or ".asc" => Icon.Gear,
            ".obj" or ".fbx" or ".blend" or ".3ds" or ".dae" or ".gltf" or ".glb" or ".usdz" or ".unity" or ".prefab" or ".uasset" or ".umap" => Icon.Display,
            ".patch" or ".diff" => Icon.CodeBranch,
            _ => Icon.File
        };
    }
}
