
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$loginPath = Join-Path $root 'frontend\Views\LoginWindow.xaml'
$appPath = Join-Path $root 'frontend\App.xaml'

if (!(Test-Path $loginPath) -or !(Test-Path $appPath)) {
    throw "Frontend source files were not found."
}

# Backup before changing anything
$backup = Join-Path $root (
    '_ui_fix_backup_' + (Get-Date -Format 'yyyyMMdd_HHmmss')
)
New-Item -ItemType Directory -Path $backup -Force | Out-Null

Copy-Item $loginPath $backup
Copy-Item $appPath $backup

$encoding = New-Object System.Text.UTF8Encoding($true)

# Fix login window
$login = [IO.File]::ReadAllText($loginPath, [Text.Encoding]::UTF8)

$login = $login.Replace(
    'WindowStartupLocation="CenterScreen"',
    'WindowStartupLocation="CenterScreen" Language="ar-SA" FontFamily="Tahoma"'
)

$login = $login.Replace(
    'FlowDirection="LeftToRight"',
    'FlowDirection="RightToLeft"'
)

$login = $login.Replace(
    'FlowDirection="RightToLeft" Height="44"',
    'FlowDirection="RightToLeft" NumberSubstitution.Substitution="European" Height="44"'
)

[IO.File]::WriteAllText($loginPath, $login, $encoding)

# Fix global font and language
$app = [IO.File]::ReadAllText($appPath, [Text.Encoding]::UTF8)

if ($app -notmatch 'FontFamily" Value="Tahoma"') {
    $app = $app.Replace(
        '<Style TargetType="Window">',
        '<Style TargetType="Window">' +
        "`r`n            <Setter Property=`"FontFamily`" Value=`"Tahoma`"/>"
    )
}

if ($app -notmatch 'Language" Value="ar-SA"') {
    $app = $app.Replace(
        '<Style TargetType="Window">',
        '<Style TargetType="Window">' +
        "`r`n            <Setter Property=`"Language`" Value=`"ar-SA`"/>"
    )
}

# Force Western digits in displayed text
if ($app -notmatch 'NumberSubstitution.Substitution') {
    $styles = @'
        <Style TargetType="{x:Type TextBlock}">
            <Setter Property="NumberSubstitution.Substitution"
                    Value="European"/>
        </Style>
        <Style TargetType="{x:Type AccessText}">
            <Setter Property="NumberSubstitution.Substitution"
                    Value="European"/>
        </Style>
'@
    $app = $app.Replace(
        '</Application.Resources>',
        $styles + "`r`n    </Application.Resources>"
    )
}

[IO.File]::WriteAllText($appPath, $app, $encoding)

Write-Host "Arabic display settings updated successfully."
Write-Host "Backup folder: $backup"
